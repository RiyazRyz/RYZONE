# RIYZONE Age Guard — Route-by-Route Integration Checklist
Date: 2026-12-30
Status: Additive implementation checklist; not executable code; not deployed.

Related design: `SHARED_AGE_POLICY_GUARD_INTEGRATION_DESIGN_2026-12-30.md`.

## Evidence boundary

This checklist is based on route families and examples present in the Worker source excerpt previously supplied for static review. The complete active Worker source and every alias have not been re-fetched or independently matched to the deployed Cloudflare version. Items below are integration targets, not proof that each exact path exists.

## Required shared sequence

For every protected handler:
1. Verify Firebase bearer token.
2. Derive the actor UID from verified token claims.
3. Validate payload and resource ownership.
4. Load age state from D1 using the verified UID.
5. Evaluate the named capability using the approved policy matrix.
6. For multi-user operations, load and validate every affected user's age state.
7. Perform writes/notifications only after policy approval.
8. Return a generic policy error without exposing age or assurance details.

## Route-family checklist

| Route family / known examples | Capability to evaluate | Additional subject checks | Must happen before |
|---|---|---|---|
| `/age/profile` | age-profile-write | Authenticated owner only | DOB encryption and age-row write |
| `/age/status` | age-status-read | Authenticated owner only | Returning minimal age status |
| `/chat/find` | chat-discovery | Candidate must be age-compatible | Match creation / room allocation |
| `/chat/status` | chat-status | Room participants | Returning room/partner state |
| `/chat/send` | chat-message | Sender and recipient; active block state | Message insert / notification |
| `/chat/messages` | chat-history | Room membership and both participant policy | Returning private messages |
| `/chat/partner-profile` | safe-partner-profile | Room membership and age compatibility | Returning profile fields |
| `/chat/end` | chat-end | Authenticated room participant | Room state update |
| `/friends/request` | friend-request | Both requester and target | Request insert / notification |
| `/friends/respond` | friend-response | Both parties; request state | Accept/reject state update |
| `/friends/list`, `/friends/status` | safe-friend-list | Authenticated owner; each returned relationship | Returning relationship data |
| `/friends/remove` | friend-remove | Both parties / relationship ownership | Relationship removal |
| `/teams/*` | team-action | Actor and every affected member; team age cohort | Invite/join/ready/leave/member writes |
| `/profile/*` | safe-profile-read / safe-profile-write | Authenticated owner or authorized viewer | Returning or updating profile |
| `/coins/*` | wallet-action | Owner and gift/transfer recipient where relevant | Order, transfer, redemption, balance write |
| `/premium/status` | premium-status-read | Authenticated owner | Returning own entitlement |
| Premium-only actions | premium-feature-use | Owner and any affected participant | Any protected feature side effect |
| Call signalling routes, if present | audio-call / video-call | Both participants; explicit consent | Call invite/session creation |
| Gift routes, if present | gift-send / gift-accept | Sender and recipient | Gift creation / entitlement grant |
| Report / block / SOS routes | safety-action | Authenticated actor; safe target validation | Safety record write (must remain accessible) |
| `/health`, public JWKS/key routes | none | N/A | Public response |

## Route discovery required before coding

From the complete active Worker source, enumerate:
- Every `pathname` comparison, router registration, switch case, and method check.
- Every alias that reaches the same handler.
- Every handler that reads or writes private chat, friend, team, profile, wallet, premium, call, or gift data.
- Every notification helper call and every side effect that occurs before/after a D1 write.
- Every path that can rejoin, resume, retry, or replay an operation.

Do not assume the examples in the table are exhaustive. Add exact method + path + handler name + source line for each discovered route before patching.

## Multi-user eligibility rule

For any operation involving another account:
- Determine all affected UIDs from server-owned records, not client assertions.
- Load each age state server-side.
- Apply the approved compatibility rule to the full participant set.
- Enforce the rule in the transaction or conditional write when the schema supports it.
- Re-check current block, relationship, membership, and room state in the same write boundary.
- Do not disclose the other participant's age group or assurance status in the response.

## Safe exception paths

Report, block, and SOS/help flows must not be disabled merely because age state is unknown or because the user is a child. Keep these paths rate-limited and abuse-resistant. Ensure a user can still report a harmful interaction even when normal chat actions are denied.

## Staging verification record

For each exact method/path, record:
- Source version / commit and handler line range.
- Capability name and policy decision.
- Actor age fixture and target/member age fixtures.
- Expected HTTP status and response code.
- D1 state before and after.
- Whether any notification, coin, call, gift, or room side effect occurred.
- Concurrency/replay result.
- Pass/fail and reviewer.

Use synthetic accounts only. Never include DOB, bearer tokens, or private user data in the record.

## Completion criteria

This checklist is complete only after the full active Worker source has been mapped and every protected route is accounted for. It does not authorize deployment. Do not edit or deploy production Worker code until the complete source, D1 schema, approved age policy, staging results, and rollback plan are available.
