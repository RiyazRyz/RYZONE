# RIYZONE Worker: friend call and six-month gift route patch

Status: prepared for integration; NOT deployed. Apply only after the D1 migration has been reviewed and run. The repository's `worker.js` is currently a placeholder, so this patch is intentionally separate and does not replace it.

## 1. Insert these routes before the existing UNKNOWN ENDPOINT block

These handlers use helpers already present in the supplied Worker: `readJson`, `cleanId`, `areMutualFriends`, `areFriendsBlocked`, `createFriendNotification`, and `json`.

```js
// =====================================
// RIYZONE - IN-LEVEL FRIEND CALLS
// Signalling only; this does not carry audio/video.
// =====================================
if (path === "/game/social/calls/invite" && request.method === "POST") {
  const body = await readJson(request);
  const friendUid = cleanId(body.friendUid);
  const clientRequestId = cleanId(body.clientRequestId);
  const matchId = body.matchId == null ? null : cleanId(body.matchId);

  if (!friendUid || friendUid === user.uid || !clientRequestId ||
      (body.matchId != null && !matchId)) {
    return json({ ok: false, error: "Invalid friend or request ID" }, 400, corsHeaders);
  }
  if (await areFriendsBlocked(db, user.uid, friendUid) ||
      !await areMutualFriends(db, user.uid, friendUid)) {
    return json({ ok: false, error: "Calls are available to accepted, unblocked friends only" }, 403, corsHeaders);
  }

  const existing = await db.prepare(`
    SELECT call_id, status, expires_at
    FROM game_call_invites
    WHERE caller_uid = ? AND client_request_id = ?
    LIMIT 1
  `).bind(user.uid, clientRequestId).first();
  if (existing) {
    return json({ ok: true, callId: existing.call_id, status: existing.status,
      expiresAt: existing.expires_at }, 200, corsHeaders);
  }

  await db.prepare(`
    UPDATE game_call_invites
    SET status = 'expired'
    WHERE status = 'pending' AND expires_at <= unixepoch()
      AND (caller_uid = ? OR recipient_uid = ?)
  `).bind(user.uid, user.uid).run();

  const pending = await db.prepare(`
    SELECT call_id FROM game_call_invites
    WHERE (caller_uid = ? OR recipient_uid = ?)
      AND (
        (status = 'pending' AND expires_at > unixepoch())
        OR (status = 'accepted' AND lease_expires_at > unixepoch())
      )
    LIMIT 1
  `).bind(user.uid, user.uid).first();
  if (pending) {
    return json({ ok: false, error: "You already have a pending or active call" }, 409, corsHeaders);
  }

  const callId = crypto.randomUUID();
  const roomId = crypto.randomUUID();
  const inserted = await db.prepare(`
    INSERT INTO game_call_invites
      (call_id, room_id, caller_uid, recipient_uid, match_id, status,
       created_at, expires_at, client_request_id)
    VALUES (?, ?, ?, ?, ?, 'pending', unixepoch(), unixepoch() + 60, ?)
  `).bind(callId, roomId, user.uid, friendUid, matchId, clientRequestId).run();

  if (!inserted.success || Number(inserted.meta?.changes || 0) !== 1) {
    return json({ ok: false, error: "Call invitation could not be created" }, 409, corsHeaders);
  }
  await createFriendNotification(db, friendUid, user.uid, "game_call_invite",
    "Friend video-call invitation", "Your friend invited you to a call in MYSTERY WORLDS.",
    { callId, matchId });
  return json({ ok: true, callId, status: "pending", expiresInSeconds: 60,
    mediaReady: false }, 201, corsHeaders);
}

if (path === "/game/social/calls/respond" && request.method === "POST") {
  const body = await readJson(request);
  const callId = cleanId(body.callId);
  if (!callId || typeof body.accept !== "boolean") {
    return json({ ok: false, error: "Invalid call response" }, 400, corsHeaders);
  }
  const invite = await db.prepare(`
    SELECT call_id, caller_uid, recipient_uid, status, expires_at
    FROM game_call_invites
    WHERE call_id = ? AND recipient_uid = ?
    LIMIT 1
  `).bind(callId, user.uid).first();
  if (!invite) return json({ ok: false, error: "Call invitation not found" }, 404, corsHeaders);
  if (invite.status !== "pending") {
    return json({ ok: true, status: invite.status }, 200, corsHeaders);
  }
  if (Number(invite.expires_at) <= Math.floor(Date.now() / 1000)) {
    await db.prepare(`UPDATE game_call_invites SET status='expired'
      WHERE call_id=? AND recipient_uid=? AND status='pending'`).bind(callId, user.uid).run();
    return json({ ok: false, error: "Call invitation expired" }, 410, corsHeaders);
  }
  if (await areFriendsBlocked(db, user.uid, invite.caller_uid) ||
      !await areMutualFriends(db, user.uid, invite.caller_uid)) {
    return json({ ok: false, error: "This call is unavailable" }, 403, corsHeaders);
  }
  const status = body.accept ? "accepted" : "declined";
  const changed = await db.prepare(`
    UPDATE game_call_invites
    SET status = ?, responded_at = unixepoch()
    WHERE call_id = ? AND recipient_uid = ? AND status = 'pending'
      AND expires_at > unixepoch()
  `).bind(status, callId, user.uid).run();
  if (!changed.success || Number(changed.meta?.changes || 0) !== 1) {
    return json({ ok: false, error: "Call invitation was already handled" }, 409, corsHeaders);
  }
  await createFriendNotification(db, invite.caller_uid, user.uid,
    body.accept ? "game_call_accepted" : "game_call_declined",
    body.accept ? "Call accepted" : "Call declined",
    body.accept ? "Your friend accepted the call invitation." : "Your friend declined the call invitation.",
    { callId });
  return json({ ok: true, callId, status, mediaReady: false,
    cameraEnabled: false, microphoneEnabled: false }, 200, corsHeaders);
}

if (path === "/game/social/calls/end" && request.method === "POST") {
  const body = await readJson(request);
  const callId = cleanId(body.callId);
  if (!callId) return json({ ok: false, error: "Call ID is required" }, 400, corsHeaders);
  const ended = await db.prepare(`
    UPDATE game_call_invites
    SET status = 'ended', ended_at = unixepoch()
    WHERE call_id = ? AND status = 'accepted'
      AND (caller_uid = ? OR recipient_uid = ?)
  `).bind(callId, user.uid, user.uid).run();
  if (!ended.success || Number(ended.meta?.changes || 0) !== 1) {
    return json({ ok: false, error: "Active call not found" }, 404, corsHeaders);
  }
  return json({ ok: true, status: "ended" }, 200, corsHeaders);
}

if (path === "/game/social/calls/status" && request.method === "GET") {
  await db.prepare(`
    UPDATE game_call_invites SET status = 'expired'
    WHERE status = 'pending' AND expires_at <= unixepoch()
      AND (caller_uid = ? OR recipient_uid = ?)
  `).bind(user.uid, user.uid).run();
  const result = await db.prepare(`
    SELECT call_id, caller_uid, recipient_uid, match_id, status,
           created_at, expires_at, responded_at
    FROM game_call_invites
    WHERE caller_uid = ? OR recipient_uid = ?
    ORDER BY created_at DESC LIMIT 20
  `).bind(user.uid, user.uid).all();
  return json({ ok: true, calls: result.results || [], mediaReady: false }, 200, corsHeaders);
}

// =====================================
// RIYZONE - PROMOTIONAL SIX-MONTH GIFTS
// No user payment and no coin debit.
// =====================================
function addSixCalendarMonthsUtc(unixSeconds) {
  const d = new Date(unixSeconds * 1000);
  const day = d.getUTCDate();
  const targetMonth = d.getUTCMonth() + 6;
  const first = new Date(Date.UTC(d.getUTCFullYear(), targetMonth, 1,
    d.getUTCHours(), d.getUTCMinutes(), d.getUTCSeconds()));
  const lastDay = new Date(Date.UTC(first.getUTCFullYear(), first.getUTCMonth() + 1, 0)).getUTCDate();
  first.setUTCDate(Math.min(day, lastDay));
  return Math.floor(first.getTime() / 1000);
}

if (path === "/game/social/gifts/create" && request.method === "POST") {
  // Enable only after the operator has approved and funded a promotion.
  if (env.ENABLE_PROMOTIONAL_MEMBERSHIP_GIFTS !== "true") {
    return json({ ok: false, error: "Promotional gifts are not currently enabled" }, 503, corsHeaders);
  }
  const body = await readJson(request);
  const friendUid = cleanId(body.friendUid);
  const clientRequestId = cleanId(body.clientRequestId);
  if (!friendUid || friendUid === user.uid || !clientRequestId) {
    return json({ ok: false, error: "Invalid friend or request ID" }, 400, corsHeaders);
  }
  if (await areFriendsBlocked(db, user.uid, friendUid) ||
      !await areMutualFriends(db, user.uid, friendUid)) {
    return json({ ok: false, error: "Gifts are available to accepted, unblocked friends only" }, 403, corsHeaders);
  }
  const duplicate = await db.prepare(`
    SELECT gift_id, status, expires_at FROM game_friend_gifts
    WHERE sender_uid = ? AND client_request_id = ? LIMIT 1
  `).bind(user.uid, clientRequestId).first();
  if (duplicate) return json({ ok: true, giftId: duplicate.gift_id,
    status: duplicate.status, expiresAt: duplicate.expires_at }, 200, corsHeaders);

  const giftId = crypto.randomUUID();
  const inserted = await db.prepare(`
    INSERT INTO game_friend_gifts
      (gift_id, sender_uid, recipient_uid, gift_sku, gift_source, status,
       created_at, expires_at, client_request_id)
    VALUES (?, ?, ?, 'membership_6_months', 'approved_promo', 'pending',
       unixepoch(), unixepoch() + 604800, ?)
  `).bind(giftId, user.uid, friendUid, clientRequestId).run();
  if (!inserted.success || Number(inserted.meta?.changes || 0) !== 1) {
    return json({ ok: false, error: "Gift could not be created" }, 409, corsHeaders);
  }
  await createFriendNotification(db, friendUid, user.uid, "membership_gift",
    "Six-month membership gift", "Your friend sent you a promotional membership gift. Accept it to activate.",
    { giftId });
  return json({ ok: true, giftId, status: "pending", expiresInSeconds: 604800,
    paymentRequired: false, coinCost: 0 }, 201, corsHeaders);
}

if (path === "/game/social/gifts/respond" && request.method === "POST") {
  const body = await readJson(request);
  const giftId = cleanId(body.giftId);
  if (!giftId || typeof body.accept !== "boolean") {
    return json({ ok: false, error: "Invalid gift response" }, 400, corsHeaders);
  }
  const gift = await db.prepare(`
    SELECT gift_id, sender_uid, status, expires_at
    FROM game_friend_gifts
    WHERE gift_id = ? AND recipient_uid = ? LIMIT 1
  `).bind(giftId, user.uid).first();
  if (!gift) return json({ ok: false, error: "Gift not found" }, 404, corsHeaders);
  if (gift.status !== "pending") return json({ ok: true, status: gift.status }, 200, corsHeaders);
  if (Number(gift.expires_at) <= Math.floor(Date.now() / 1000)) {
    await db.prepare(`UPDATE game_friend_gifts SET status='expired', responded_at=unixepoch()
      WHERE gift_id=? AND recipient_uid=? AND status='pending'`).bind(giftId, user.uid).run();
    return json({ ok: false, error: "Gift has expired" }, 410, corsHeaders);
  }
  if (await areFriendsBlocked(db, user.uid, gift.sender_uid) ||
      !await areMutualFriends(db, user.uid, gift.sender_uid)) {
    return json({ ok: false, error: "This gift is unavailable" }, 403, corsHeaders);
  }
  if (!body.accept) {
    const declined = await db.prepare(`
      UPDATE game_friend_gifts SET status='declined', responded_at=unixepoch()
      WHERE gift_id=? AND recipient_uid=? AND status='pending' AND expires_at > unixepoch()
    `).bind(giftId, user.uid).run();
    if (!declined.success || Number(declined.meta?.changes || 0) !== 1) {
      return json({ ok: false, error: "Gift was already handled" }, 409, corsHeaders);
    }
    return json({ ok: true, status: "declined" }, 200, corsHeaders);
  }

  const entitlementId = crypto.randomUUID();
  const now = Math.floor(Date.now() / 1000);
  const expiry = addSixCalendarMonthsUtc(now);
  const results = await db.batch([
    db.prepare(`
      UPDATE game_friend_gifts
      SET status='accepted', responded_at=?
      WHERE gift_id=? AND recipient_uid=? AND status='pending' AND expires_at > unixepoch()
    `).bind(now, giftId, user.uid),
    db.prepare(`
      INSERT INTO game_membership_entitlements
        (entitlement_id, user_uid, source_gift_id, membership_sku,
         starts_at, expires_at, status, created_at)
      SELECT ?, ?, gift_id, 'membership_6_months', ?, ?, 'active', ?
      FROM game_friend_gifts
      WHERE gift_id=? AND recipient_uid=? AND status='accepted'
        AND responded_at=?
    `).bind(entitlementId, user.uid, now, expiry, now, giftId, user.uid, now),
    db.prepare(`
      UPDATE game_friend_gifts SET entitlement_id=?
      WHERE gift_id=? AND status='accepted' AND responded_at=?
    `).bind(entitlementId, giftId, now)
  ]);
  if (!results || results.length !== 3 || results.some(r => !r || !r.success) ||
      Number(results[0].meta?.changes || 0) !== 1 ||
      Number(results[1].meta?.changes || 0) !== 1 ||
      Number(results[2].meta?.changes || 0) !== 1) {
    return json({ ok: false, error: "Gift could not be activated; please retry or contact support" }, 409, corsHeaders);
  }
  await createFriendNotification(db, gift.sender_uid, user.uid, "membership_gift_accepted",
    "Membership gift accepted", "Your friend accepted the six-month membership gift.", { giftId });
  return json({ ok: true, status: "accepted", entitlementId,
    startsAt: now, expiresAt: expiry, autoRenew: false }, 200, corsHeaders);
}

if (path === "/game/social/gifts" && request.method === "GET") {
  await db.prepare(`
    UPDATE game_friend_gifts SET status='expired', responded_at=unixepoch()
    WHERE recipient_uid=? AND status='pending' AND expires_at <= unixepoch()
  `).bind(user.uid).run();
  const result = await db.prepare(`
    SELECT g.gift_id, g.sender_uid, g.recipient_uid, g.gift_sku,
           g.status, g.created_at, g.expires_at, g.responded_at,
           g.entitlement_id, p.display_name AS sender_name,
           e.starts_at, e.expires_at AS membership_expires_at
    FROM game_friend_gifts g
    LEFT JOIN public_profiles p ON p.user_uid = g.sender_uid
    LEFT JOIN game_membership_entitlements e ON e.source_gift_id = g.gift_id
    WHERE g.sender_uid = ? OR g.recipient_uid = ?
    ORDER BY g.created_at DESC LIMIT 50
  `).bind(user.uid, user.uid).all();
  return json({ ok: true, gifts: result.results || [] }, 200, corsHeaders);
}
```

