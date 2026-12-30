# RIYZONE Shared Server-Side Age Policy Guard — Integration Patch Design
Date: 2026-12-30
Status: Design and route-integration specification only; not executable Worker source and not deployed.

## 1. Scope and source limitation

The Worker excerpt supplied for review contains route families `/age/profile`, `/age/status`, `/premium/status`, `/coins/*`, `/profile/*`, `/chat/*`, `/friends/*`, and `/teams/*`, plus Firebase authentication and D1 helpers. The available excerpt is not a complete Worker file: it does not expose every route body or all helper definitions. Therefore this document specifies the shared guard contract and exact route-family integration points, but deliberately does not invent a drop-in replacement or claim that every individual route name was verified.

Known age table shape from the supplied excerpt:
`user_age_profiles(user_uid,dob_encrypted,dob_iv,age_group,age_assurance_status,updated_at)`.
Known values include `age_group` = `kids` or `adult` and `age_assurance_status` = `self_declared`.

## 2. Non-negotiable rules

- Authenticate the Firebase bearer token first and derive `user_uid` only from the verified token. Never accept a client-supplied UID as the policy subject.
- Load age state from D1 on every protected request (or from a rigorously invalidated server-side cache; the initial implementation should use D1).
- Missing, malformed, unsupported, or unreadable age state is `unknown`, and must fail closed for age-restricted features.
- `self_declared` is not verified age assurance. Never promote it to verified status in code.
- Never trust client fields such as `ageGroup`, `isAdult`, `ageAssuranceStatus`, or DOB-derived claims.
- Do not log DOB, decrypted DOB, access tokens, or sensitive profile data.
- Keep policy checks before any side effect: inserts, updates, notifications, coin deductions, gift creation, call creation, or room joins.
- Keep report and emergency-help submission available to all authenticated age states, with abuse controls and privacy protections.

## 3. Shared policy result

Implement a pure policy decision helper that receives the server-loaded age state and a named capability. It should return one of:
- `allow`
- `deny_age`
- `deny_unknown_age`
- `deny_assurance`

The helper must not query the database, mutate state, or send responses. A separate loader reads the row and normalizes it to:
`{ ageGroup: "kids" | "adult" | null, assurance: "self_declared" | "verified" | "unknown", state: "known" | "unknown" }`.

Treat any unexpected database value as unknown. Do not infer adult status from a missing row or from a client-provided birth date.

## 4. Capability policy matrix

This is a conservative baseline to be confirmed against the product's final child-safety requirements before release.

| Capability | Adult + verified | Adult + self-declared | Kids | Unknown |
|---|---:|---:|---:|---:|
| Basic profile read/update (safe fields only) | Allow | Allow | Allow with child-safe fields | Allow only minimal onboarding/status |
| Random chat discovery / matching | Allow | Allow only if product's adult policy permits self-declared accounts | Deny | Deny |
| Direct friend requests / private messaging | Allow | Allow only if product's adult policy permits self-declared accounts | Child-safe, age-separated rules only; otherwise deny | Deny |
| Team discovery / invite / join | Allow | Allow only if product's adult policy permits self-declared accounts | Child-safe, age-separated rules only; otherwise deny | Deny |
| Audio/video calls | Allow subject to consent and product rules | Deny until assurance policy is approved | Deny | Deny |
| Paid gifts / coin purchase / redemption | Allow subject to store and legal rules | Deny until assurance policy is approved | Deny | Deny |
| Premium purchase / adult entitlements | Allow subject to store and legal rules | Deny until assurance policy is approved | Deny | Deny |
| Report / block / SOS / safety help | Allow | Allow | Allow | Allow |

Important: this table is a release baseline, not a statement that the current product already implements these restrictions. Do not allow adult-to-minor private contact or cross-age matching. For kids, implement a separately reviewed child-safe and age-separated experience; do not simply treat kids as adults with a few UI switches.

## 5. Suggested helper contract (pseudocode, not paste-ready)

```js
async function loadAgePolicyState(db, userUid) {
  // Query user_age_profiles by verified userUid only.
  // Return unknown on no row, invalid values, or query failure.
  // Do not decrypt DOB for routine policy checks.
}

function decideAgeCapability(ageState, capability) {
  // Pure allow/deny decision based on the approved matrix.
  // Unknown and unsupported states fail closed.
}

function agePolicyResponse(decision) {
  // Map deny states to a stable 403 response body.
  // Do not reveal DOB or detailed age data.
}

async function requireAgeCapability(db, userUid, capability) {
  const ageState = await loadAgePolicyState(db, userUid);
  const decision = decideAgeCapability(ageState, capability);
  return decision;
}
```

