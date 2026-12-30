# RIYZONE Worker — four-player group-call integration patch

Status: integration patch only; NOT deployed. It is designed to be merged into the actual Worker source after the D1 migration. The repository's worker.js is a placeholder, so do not replace the live Worker with this document.

## Prerequisites

Run GROUP_CALL_FOUR_PLAYER_D1_MIGRATION.sql on a staging D1 database first. This patch uses the existing Worker conventions shown in WORKER_SOCIAL_CALL_GIFT_ROUTE_PATCH.md: authenticated `user.uid`, `db`, `readJson`, `cleanId`, `areMutualFriends`, `areFriendsBlocked`, and `json`. Confirm those helpers and the authentication boundary against the actual deployed Worker before integration.

## 1. Add database-enforced four-person capacity

Run this SQL after GROUP_CALL_FOUR_PLAYER_D1_MIGRATION.sql. Invited members reserve a slot; this prevents several simultaneous invitations from overbooking the room. The Worker must still handle unique constraints and return a clear capacity error.

```sql
CREATE TRIGGER IF NOT EXISTS trg_group_call_capacity_before_insert
BEFORE INSERT ON game_group_call_participants
WHEN NEW.status IN ('invited', 'accepted')
BEGIN
  SELECT CASE WHEN (
    SELECT COUNT(*) FROM game_group_call_participants
    WHERE room_id = NEW.room_id AND status IN ('invited', 'accepted')
  ) >= 4
  THEN RAISE(ABORT, 'group_call_room_full') END;
END;

CREATE TRIGGER IF NOT EXISTS trg_group_call_capacity_before_update
BEFORE UPDATE OF status ON game_group_call_participants
WHEN NEW.status IN ('invited', 'accepted')
 AND OLD.status NOT IN ('invited', 'accepted')
BEGIN
  SELECT CASE WHEN (
    SELECT COUNT(*) FROM game_group_call_participants
    WHERE room_id = NEW.room_id AND status IN ('invited', 'accepted')
  ) >= 4
  THEN RAISE(ABORT, 'group_call_room_full') END;
END;
```

## 2. Add routes before the existing UNKNOWN ENDPOINT block

