# RIYZONE Age Policy — Route Enforcement Checklist
Date: 2026-12-30
Scope: Static review of the Worker source pasted in the conversation. This is an implementation checklist, not a claim that enforcement is deployed.

## 1. Current findings

- `/age/profile` validates a date, derives `age_group` on the server, and stores DOB encrypted. The client cannot directly set `ageGroup` or `ageAssuranceStatus`.
- `/age/status` returns the stored age group and assurance status.
- The pasted route handlers do not call a shared age-policy guard before chat, friend, team, profile, wallet, or premium operations.
- `self_declared` is not the same as verified age. Do not treat a self-declared adult profile as proof of adulthood or use it to unlock adult-only functionality.
- The pasted code contains no explicit age-policy handling for video/audio calls, media uploads, gifts, or purchase flows. These must be checked in their actual handlers/services before release.
- A route-level guard must run after Firebase authentication and before reading/mutating feature data. Each sensitive mutation must also enforce policy in its final database transaction to avoid check-then-act races where relevant.

## 2. Shared policy contract to implement

Create one server-owned policy resolver, conceptually `getAgePolicy(db, uid)`, and a small guard, conceptually `requireFeatureAccess(policy, feature)`. Names here are proposals, not existing functions.

Required states:
1. `unknown`: no age profile or unreadable/invalid profile.
2. `minor_self_declared`: age group is kids and assurance is self-declared.
3. `adult_self_declared`: age group is adult and assurance is self-declared.
4. `verified_minor` / `verified_adult`: only if a trusted verification process actually exists and writes these states.
5. `restricted_review`: malformed, inconsistent, unsupported, or disputed records.

Rules:
- Unknown, inconsistent, or unavailable age state must fail closed for age-sensitive features; do not silently default to adult.
- Do not accept age, age group, assurance status, guardian consent, or policy overrides from request JSON.
- A self-declared age can inform conservative safety restrictions, but must not be treated as verified adulthood.
- Keep minors in an age-appropriate Safe Mode. Do not expose minors to random stranger matching or adult-only social features.
- Do not offer minors paid coin purchases, gifting of paid value, or other age-restricted commerce through these routes. Any permitted free, non-transferable reward must have a separate abuse-reviewed policy.
- Provide reporting, blocking, account safety, and support routes to all users, including minors.
- Return minimal policy information to the client. Never return DOB, ciphertext, IV, encryption key, or internal verification evidence.
- Log policy decisions without DOB or message content.

## 3. Route-by-route enforcement map

### Health and authentication
| Route | Required handling |
|---|---|
| `GET /health` | Public operational health only. No user data. |
| `POST /auth` | Firebase authentication test only. Do not treat successful login as age verification. |
| All other routes | Resolve age state after Firebase auth. Age-profile creation/status and safety/support exceptions may run without an existing profile. |

### Age profile
| Route | Required handling |
|---|---|
| `POST /age/profile` | Allow creation when no profile exists. Derive age group server-side. Keep status self-declared unless a real verification process exists. Rate-limit attempts. Use an atomic unique insert; do not rely only on a prior SELECT. |
| `GET /age/status` | Allow. Return only minimal status. Missing profile remains unknown/restricted, never adult by default. |
| DOB correction/support | No correction route is present in the pasted source. Provide a controlled support process; do not let clients overwrite DOB or assurance fields. |

### Profile
| Route | Required handling |
|---|---|
| `GET /profile/me` | Allow own profile access. If age is unknown, do not infer adulthood from profile fields. |
| `POST /profile/update` | Allow age-appropriate profile editing. Apply stricter visibility/content rules for minors. Reject age, DOB, age-group, assurance, or policy fields if supplied; never persist them through the public-profile update. |
| `GET /chat/partner-profile` | Keep stranger profile data minimal. Prefer disabling this route for minors if stranger chat is disabled. |

