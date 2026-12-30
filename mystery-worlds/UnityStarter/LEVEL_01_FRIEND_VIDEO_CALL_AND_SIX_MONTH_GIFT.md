# Level 1 — Friend Video Call and Six-Month Gift

Status: product specification only. This file does not implement video transport, billing, membership activation, or in-game UI.

## 1. In-level Friend Video Call

- Add a separate VIDEO CALL action to the in-level social panel.
- Only authenticated friends may be selected. Never expose the player's camera or microphone to random-match users.
- The caller sends an invitation; the call starts only after the invited friend explicitly accepts.
- Camera and microphone start OFF for both participants. Each participant must turn them on independently.
- Show clear camera/microphone status indicators and controls to mute, disable camera, and end the call.
- Keep the call in a movable/minimizable picture-in-picture panel so it does not cover mission objectives or movement controls.
- Either participant can leave immediately. Blocking or reporting must remain available.
- Ask for OS camera/microphone permission only after the player turns the relevant control on.
- If a virtual-coin fee is enabled, show the exact fee before confirmation. Deduct only after the friend accepts and the call is successfully established; never charge on decline, timeout, or connection failure. Prefer no fee for the first release.
- Apply age-appropriate privacy and safety controls. No recording by default; no hidden capture.

## 2. Gift a Friend — Six-Month Membership

- Add a separate GIFT FRIEND action to the in-level social panel.
- The sender chooses an authenticated friend and sees the exact membership benefits and duration before confirming.
- Gift status flow: Draft → Sent/Pending → Accepted/Active, or Declined/Expired/Cancelled.
- The receiver must explicitly accept the gift. The six-month membership starts at the receiver's acceptance/claim timestamp, not when the sender first opens the gift screen.
- Store startsAtUtc and expiresAtUtc on the trusted server. Expiry is exactly six calendar months after activation, using UTC and a documented calendar-month rule.
- Show the sender and receiver the gift status and the receiver's expiry date.
- No automatic renewal. A gift cannot silently change into a paid subscription.
- Prevent self-gifting, duplicate redemption, replay, account spoofing, and concurrent double-claim. The server must enforce one-time gift IDs and idempotent acceptance.
- The client must never grant membership by itself. It displays Active only after a trusted backend confirms the entitlement.
- If a real-money purchase is ever used to fund a gift, it requires a compliant store-billing flow and appropriate adult/guardian approval for minors. Do not build a bypass or direct-payment workaround. A future safe alternative is a non-purchasable promotional gift granted by the game operator.

## 3. UI placement

- Keep VIDEO CALL and GIFT FRIEND as two distinct buttons in the Level social panel.
- Neither action pauses or blocks the level. The player can close the panel and continue.
- Use clear confirmation screens; never send a call or gift from a single accidental tap.
- Provide accessible text labels and large touch targets on mobile.

## 4. Required trusted services

- Friend identity and block status validation.
- Call invitation, acceptance, session signalling, and secure real-time media transport (WebRTC with suitable relay/SFU infrastructure).
- Gift ledger, membership entitlement, UTC expiry, and one-time redemption.
- Rate limits, abuse reporting, audit events, and safe handling of disconnects.

## 5. Acceptance tests before release

1. A call never starts before the recipient accepts.
2. Camera and microphone remain off until each user enables them.
3. Declined, expired, or failed calls incur no coin charge.
4. Either participant can end the call; the game remains playable.
5. A gift remains Pending until the recipient accepts.
6. A gift can be claimed only once, and only the server can activate membership.
7. The receiver sees the correct six-month expiry date; no auto-renewal occurs.
8. Blocking a friend prevents new calls and gifts between those accounts.
9. No real-money payment path is exposed to a minor without the required guardian/store safeguards.

## Implementation boundary

This is a design specification. No video call service, gift backend, membership billing, entitlement database, or Unity UI has been connected or tested. The next implementation stage should add server-authoritative gift records and a secure call-service adapter before presenting either feature as live.
