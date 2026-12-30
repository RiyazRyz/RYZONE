# RIYZONE — Worker patch for race-safe calls and stale-call leases

Status: integration patch only. Not deployed. Use only after the additive SQL migration has passed in staging.

## Prerequisites

1. Apply `BACKEND_SOCIAL_CALL_GIFT_D1_MIGRATION.sql` to disposable staging D1.
2. Apply `BACKEND_SOCIAL_CALL_RACE_LEASE_MIGRATION.sql` once, in order.
3. Integrate these edits into the exact deployed Worker source. The repository `worker.js` is a placeholder and must not be replaced with this patch.
4. The existing call route patch is in `WORKER_SOCIAL_CALL_GIFT_ROUTE_PATCH.md`.

## Lease policy in this staging patch

- Heartbeat cadence: 30 seconds.
- Server lease: 90 seconds.
- Only authenticated participants can renew an accepted call.
- A lease that has already expired cannot be revived.
- These are staging defaults, not a production policy approval.

## A. Shared constants and error mapper

Add near the Worker helpers:

```js
const CALL_LEASE_SECONDS = 90;

function isActiveCallGuardError(error) {
  const message = String(error?.message || error || "");
  return message.includes("call_participant_already_active");
}
```

Do not expose database error text to clients.

## B. Invite route: keep idempotency first, catch the database guard

Keep the existing validation, mutual-friend/block checks, idempotency lookup, expired-pending cleanup, and friendly active-call pre-check.

Before the friendly active-call pre-check, finalize expired accepted leases for either participant. This ordering matters: otherwise the pre-check would still see a stale row as accepted and incorrectly return HTTP 409:

```js
await db.prepare(`
  UPDATE game_call_invites
  SET status = 'ended', ended_at = unixepoch()
  WHERE status = 'accepted'
    AND (lease_expires_at IS NULL OR lease_expires_at <= unixepoch())
    AND (caller_uid = ? OR recipient_uid = ?)
`).bind(user.uid, user.uid).run();
```

Then wrap only the insert in a try/catch. Keep the existing insert SQL and response:

```js
let inserted;
try {
  inserted = await db.prepare(`
    INSERT INTO game_call_invites
      (call_id, room_id, caller_uid, recipient_uid, match_id, status,
       created_at, expires_at, client_request_id)
    VALUES (?, ?, ?, ?, ?, 'pending', unixepoch(), unixepoch() + 60, ?)
  `).bind(callId, roomId, user.uid, friendUid, matchId, clientRequestId).run();
} catch (error) {
  if (isActiveCallGuardError(error)) {
    return json({ ok: false, error: "You or your friend already has a pending or active call" }, 409, corsHeaders);
  }
  throw error;
}
if (!inserted.success || Number(inserted.meta?.changes || 0) !== 1) {
  return json({ ok: false, error: "Call invitation could not be created" }, 409, corsHeaders);
}
```

The trigger is the final race-safe guard. The earlier SELECT is only a user-friendly pre-check.

## C. Respond route: initialize lease atomically on acceptance

Replace the current conditional UPDATE with:

```js
const status = body.accept ? "accepted" : "declined";
let changed;
try {
  changed = await db.prepare(`
    UPDATE game_call_invites
    SET status = ?,
        responded_at = unixepoch(),
        last_activity_at = CASE WHEN ? = 'accepted' THEN unixepoch() ELSE NULL END,
        lease_expires_at = CASE WHEN ? = 'accepted'
          THEN unixepoch() + ? ELSE NULL END
    WHERE call_id = ? AND recipient_uid = ? AND status = 'pending'
      AND expires_at > unixepoch()
  `).bind(status, status, status, CALL_LEASE_SECONDS, callId, user.uid).run();
} catch (error) {
  if (isActiveCallGuardError(error)) {
    return json({ ok: false, error: "You or your friend already has another pending or active call" }, 409, corsHeaders);
  }
  throw error;
}
if (!changed.success || Number(changed.meta?.changes || 0) !== 1) {
  return json({ ok: false, error: "Call invitation was already handled or expired" }, 409, corsHeaders);
}
```

Keep the existing participant authorization, expiry check, mutual-friend/block check, and notification logic. A failed trigger means the overlapping call must not become accepted.

## D. Add authenticated heartbeat route

Add before the unknown-endpoint handler:

```js
if (path === "/game/social/calls/heartbeat" && request.method === "POST") {
  const body = await readJson(request);
  const callId = cleanId(body.callId);
  if (!callId) {
    return json({ ok: false, error: "Call ID is required" }, 400, corsHeaders);
  }

  let renewed;
  try {
    renewed = await db.prepare(`
      UPDATE game_call_invites
      SET last_activity_at = unixepoch(),
          lease_expires_at = unixepoch() + ?
      WHERE call_id = ?
        AND status = 'accepted'
        AND (caller_uid = ? OR recipient_uid = ?)
        AND lease_expires_at > unixepoch()
    `).bind(CALL_LEASE_SECONDS, callId, user.uid, user.uid).run();
  } catch (error) {
    if (isActiveCallGuardError(error)) {
      return json({ ok: false, error: "Call state conflicts with another active call",
        mediaReady: false }, 409, corsHeaders);
    }
    throw error;
  }

  if (!renewed.success || Number(renewed.meta?.changes || 0) !== 1) {
    await db.prepare(`
      UPDATE game_call_invites
      SET status = 'ended', ended_at = unixepoch()
      WHERE call_id = ?
        AND status = 'accepted'
        AND (lease_expires_at IS NULL OR lease_expires_at <= unixepoch())
        AND (caller_uid = ? OR recipient_uid = ?)
    `).bind(callId, user.uid, user.uid).run();

    return json({ ok: false, error: "Call is no longer active; start a new invitation",
      mediaReady: false }, 410, corsHeaders);
  }

  return json({ ok: true, status: "accepted",
    leaseSeconds: CALL_LEASE_SECONDS, mediaReady: false }, 200, corsHeaders);
}
```

A heartbeat is only a signalling-presence lease. It does not prove that microphone, camera, or media transport is connected.

## E. End route: make ending idempotent

Replace the current end UPDATE with this participant-scoped lookup/update pattern:

```js
const owned = await db.prepare(`
  SELECT status FROM game_call_invites
  WHERE call_id = ? AND (caller_uid = ? OR recipient_uid = ?)
  LIMIT 1
`).bind(callId, user.uid, user.uid).first();

if (!owned) return json({ ok: false, error: "Call not found" }, 404, corsHeaders);
if (owned.status === "ended" || owned.status === "declined" || owned.status === "expired") {
  return json({ ok: true, status: owned.status }, 200, corsHeaders);
}
if (owned.status !== "accepted") {
  return json({ ok: false, error: "Call is not active" }, 409, corsHeaders);
}

await db.prepare(`
  UPDATE game_call_invites
  SET status = 'ended', ended_at = unixepoch()
  WHERE call_id = ? AND status = 'accepted'
    AND (caller_uid = ? OR recipient_uid = ?)
`).bind(callId, user.uid, user.uid).run();

return json({ ok: true, status: "ended" }, 200, corsHeaders);
```

## F. Status route: finalize expired leases before listing

At the start of the status handler, run both cleanup statements:

```js
await db.prepare(`
  UPDATE game_call_invites SET status = 'expired'
  WHERE status = 'pending' AND expires_at <= unixepoch()
    AND (caller_uid = ? OR recipient_uid = ?)
`).bind(user.uid, user.uid).run();

await db.prepare(`
  UPDATE game_call_invites SET status = 'ended', ended_at = unixepoch()
  WHERE status = 'accepted' AND (lease_expires_at IS NULL OR lease_expires_at <= unixepoch())
    AND (caller_uid = ? OR recipient_uid = ?)
`).bind(user.uid, user.uid).run();
```

Keep the existing participant-scoped SELECT. Never expose other users' call records.

## G. Staging acceptance tests

1. Two simultaneous invites from one caller to two friends: exactly one insert succeeds; the other receives HTTP 409.
2. Two simultaneous invites from different callers to the same recipient: exactly one insert succeeds.
3. Caller/recipient role crossover: the same UID cannot participate in two active calls in opposite roles.
4. Two simultaneous accepts of overlapping pending invitations: at most one changes to accepted.
5. A pending invite past its 60-second expiry does not block a new invite.
6. An accepted call remains active after its original invite expiry while its lease is valid.
7. No heartbeat from a non-participant can renew a lease.
8. Heartbeat after lease expiry returns HTTP 410 and cannot revive the call.
9. A participant can end the call; repeating end returns an idempotent terminal status.
10. Existing random chat, friend, team, age-profile, Premium, and coin routes pass regression tests.

## Deployment boundary

This patch is not deployed and is not a complete audio/video implementation. It provides only race-safe invitation state and server-side presence lease logic. Do not deploy to production until exact Worker integration, staging tests, timeout policy approval, and explicit production approval are complete.
