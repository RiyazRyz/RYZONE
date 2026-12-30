# RIYZONE — social call concurrency and stale-call fix design

Status: design proposal only. This file does not change the Worker, run SQL, or deploy anything.

## Evidence reviewed

The supplied Worker source includes teams, age profiles, Premium, coins, random chat, friends, and friend messaging. It does not include the four `/game/social/calls/*` handlers from the separate route patch. The repository migration currently creates `game_call_invites` with pending/accepted/declined/expired/ended states, but has no participant-lock table, no uniqueness rule covering both caller and recipient, and no accepted-call heartbeat/lease fields.

The existing invite route patch uses a read-then-insert check. Two concurrent requests can both pass that check. The acceptance test plan correctly marks this as a release blocker.

## 1. Database-enforced one-active-call invariant

Use SQLite triggers on `game_call_invites` so the invariant is checked by the database during the write, not only by a prior Worker read.

An active call record for a user means:
- `status = 'accepted'`, or
- `status = 'pending' AND expires_at > unixepoch()`.

A participant is either `caller_uid` or `recipient_uid`. The guard must compare both roles, so a user cannot be caller in one record and recipient in another.

### Proposed additive SQL

```sql
CREATE TRIGGER IF NOT EXISTS trg_game_call_invites_one_active_insert
BEFORE INSERT ON game_call_invites
WHEN NEW.status IN ('pending', 'accepted')
 AND EXISTS (
   SELECT 1
   FROM game_call_invites existing
   WHERE (
     existing.status = 'accepted'
     OR (existing.status = 'pending' AND existing.expires_at > unixepoch())
   )
   AND (
     existing.caller_uid IN (NEW.caller_uid, NEW.recipient_uid)
     OR existing.recipient_uid IN (NEW.caller_uid, NEW.recipient_uid)
   )
 )
BEGIN
  SELECT RAISE(ABORT, 'call_participant_already_active');
END;

CREATE TRIGGER IF NOT EXISTS trg_game_call_invites_one_active_update
BEFORE UPDATE OF status, caller_uid, recipient_uid, expires_at
ON game_call_invites
WHEN NEW.status IN ('pending', 'accepted')
 AND EXISTS (
   SELECT 1
   FROM game_call_invites existing
   WHERE existing.call_id <> NEW.call_id
     AND (
       existing.status = 'accepted'
       OR (existing.status = 'pending' AND existing.expires_at > unixepoch())
     )
     AND (
       existing.caller_uid IN (NEW.caller_uid, NEW.recipient_uid)
       OR existing.recipient_uid IN (NEW.caller_uid, NEW.recipient_uid)
     )
 )
BEGIN
  SELECT RAISE(ABORT, 'call_participant_already_active');
END;
```

Why this approach:
- SQLite serializes writes; the trigger evaluates the conflict check as part of the insert/update.
- It covers both participant positions and concurrent invite attempts.
- Expired pending records do not block new calls even if a cleanup query has not yet marked them expired.
- Accepted calls remain active until ended or explicitly expired by a server-authoritative lifecycle policy.
- No lock rows need to be manually released after decline/end, avoiding orphan-lock cleanup bugs.

Worker handling required:
- Keep the friendly pre-check for a fast 409 response, but treat it only as an optimization.
- Catch the trigger constraint error around the insert and return HTTP 409 with a generic “You or your friend already has a pending or active call” message.
- Do not return raw SQL/constraint text to clients.
- Preserve idempotent retry behavior for the same `(caller_uid, client_request_id)`. Check the existing idempotency row before attempting a new insert, as the current route does.
- Do not convert an accepted call to expired merely because the original invitation's 60-second response window has passed.

## 2. Stale accepted-call lifecycle

The current route has no heartbeat or server lease. If a client disappears without calling `/end`, the accepted row remains active indefinitely. Do not clear accepted calls based only on a client-provided timestamp or a client-side timer.

Add explicit server-owned lifecycle fields in a separate migration after agreeing a timeout policy:

```sql
ALTER TABLE game_call_invites
ADD COLUMN last_activity_at INTEGER;

ALTER TABLE game_call_invites
ADD COLUMN lease_expires_at INTEGER;

CREATE INDEX IF NOT EXISTS idx_game_call_invites_lease
ON game_call_invites (status, lease_expires_at);
```

Proposed behavior (timeout values require product approval):
1. On successful acceptance, initialize `last_activity_at` and `lease_expires_at` using server time.
2. Add an authenticated heartbeat route. Only caller or recipient of that accepted call may renew it.
3. Renew only while `status = 'accepted'` and the current lease has not already expired.
4. On status/invite requests, expire accepted rows whose server lease has elapsed, setting `status = 'ended'` and `ended_at = unixepoch()`.
5. The `/end` route remains idempotent for the participant and must release the active-call state by changing the call status.
6. If heartbeat fails, clients should show the call as disconnected and must not claim media is connected.

Do not ship arbitrary heartbeat/lease durations without product approval and tests. A reasonable starting proposal for staging is heartbeat every 30 seconds with a 90-second lease, but these values are not yet approved or implemented.

## 3. Required route adjustments

- Invite: database trigger is the final concurrency guard. Map its conflict to HTTP 409.
- Respond: retain the conditional pending-to-accepted update with `expires_at > unixepoch()`. The update trigger is a second guard if a different active call exists.
- End: update accepted call to ended; repeated end can return an idempotent ended result if the record belongs to the caller.
- Status: do not expose other users' calls; return only records where the authenticated UID is caller or recipient.
- Heartbeat: add only after lease columns and timeout policy are approved.
- Notifications remain best-effort and must not roll back a successful call-state transition.

## 4. Tests required before release

1. Two concurrent invites from the same caller to different friends: only one pending row succeeds.
2. Two concurrent invites to the same recipient from different callers: only one pending row succeeds.
3. Caller/recipient role crossover: a user cannot be caller in one active invite and recipient in another.
4. An expired pending row does not block a new invite.
5. An accepted call blocks a new invite even after the original 60-second invitation expiry.
6. A declined/ended call does not block a later invite.
7. Concurrent accept/decline: only one transition succeeds.
8. Concurrent acceptance of overlapping invitations: at most one becomes accepted.
9. Heartbeat from a non-participant is rejected.
10. Heartbeat after lease expiry cannot revive an ended call.
11. Expired lease is cleaned using server time only.
12. Repeated end and repeated idempotency requests do not create duplicate records.

## 5. Deployment boundary

- Apply the additive SQL only to a disposable staging D1 database first.
- Integrate route changes into the exact deployed Worker source; do not replace the repository placeholder `worker.js`.
- Run all concurrency and lifecycle tests in staging.
- Verify existing random chat, friend, team, age-profile, Premium, and coin routes remain unchanged.
- Production deployment requires explicit approval.

## 6. Explicit non-scope

This design is only for invitation state and server-side lifecycle. It does not implement WebRTC, audio/video transport, TURN/SFU, camera/microphone permissions, or four-player group calling. An accepted invite is not proof that a live call is connected.