Do not copy this pseudocode as production code without adapting it to the exact Worker response helpers, D1 binding, error conventions, and route structure.

## 6. Route-family integration points

For each route, perform this sequence:
1. Verify Firebase token.
2. Derive UID from verified claims.
3. Validate request shape and resource ownership.
4. Load age policy state and evaluate the capability.
5. Only then perform the route's D1 writes, notifications, coin operations, or room actions.

Apply the guard to every route in these families, not just the page-entry endpoint:

- `/chat/*`: discovery, match/find, status, send, message history, partner profile, room end, and any rejoin/reconnect operation. Use distinct capabilities for discovery, messaging, and media if the policy differs.
- `/friends/*`: request, accept/respond, reject, list, status, remove, and any private-message path. Check both participants' server-side age states before creating or reopening a private relationship.
- `/teams/*`: create, discover/list, invite, accept, decline, join, leave, ready, member list, and team chat. Check the actor and all affected participants; do not permit a child to join an adult-only team or vice versa.
- `/profile/*`: expose only age-appropriate fields. Prevent clients from writing age group, assurance status, moderation flags, or other server-owned fields.
- `/coins/*`: apply age policy before order creation, purchase verification, transfer, gift, redemption, reward claim, or balance-affecting operations. Never deduct coins before provider confirmation.
- `/premium/status`: return only the user's own entitlement and do not let a status read bypass purchase/entitlement policy. Enforce age policy again on every premium-only action.
- `/age/profile`: validate DOB input, calculate age on the server, encrypt DOB with authenticated encryption and a fresh IV, and store only server-derived age group. Keep assurance status explicitly self-declared unless a real verification process exists.
- `/age/status`: return only a minimal status to the authenticated owner; never return encrypted or decrypted DOB, IV, or internal assurance evidence.
- `/health` and public-key/JWKS routes: no user age lookup is needed.

The exact per-route capability string must be assigned after inspecting the complete handler. Do not omit secondary routes or aliases.

## 7. Two-person and group operations

For friend requests, private rooms, calls, gifts, and team invitations:
- Load the actor and target/member age states on the server.
- Apply the pair/group compatibility policy before writes.
- Re-check eligibility inside the same transactional or conditional-write boundary that commits the relationship/action, where possible, to reduce time-of-check/time-of-use races.
- A successful UI check is not authorization.
- Never rely on a client-supplied age group or a previously cached partner profile.

## 8. Failure handling

- Age row missing: deny protected capability as unknown age.
- D1 query failure: return a temporary server error; do not silently allow.
- Invalid enum or corrupted row: treat as unknown.
- Policy helper exception: fail closed and log a non-sensitive event code.
- Keep response messages generic, for example `AGE_POLICY_REQUIRED` or `FEATURE_NOT_AVAILABLE`; do not disclose another user's age or assurance state.

## 9. Staging test requirements

Before release, test at minimum:
1. No age row cannot use chat discovery.
2. Invalid age enum cannot use protected routes.
3. D1 read failure does not permit access.
4. Client-supplied `ageGroup=adult` is ignored.
5. Client-supplied assurance status is ignored.
6. Every chat alias and secondary route enforces policy.
7. Friend request checks both sender and recipient.
8. Accept/reject races cannot bypass pair eligibility.
9. Team invite and accept check actor and target.
10. Team join/ready/member routes cannot bypass age separation.
11. Private message and block races preserve block precedence.
12. Coin purchase/order/transfer/redemption paths are guarded before side effects.
13. Premium status cannot grant access to a protected action.
14. Call signalling and gift routes are guarded if/when they are added.
15. Report, block, and SOS remain reachable for kids and unknown-age users.
16. Policy changes take effect without stale client state.
17. No DOB, token, or sensitive age evidence appears in logs or responses.
18. Adult/child cross-contact attempts are denied consistently across all route families.

Record request IDs, expected/actual status, DB before/after state, and test environment. Use synthetic accounts only.

## 10. Release gates

Do not deploy until:
- The complete, exact active Cloudflare Worker source is available and matched to the intended environment/version.
- All route names and aliases are enumerated from that source.
- The complete D1 schema, indexes, and triggers are inspected read-only.
- The product owner approves the final kids/adult capability matrix and assurance rules.
- The helper is integrated into every applicable route without replacing unrelated logic.
- Staging tests pass, including concurrent pair/group tests.
- DOB encryption and key-management review is complete.
- A rollback plan is documented.

## 11. Current status

This document is an additive integration design only. No Worker source was edited, no SQL was run, no D1 data was changed, no Cloudflare deployment occurred, and no live endpoint was tested. The supplied Worker excerpt is incomplete, so a safe executable patch still requires the complete active Worker source.