### Random Chat
| Route | Required handling |
|---|---|
| `POST /chat/find` | Block minors and unknown/restricted age states from stranger matching. Require the allowed adult assurance level defined by product policy; self-declared adult must not automatically count as verified adult. |
| `GET /chat/status` | Do not expose or restore an active stranger room for a user whose policy disallows it. End/release stale or disallowed room reservations safely. |
| `POST /chat/send` | Re-check policy and active-room eligibility before insert. |
| `GET /chat/messages` | Re-check policy and room eligibility before returning message history. |
| `GET /chat/partner-profile` | Same restriction as random chat; avoid revealing stranger identity/profile. |
| `POST /chat/end` | Always allow. Safety exit must never be blocked by age policy. |
| `POST /chat/block` | Always allow. Keep block operation available even if the room is no longer active; consider a separate UID-based block path so a stale room cannot prevent safety action. |
| `POST /chat/report` | Always allow reporting for a valid participant relationship; preserve evidence safely and rate-limit abuse. Reporting must not require the user to continue chatting. |

### Friends and friend chat
| Route | Required handling |
|---|---|
| `POST /friends/request` | Apply minor-safe discovery/request rules. If minor-to-minor connections are supported, enforce age-band and consent rules server-side. Do not permit adult-minor friend initiation by default. |
| `GET /friends/requests/incoming`, `GET /friends/requests/outgoing` | Return only requests allowed by the recipient's policy; filter stale or prohibited cross-age requests. |
| `GET /friends/status` | Allow minimal relationship status; do not reveal restricted profile data. |
| `POST /friends/respond` | Re-check both users' current policy and block state inside the atomic acceptance path. Reject prohibited age-band relationships. |
| `GET /friends/list` | Return only valid, policy-allowed accepted relationships. |
| `POST /friends/remove` | Always allow removing a connection. |
| `POST /friends/favorites/add`, `POST /friends/favorites/remove`, `GET /friends/favorites` | Apply only to relationships that remain policy-allowed. Removing a favorite should always be allowed. |
| `POST /friends/block`, `POST /friends/unblock`, `GET /friends/blocked` | Blocking must always be available. Unblock may be allowed, but must not automatically restore friendship or chat access. |
| `GET /friends/privacy`, `POST /friends/privacy` | Allow privacy tightening for all. Minor defaults should be restrictive; do not let a minor enable a setting that violates the age policy. |
| `GET /friends/notifications`, `POST /friends/notifications/read` | Allow, but suppress notifications for prohibited relationships/actions. Keep notification data minimal. |
| `POST /friends/messages/send`, `GET /friends/messages` | Require an active, age-policy-allowed mutual friendship and no block. Re-check policy in the final message-write transaction to prevent a block/age-state race. |

### MYSTERY WORLDS teams
| Route | Required handling |
|---|---|
| `POST /teams/create` | Allow only if the user's age state is permitted for multiplayer team play. For minors, use a minor-safe, age-banded environment; unknown/restricted states should not enter public matchmaking. |
| `GET /teams/me` | Allow own team status with minimal member data. Filter or redact data if a team violates age-band policy. |
| `POST /teams/invites` | Require mutual friendship, no block, compatible age bands, eligible invitee, and current capacity. Validate inviter and invitee policy immediately before insert. |
| `GET /teams/invites/incoming` | Return only unexpired invitations compatible with the invitee's current policy. |
| `POST /teams/invites/respond` | Re-check both parties' policy, friendship, block state, team status, capacity, and membership in the same transaction that accepts the invite. A stale preliminary read must not authorize joining. |
| `POST /teams/ready` | Require current eligible membership. Re-check age-policy eligibility before marking ready and before the team transitions to ready/start. |
| `POST /teams/leave` | Always allow leaving. Ensure follow-up leader reassignment/cancellation occurs only if the membership removal actually changed one row. |

### Premium and coins
| Route | Required handling |
|---|---|
| `GET /premium/status` | Allow read-only status. Do not expose payment details. |
| `GET /coins/wallet`, `GET /coins/history` | Read-only display may be allowed with age-appropriate UI. Do not create paid purchase capability from these endpoints. |
| Purchase, transfer, redemption, gift, reward, or entitlement mutation routes | Not present in the pasted source. Before implementing, require a separate age-aware policy, trusted payment verification, guardian/legal compliance where applicable, idempotency, and server-side entitlement checks. Never trust client-supplied payment success. |

