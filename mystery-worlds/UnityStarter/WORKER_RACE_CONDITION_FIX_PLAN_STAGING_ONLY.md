# RIYZONE Worker Race-Condition Fix Plan — Staging Only

**Date:** 2026-12-30  
**Scope:** Follow-up implementation specification for the findings in `WORKER_SOURCE_STATIC_SECURITY_REVIEW_2026-12-30.md`.

**Status:** Proposal only. This is not executable Worker code, not a D1 migration, and not deployed. Apply only after confirming the exact active Cloudflare Worker source and current D1 schema.

## A. Team invite acceptance

### Required invariant
A membership row may be created only when this request successfully changes the matching invite from `pending` to `accepted`.

### Patch shape
1. Keep the recipient UID and invite ID in the conditional UPDATE.
2. Require `status = 'pending'` and `expires_at > unixepoch()` in the UPDATE predicate.
3. In the following INSERT, select the invite only when the database confirms the immediately preceding UPDATE changed exactly one row. Validate SQLite/D1 `changes()` semantics with a minimal staging query before relying on it.
4. Add or confirm a uniqueness constraint preventing duplicate active membership for the same (team_id, user_uid), accounting for any historical inactive membership rows.
5. Return conflict when the guarded transition did not occur; do not infer success from an already-accepted invite.

### Tests
- Two concurrent accepts: one accepted transition, one membership.
- Accept racing with decline: one terminal state; membership exists only if accepted won.
- Retry after accepted: no second membership and stable idempotent response.
- Expired invite: no membership inserted.

## B. Team leave

### Required invariant
Leader reassignment and team cancellation must occur only if the requesting user's active membership was actually removed.

### Patch shape
1. Make the membership UPDATE conditional on active membership and the correct team/user pair.
2. Guard leader reassignment and empty-team cancellation with a validated success condition from that UPDATE.
3. Keep reassignment and cancellation in the same D1 batch only if D1's transaction semantics and `changes()` behavior are proven for the exact statement sequence.
4. If the database cannot reliably express the guard, use a transaction-safe redesign rather than relying on a later JavaScript change-count check.

### Tests
- Two simultaneous leave requests by the same member.
- Leader leaves while another member leaves.
- Last two members leave concurrently.
- Leave races with invite acceptance.
- Verify exactly one leader when the team remains active, and no active members in a cancelled team.

## C. Friend-message send racing with block

### Required invariant
A message must not be inserted if either participant has blocked the other or the friendship/room is no longer active at the moment the message is inserted.

### Patch shape
1. Keep the existing authentication, friendship, and block checks for clear early errors.
2. Make the final message INSERT conditional on a fresh database predicate that rechecks:
   - room belongs to the authenticated sender and intended recipient;
   - room state is active;
   - mutual friendship still exists;
   - neither direction of block exists.
3. Check the INSERT's affected-row count. A zero-row insert must return a conflict/forbidden response without reporting message success.
4. Do not reactivate an ended room unless the reactivation UPDATE itself changes exactly one row and the same current friendship/block predicates hold.
5. Confirm the block route and send route use a consistent lock/transaction strategy in D1.

### Tests
- Send races with sender blocking recipient.
- Send races with recipient blocking sender.
- Send races with friendship removal.
- Two concurrent room reactivations.
- Message retry with the same client request ID.
- Verify no post-block message row is inserted.

## D. Age policy and rate limits — separate release gates

These are not solved by the race-condition patch.

1. Write a product-approved age policy for each feature before implementation.
2. Enforce it on the server for every applicable route; do not rely on client Safe Mode.
3. Define an explicit behavior for missing age profiles.
4. Keep self-declared age assurance distinct from verified age assurance.
5. Add edge/server rate limits for team invites, friend requests, reports, messages, and random matching.
6. Test limits across multiple Worker instances; an in-memory per-isolate counter is not sufficient for a global limit.

## E. D1 schema inspection required

Before writing migration SQL, inspect the active staging database:

- `PRAGMA table_info(team_members)`
- `PRAGMA index_list(team_members)`
- `PRAGMA index_list(team_invites)`
- `PRAGMA table_info(friend_rooms)`
- `PRAGMA table_info(friend_messages)`
- `PRAGMA index_list(friend_messages)`
- Relevant triggers for team, friendship, block, and message tables.

Record exact table/column/index/trigger names. Do not assume names from this plan if the deployed schema differs.

## F. Acceptance gates

A patch is ready for review only when all are true:

- [ ] Exact active Worker source is confirmed.
- [ ] Exact staging D1 schema and indexes are captured.
- [ ] SQL semantics for guarded state transition are verified on staging D1.
- [ ] Race tests A and B pass under concurrent requests.
- [ ] Send-vs-block tests pass under concurrent requests.
- [ ] Existing route response contracts remain compatible with the frontend.
- [ ] Age policy and server enforcement are approved.
- [ ] Rate limits are implemented and tested.
- [ ] No production deployment occurs before explicit approval.

## G. Non-goals

This plan does not implement WebRTC, camera/microphone access, group video calls, paid membership, coin deductions, or promotional gifts. It does not authorize a production database migration.
