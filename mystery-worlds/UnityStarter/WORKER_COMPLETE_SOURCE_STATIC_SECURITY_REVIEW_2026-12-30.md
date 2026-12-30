# RIYZONE Worker Source Static Security Review — 2026-12-30

## Scope and evidence
Reviewed the complete Worker source pasted by the user in the conversation on 2026-12-30. The pasted source begins with ALLOWED_ORIGIN / FIREBASE_PROJECT_ID and ends with the closing braces of endRoom(). This is a static review of the pasted text only. It does not establish that the deployed Cloudflare Worker or repository worker.js is identical.

No D1 schema was inspected or changed. No Worker code was deployed. No live API or concurrency tests were run.

## Release-blocking findings

### P0 — Age policy is not enforced at protected route boundaries
The source creates and reads user_age_profiles in /age/profile and /age/status, but the shown route handlers for /chat/*, /friends/*, /teams/*, /coins/*, /premium/status, and profile operations do not load age state or call a shared server-side capability guard. A self-declared age_group is not verified age. Define an explicit policy for unknown, self_declared minor, self_declared adult, and verified states, then enforce it server-side before each protected operation. Keep report, block, and SOS access available according to the approved safety policy. Fail closed for age-gated capabilities.

### P0 — Team invite acceptance can insert membership after a lost transition
In /teams/invites/respond, the batch first conditionally changes a pending invite to accepted, then the INSERT selects any invite already in accepted state. The second statement does not prove that the first statement in this request changed exactly one row. A concurrent acceptor may therefore make the invite accepted and another request may still satisfy the INSERT predicate. Redesign the transition so membership insertion is causally tied to this request's successful claim, with a database-enforced uniqueness rule for active membership. Verify the actual D1 schema and transaction semantics before choosing the SQL fix.

### P0 — Team capacity and one-active-team invariants need database enforcement
The invite creation and acceptance flows perform pre-checks and conditional statements, but the source alone does not prove that concurrent requests cannot exceed four active members or place one user in multiple active teams. Confirm unique indexes/triggers and use atomic conditional transitions. Add concurrent staging tests for create/invite/accept/leave.

### P1 — Team leave follow-up statements are not gated on successful membership removal
/team/leave batches membership removal, leader reassignment, and empty-team cancellation. Only the first statement's changes are checked after the batch. The later statements can execute even if the membership removal changed zero rows. Gate follow-up state changes on a successful single-row removal and test leave-vs-accept and duplicate leave races.

### P1 — Friend message/block race
/friends/messages/send checks block and friendship state before inserting. /friends/block separately updates block state and room state. The send path does not re-check both conditions in the message INSERT transaction, so a message may race with a block. Reactivation of an ended room also checks only update success, not whether the conditional update changed a row. Add transactionally enforced block/friendship checks and concurrent send-vs-block tests.

### P1 — Friend request accept batch must validate all effects
/friends/respond checks only that the request status update changed a row. It does not verify that both directional friendship rows were inserted. Confirm schema constraints and inspect all batch result changes; ensure partial friendship state cannot be reported as success.

### P1 — Rate limiting and abuse controls are not visible
No route-level rate limiting is visible for authentication, matching, friend requests, reports, notifications, or team invitations. Add server-side limits with durable counters or an approved rate-limit service, plus abuse monitoring. Do not rely on client throttling.

## Additional correctness and security observations

- Replace all user-facing fallback strings "RYZON User" with the exact product spelling "RIYZONE User" after confirming no compatibility dependency.
- AES-GCM uses a fresh 12-byte random IV, which is good. Add stable, versioned AAD binding ciphertext to the user UID and purpose, and plan a compatible migration/read strategy before changing stored ciphertext format.
- /age/profile uses a read-before-insert check plus INSERT OR IGNORE. The insert is the effective race guard only if the schema has a unique constraint on user_uid; verify it.
- Date-of-birth is self-declared. Do not label self_declared as verified or grant adult-only access solely on that claim.
- /profile/update accepts any HTTPS photo host. Consider a trusted-host allowlist or image proxy and strict size/content validation at the media layer.
- /chat/report requires an active room. Ensure the product policy still permits reporting after a chat ends or when a user needs to report a past interaction.
- /friends/messages/send and several friend endpoints rely on schema constraints and multi-step checks; validate foreign keys, uniqueness, and transaction behavior against the real D1 schema.
- /health is unauthenticated and returns database connectivity only. Keep it free of secrets and internal exception details.
- Firebase JWT verification checks RS256, kid, aud, iss, expiry and key rotation. Review claim requirements against current Firebase ID token guidance and ensure malformed JWK/key fetch responses are handled safely.
- CORS uses a fixed allowed origin. Confirm the deployed web origin and any required native-app request behavior; CORS is not an authentication control.
- The shown Worker has no call signalling routes. Do not assume the earlier call/gift patch documents are integrated.

## Required next evidence
1. Export the exact active Cloudflare Worker source for the correct environment/version, compare it with this pasted source, and redact all secrets before sharing.
2. Provide read-only D1 schema evidence for relevant tables, indexes, and triggers: game_teams, game_team_members, game_team_invites, friend_requests, user_friends, friend_blocks, friend_message_rooms, friend_messages, user_age_profiles, and related constraints.
3. Confirm the intended age capability matrix, especially unknown and self-declared adult accounts.
4. Run synthetic staging tests for duplicate invite accept, capacity race, one-active-team race, leave-vs-accept, send-vs-block, friend accept/reject race, and age-policy bypass attempts.
5. Only after the above, prepare a minimal Worker patch and a separate migration if schema changes are required. Review and approve before production deployment.

## Status
Static review only. No Worker edits, D1 writes, staging execution, or production deployment performed.
