# RIYZONE Worker Source Review — Team, Age, Friends and Random Chat

**Review basis:** the Worker source pasted by the project owner in the conversation on 2026-12-30. This document records a static review of that pasted text only. It does not establish that the pasted text exactly matches the currently deployed Cloudflare Worker.

**Deployment status:** no Worker deployment, D1 migration, production write, or live API test was performed during this review.

## Release-blocking findings

### 1. Team invite acceptance can insert a member after a failed state transition

In `/teams/invites/respond`, the D1 batch first changes a pending invite to accepted, then inserts the member by selecting any invite row already in accepted state. The second statement does not prove that the first statement changed exactly one row in this same batch.

A concurrent retry can therefore see an already-accepted invite in the second statement even when its own first UPDATE changed zero rows. The code later returns 409 based on the first statement's change count, but that response does not undo a successful second INSERT. D1 batch atomicity on SQL errors does not automatically roll back a batch merely because an UPDATE changed zero rows.

**Required correction:** make the membership INSERT conditional on the immediately preceding state transition having changed exactly one row (for example, validate SQLite `changes()` behavior in D1), and add a database uniqueness guard for one active membership per user if the schema can support it. Confirm the result with concurrent accept/accept and accept/decline tests on staging D1.

### 2. Team leave batch is not logically atomic on a zero-row membership update

In `/teams/leave`, leader reassignment and empty-team cancellation are separate statements after the membership UPDATE. If the first UPDATE changes zero rows because of a race, the later statements can still run. The code checks the first statement only after the batch has completed.

**Required correction:** gate subsequent statements on the first membership UPDATE changing exactly one row, and verify all three statements' change counts and final team state in staging.

### 3. Friend-message send has a block/reactivation race

In `/friends/messages/send`, the code checks blocks, reads room status, and may reactivate an ended room. The reactivation check tests `success`, but not `meta.changes === 1`. A concurrent block can change the room to blocked after the earlier checks; the later message INSERT does not itself require the room to remain active or the friendship to remain unblocked.

**Required correction:** make the message INSERT conditional on the room still being active, the friendship still being mutual, and neither user having blocked the other at insertion time. Require the reactivation UPDATE to change exactly one row. Test send-vs-block races in staging.

### 4. Age profile is recorded but not enforced by these routes

The Worker derives `age_group` on the server and stores an encrypted DOB, which is a useful foundation. However, the shown team, friend-request, friend-chat, and random-chat routes do not read the age profile or apply age-based server-side access rules. A client-only Safe Mode can be bypassed by calling the API directly.

**Required correction:** define the age policy first, then enforce it in server-side route authorization for every affected feature. Missing age profile must have an explicit policy. Do not treat a self-declared DOB as verified age assurance; the response correctly labels it `self_declared`.

### 5. Rate limiting is not visible in the pasted Worker

No per-user or per-IP rate limiting is visible for login-authenticated requests, team invitations, friend requests, reports, messages, or random matching. Request-body limits alone do not prevent high-volume abuse.

**Required correction:** add and test rate limits at the server/edge layer, with separate sensible limits for sensitive write routes. Ensure limits do not expose private account information.

## Additional findings to verify

### 6. Friend-request and friend-accept race behavior

Friend-request creation performs read-before-insert checks. Concurrent requests may race unless the D1 schema has suitable unique constraints. Inspect indexes and constraints for logical request pairs and friendship pairs.

Friend acceptance checks the first UPDATE's change count, while the two friendship INSERTs use `INSERT OR IGNORE`. This is safer against duplicate friendship rows than the team acceptance flow, but the concurrent accept/reject outcome still needs staging verification.

### 7. Team invite creation needs duplicate and recipient-state guards

The invite route checks team capacity, friendship, online presence, and whether the recipient already has an active team before inserting. Those checks can become stale before INSERT. Confirm database uniqueness/partial-index protection for duplicate pending invites and ensure accept-time guards remain authoritative.

### 8. Ready transition should be guarded against stale membership

The ready route updates a member and then separately updates team status. Verify that the team-status transition only follows a successful membership readiness update and that the final four-member/four-ready condition is protected under concurrent requests.

### 9. Profile fallback still uses old branding

The profile fallback strings are `"RYZON User"`. Replace with the approved `"RIYZONE User"` branding when updating the source.

### 10. DOB encryption should be reviewed for user binding and key operations

AES-GCM uses a fresh 12-byte IV, which is appropriate. The shown encryption does not use additional authenticated data (AAD) tied to the user's UID or record purpose. Consider binding ciphertext to the user and field context with AAD, but only alongside a deliberate migration/compatibility plan. Do not rotate or replace `AGE_ENCRYPTION_KEY` without a key-management and data-migration plan.

### 11. Firebase token checks

The code verifies RS256 signature, key ID, issuer, audience, expiry, issue time, auth time, and subject. Review whether the production policy also requires a maximum token age, revocation handling, and additional Firebase claim checks. These choices must be made consistently with the app's login/session behavior.

### 12. Notification helper behavior

The helper intentionally catches notification insert errors and logs them, so the primary action can succeed. This avoids a false failure after a successful write, but it can silently lose an in-app notification. A durable retry/outbox mechanism is preferable if notifications are required for user-visible workflows. Confirm the actual table schema and operational monitoring before changing this behavior.

## Positive observations

- The pasted source uses parameterized SQL bindings for the shown queries.
- Firebase ID tokens are verified cryptographically against Google's public signing keys rather than trusting a client-provided UID.
- Request JSON is size-limited and UTF-8 decoded strictly.
- The DOB is encrypted at rest in the shown age-profile route; the client cannot submit its own `ageGroup` or assurance status.
- Friend and random-chat block checks are present in the shown routes.
- Team capacity is checked against four active members in multiple places.

## Staging verification required before deployment

1. Concurrent team invite accept/accept: exactly one membership row and one accepted outcome.
2. Concurrent team invite accept/decline: exactly one terminal invite state and matching membership state.
3. Concurrent team leave requests: no orphaned active membership, incorrect leader, or wrongly cancelled team.
4. Team ready requests racing with leave: no false `ready` state.
5. Friend-message send racing with block: no message accepted after the block takes effect.
6. Duplicate and crossed friend requests: no duplicate logical pending request or inconsistent friendship.
7. Age-policy tests for missing profile, self-declared minor, and adult profile on every age-gated route.
8. Rate-limit tests for team invites, friend requests, reports, messages, and random matching.
9. Notification insert failure: primary action outcome and notification retry/monitoring behavior are both explicit.
10. Firebase token expiry, malformed claims, unknown key ID, and key-service outage tests.

## Safe next integration step

Use this review to prepare a focused patch against the exact source that is confirmed active in Cloudflare. Keep the current deployed source unchanged until the proposed changes pass staging D1 tests. Do not replace a repository placeholder Worker file with an unverified pasted fragment.