## 2. Premium-status integration is intentionally blocked pending contract verification

The earlier draft query in this patch selected whichever paid or gift entitlement had the latest expiry. That is not a safe precedence rule: a gift could displace the user's existing paid-plan display. Do **not** paste that draft query into the deployed Worker.

Before changing `/premium/status`:

1. Inspect the exact deployed Worker query and response JSON.
2. Inspect all frontend consumers, including `premium.html`.
3. Preserve the current paid entitlement path and response shape.
4. Add gift eligibility only when `status = 'active'`, `starts_at <= unixepoch()`, and `expires_at > unixepoch()`.
5. Preserve paid-plan display precedence unless a product decision explicitly approves a different rule. Keep paid and gift sources separately identifiable.
6. Add regression tests for paid-only, gift-only, and paid-plus-gift accounts.

Use `PREMIUM_GIFT_ENTITLEMENT_INTEGRATION_CONTRACT.md` as the schema and behavior reference. The current repository placeholder does not contain the deployed route, so a production-safe query cannot be supplied from repository evidence alone.

## 3. Deployment gates and known limits

- Run the reviewed SQL migration before deploying these routes. Until then, queries to the new tables will fail.
- Set `ENABLE_PROMOTIONAL_MEMBERSHIP_GIFTS=true` only when an actual approved promotional funding source is in place. The default is disabled.
- Call routes are invitation/signalling records only. They do not implement WebRTC, media transport, four-person rooms, camera/microphone permissions, or a call UI. Camera/microphone must remain off in the client until a separate, reviewed media implementation is connected.
- The current table supports one caller and one recipient per call invitation. This patch therefore implements one-to-one invitation signalling only.
- Add rate limits, account/age-safety policy checks, abuse monitoring, and integration tests before public release.
- Do not deploy this patch by replacing the placeholder repository `worker.js`; merge the route blocks into the actual deployed Worker source and test in staging first.