```js
// RIYZONE — group call room signalling only. No audio/video media transport.
if (path === "/game/social/calls/group/create" && request.method === "POST") {
  const body = await readJson(request);
  const raw = Array.isArray(body.friendUids) ? body.friendUids : [];
  const friendUids = [...new Set(raw.map(value => cleanId(value)).filter(Boolean))];
  const matchId = body.matchId == null ? null : cleanId(body.matchId);

  if (friendUids.length < 1 || friendUids.length > 3 ||
      friendUids.includes(user.uid) || (body.matchId != null && !matchId)) {
    return json({ ok: false, error: "Choose one to three different friends" }, 400, corsHeaders);
  }

  for (const friendUid of friendUids) {
    if (await areFriendsBlocked(db, user.uid, friendUid) ||
        !await areMutualFriends(db, user.uid, friendUid)) {
      return json({ ok: false, error: "Every invitee must be an accepted, unblocked friend" }, 403, corsHeaders);
    }
  }

  const roomId = crypto.randomUUID();
  const now = Math.floor(Date.now() / 1000);
  const expiresAt = now + 120;
  const statements = [
    db.prepare(`
      INSERT INTO game_group_call_rooms
        (room_id, match_id, host_uid, status, max_participants, created_at, expires_at)
      VALUES (?, ?, ?, 'open', 4, ?, ?)
    `).bind(roomId, matchId, user.uid, now, expiresAt),
    db.prepare(`
      INSERT INTO game_group_call_participants
        (room_id, user_uid, role, status, invited_at, responded_at, joined_at)
      VALUES (?, ?, 'host', 'accepted', ?, ?, ?)
    `).bind(roomId, user.uid, now, now, now)
  ];
  for (const friendUid of friendUids) {
    statements.push(db.prepare(`
      INSERT INTO game_group_call_participants
        (room_id, user_uid, role, status, invited_at)
      VALUES (?, ?, 'invitee', 'invited', ?)
    `).bind(roomId, friendUid, now));
  }

  try {
    const results = await db.batch(statements);
    if (!results || results.length !== statements.length || results.some(r => !r || !r.success)) {
      return json({ ok: false, error: "Group call room could not be created" }, 409, corsHeaders);
    }
  } catch {
    return json({ ok: false, error: "Group call room is full or could not be created" }, 409, corsHeaders);
  }

  return json({ ok: true, roomId, status: "open", expiresAt,
    invitedCount: friendUids.length, maxParticipants: 4,
    cameraEnabled: false, microphoneEnabled: false, mediaReady: false }, 201, corsHeaders);
}

if (path === "/game/social/calls/group/respond" && request.method === "POST") {
  const body = await readJson(request);
  const roomId = cleanId(body.roomId);
  if (!roomId || typeof body.accept !== "boolean") {
    return json({ ok: false, error: "Invalid group call response" }, 400, corsHeaders);
  }

  const row = await db.prepare(`
    SELECT p.status, r.status AS room_status, r.expires_at, r.host_uid
    FROM game_group_call_participants p
    JOIN game_group_call_rooms r ON r.room_id = p.room_id
    WHERE p.room_id = ? AND p.user_uid = ? AND p.role = 'invitee'
    LIMIT 1
  `).bind(roomId, user.uid).first();

  if (!row) return json({ ok: false, error: "Invitation not found" }, 404, corsHeaders);
  if (row.status !== "invited") return json({ ok: true, status: row.status }, 200, corsHeaders);
  if (row.room_status !== "open" || Number(row.expires_at) <= Math.floor(Date.now() / 1000)) {
    await db.prepare(`
      UPDATE game_group_call_participants SET status='expired'
      WHERE room_id=? AND user_uid=? AND status='invited'
    `).bind(roomId, user.uid).run();
    return json({ ok: false, error: "Group call invitation expired" }, 410, corsHeaders);
  }
  if (await areFriendsBlocked(db, user.uid, row.host_uid) ||
      !await areMutualFriends(db, user.uid, row.host_uid)) {
    return json({ ok: false, error: "This group call is unavailable" }, 403, corsHeaders);
  }

  const next = body.accept ? "accepted" : "declined";
  try {
    const changed = await db.prepare(`
      UPDATE game_group_call_participants
      SET status=?, responded_at=unixepoch(),
          joined_at=CASE WHEN ?='accepted' THEN unixepoch() ELSE NULL END
      WHERE room_id=? AND user_uid=? AND status='invited'
        AND EXISTS (
          SELECT 1 FROM game_group_call_rooms
          WHERE room_id=? AND status='open' AND expires_at > unixepoch()
        )
    `).bind(next, next, roomId, user.uid, roomId).run();
    if (!changed.success || Number(changed.meta?.changes || 0) !== 1) {
      return json({ ok: false, error: "Invitation was already handled or room is full" }, 409, corsHeaders);
    }
  } catch {
    return json({ ok: false, error: "Group call room is full" }, 409, corsHeaders);
  }

  return json({ ok: true, roomId, status: next, mediaReady: false,
    cameraEnabled: false, microphoneEnabled: false }, 200, corsHeaders);
}

if (path === "/game/social/calls/group/leave" && request.method === "POST") {
  const body = await readJson(request);
  const roomId = cleanId(body.roomId);
  if (!roomId) return json({ ok: false, error: "Room ID is required" }, 400, corsHeaders);

  const room = await db.prepare(`
    SELECT host_uid FROM game_group_call_rooms
    WHERE room_id=? AND status IN ('open','active') LIMIT 1
  `).bind(roomId).first();

  const changed = await db.prepare(`
    UPDATE game_group_call_participants
    SET status='left', left_at=unixepoch()
    WHERE room_id=? AND user_uid=? AND status IN ('invited','accepted')
  `).bind(roomId, user.uid).run();

  if (!changed.success || Number(changed.meta?.changes || 0) !== 1) {
    return json({ ok: false, error: "Active room membership not found" }, 404, corsHeaders);
  }

  // Host departure ends the room; no silent host transfer.
  if (room && room.host_uid === user.uid) {
    await db.prepare(`
      UPDATE game_group_call_rooms SET status='ended', ended_at=unixepoch()
      WHERE room_id=? AND status IN ('open','active')
    `).bind(roomId).run();
    await db.prepare(`
      UPDATE game_group_call_participants
      SET status='left', left_at=COALESCE(left_at, unixepoch())
      WHERE room_id=? AND status IN ('invited','accepted')
    `).bind(roomId).run();
    return json({ ok: true, status: "room_ended" }, 200, corsHeaders);
  }

  const remaining = await db.prepare(`
    SELECT COUNT(*) AS total FROM game_group_call_participants
    WHERE room_id=? AND status='accepted'
  `).bind(roomId).first();

  if (Number(remaining?.total || 0) === 0) {
    await db.prepare(`
      UPDATE game_group_call_rooms SET status='ended', ended_at=unixepoch()
      WHERE room_id=? AND status IN ('open','active')
    `).bind(roomId).run();
  }

  return json({ ok: true, status: "left" }, 200, corsHeaders);
}

if (path === "/game/social/calls/group/status" && request.method === "GET") {
  const result = await db.prepare(`
    SELECT r.room_id, r.match_id, r.host_uid, r.status AS room_status,
           r.created_at, r.expires_at, p.role, p.status AS participant_status
    FROM game_group_call_participants p
    JOIN game_group_call_rooms r ON r.room_id=p.room_id
    WHERE p.user_uid=?
    ORDER BY r.created_at DESC LIMIT 20
  `).bind(user.uid).all();
  return json({ ok: true, rooms: result.results || [], mediaReady: false }, 200, corsHeaders);
}
```

## 3. Required integration checks

- Confirm the real Worker authenticates Firebase ID tokens before these handlers and derives `user.uid` only from the verified token.
- Add account eligibility, age-appropriate safety, per-user rate limits, notification delivery, and block checks for every participant (not just host).
- Ensure a host can invite at most three friends and every invitee explicitly accepts before receiving media authorisation.
- Add tests for duplicate IDs, self-invites, blocked/non-friends, expired rooms, simultaneous acceptance, full room, leave/rejoin, and host leaving.
- A host leaving should either end the room or transfer host ownership in a separately reviewed rule; this patch does not silently transfer ownership.
- Camera and microphone remain OFF until separate local user action and OS permission.
- These endpoints only manage room/invitation state. WebRTC, SFU/TURN, encrypted media transport, consent UI, and physical-device testing are still required.

## 4. Deployment status

Do not deploy this patch until it has been integrated with the actual Worker source and tested in staging. The D1 migration and this patch document do not make a live call feature available by themselves.