## 4. Cross-cutting checks required

- Add rate limits to age-profile creation, friend requests, reports, team invitations, and message sending.
- Add database constraints/indexes and transaction-level predicates for one age profile per user, allowed age-band relationships, team membership, and policy-sensitive actions. Verify the actual D1 schema first.
- Decide how an age-profile change, correction, or newly restricted status affects existing rooms, friendships, team membership, notifications, and entitlements. Do not leave prohibited active sessions running.
- Ensure notification text/data does not disclose DOB or age verification details.
- Keep support/report/block/leave/end paths available even when access to social features is denied.
- Use consistent response codes and non-revealing error messages; avoid telling an attacker which age state another user has.
- Audit all other Worker routes and background jobs not included in the pasted source. This checklist cannot cover code that was not supplied.

## 5. Important issues visible in the pasted code

1. No shared age-policy lookup or guard is called by the feature routes.
2. `validateDateOfBirth` and the age helper functions are present, but only profile creation uses them; they do not enforce access elsewhere.
3. `age_assurance_status = 'self_declared'` is stored. There is no verified-age flow in the supplied code.
4. Random Chat currently matches any authenticated account; no age check appears in `findPartner`, message read/send, or room status.
5. Friend and team routes do not check either participant's age band.
6. DOB encryption uses AES-GCM with a fresh 12-byte IV, which is good, but the shown encryption call does not bind ciphertext to a user/purpose using additional authenticated data (AAD). Consider a stable, versioned AAD value such as an application namespace plus UID, and plan compatible migration/decryption before changing stored records. Never change ciphertext format blindly.
7. The fallback display name is still `RYZON User` in two profile paths. Branding should be `RIYZONE User`; this is separate from age enforcement.
8. The shown code's age-profile check-then-insert is vulnerable to concurrent create attempts unless the database has a unique constraint on `user_uid`; verify the schema and rely on an atomic insert result.

## 6. Staging test checklist (must pass before release)

- [ ] No age profile: random chat find/send/read and team create/invite/accept are denied safely.
- [ ] Self-declared minor: stranger matching is denied; age-appropriate private/team rules are enforced.
- [ ] Self-declared adult: no adult-only access is granted solely because the client claims adulthood.
- [ ] Verified adult: only the approved adult policy is enabled.
- [ ] Verified minor: minor-safe policy remains enforced.
- [ ] Malformed or inconsistent age row: fail closed without crashing.
- [ ] Concurrent age-profile creation: exactly one profile is stored.
- [ ] Minor-to-adult friend request and invite: rejected according to policy.
- [ ] Two compatible minor accounts: only permitted age-banded features are available.
- [ ] Block/report/end/leave remain usable for restricted users.
- [ ] A block or policy change racing with friend-message send prevents prohibited message insertion.
- [ ] A policy change racing with team invite acceptance prevents prohibited membership insertion.
- [ ] Existing random chat room becomes inaccessible and reservations are cleaned when policy becomes restrictive.
- [ ] No API response or log contains DOB, ciphertext, IV, or encryption key.
- [ ] Notifications do not disclose age or DOB.
- [ ] Paid purchase/gift/transfer routes reject minors and unknown age states; test only in a safe staging environment.
- [ ] Rate limits and abuse controls are verified under repeated requests.
- [ ] All tests run against a staging D1 database and staging Worker, never production.

## 7. Release gates and next dependency

Do not deploy an age-policy patch from this checklist alone. Before executable code or SQL is prepared:
1. Obtain the exact currently deployed Worker source, including routes/helpers not present in this paste.
2. Inspect the real D1 schema, indexes, triggers, and constraints read-only.
3. Confirm the product's age-band policy and what counts as trusted age assurance.
4. Implement the shared guard and transaction-level checks against the verified source/schema.
5. Run the staging tests above, then review before any production deployment.

Status: documentation only. No Worker source, D1 database, Firebase configuration, or production service was changed by this checklist.
