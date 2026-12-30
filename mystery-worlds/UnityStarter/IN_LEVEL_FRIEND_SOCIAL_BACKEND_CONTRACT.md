# In-Level Friend Social Backend Contract

Status: API and database contract for implementation. The matching additive D1 migration is stored beside this document; it has not been run on the live database and no Worker routes are deployed.

## Security boundary

The game client is untrusted. The server must derive the sender/recipient identity from a verified Firebase ID token. Never accept a client-supplied sender UID as authority. Every route must validate account status, friend relationship, block status in both directions, age/safety eligibility, rate limits, and request ownership.

## Friend video-call invitation

### POST /game/social/calls/invite
Request fields: `friendUid`, `matchId` (optional), `clientRequestId`.

Server checks:
- Firebase token is valid and account is eligible.
- Friend relationship is accepted and neither side blocks the other.
- Recipient is eligible to receive calls and has not disabled them.
- Caller has no conflicting active/pending call; room capacity is below four.
- Create a short-lived pending invitation with an opaque call ID and expiry.

Response: `callId`, `status: pending`, `expiresAtUtc`.

### POST /game/social/calls/respond
Request fields: `callId`, `accept`.

Only the intended recipient can respond. Acceptance atomically changes pending to accepted and creates/authorises a secure room. Decline or expiry closes the invitation. A caller may join only after server state is accepted. A repeated response must be idempotent.

### POST /game/social/calls/end
Request fields: `callId`.

Only a room participant can end/leave. Revoke that participant's media authorisation and close the room when no participants remain. Do not store call recordings.

### GET /game/social/calls/status
Returns only invitations and call-room state visible to the authenticated user. Do not expose another user's private presence or device state.

## Six-month friend gift

### POST /game/social/gifts/create
Request fields: `friendUid`, `giftSku`, `clientRequestId`.

Server validates friendship, blocks, eligibility, duplicate active gifts, SKU availability, and an approved promotional funding source. For this feature, gifts are promotional only: no coin deduction, user payment, or client-supplied payment proof. The client cannot set membership duration, start time, expiry, or entitlement tier. Return a gift ID and pending status.

### POST /game/social/gifts/respond
Request fields: `giftId`, `accept`.

Only the intended recipient can respond. Use a database transaction/conditional update so the gift can be claimed once. On acceptance, create the entitlement in the same transaction with server-generated UTC activation and expiry values. Duration is six calendar months; define month-end handling consistently (if the target month lacks the original day, use that month's final day). No auto-renewal.

### GET /game/social/gifts
Return gifts visible to the signed-in user, with sender display identity, status, activation time, and expiry time where applicable. Never return another account's full profile data.

## Suggested D1 schema

### game_friend_gifts
- `gift_id TEXT PRIMARY KEY`
- `sender_uid TEXT NOT NULL`
- `recipient_uid TEXT NOT NULL`
- `gift_sku TEXT NOT NULL` (fixed to `membership_6_months` for this flow)
- `gift_source TEXT NOT NULL` (fixed to `approved_promo`)
- `status TEXT NOT NULL CHECK(status IN ('pending','accepted','declined','expired','cancelled'))`
- `created_at INTEGER NOT NULL`
- `expires_at INTEGER NOT NULL`
- `responded_at INTEGER`
- `entitlement_id TEXT UNIQUE`
- `client_request_id TEXT NOT NULL`
- unique `(sender_uid, client_request_id)`
- indexes on `(recipient_uid, status, expires_at)` and `(sender_uid, created_at)`

### game_membership_entitlements
- `entitlement_id TEXT PRIMARY KEY`
- `user_uid TEXT NOT NULL`
- `source_gift_id TEXT UNIQUE`
- `membership_sku TEXT NOT NULL` (fixed to `membership_6_months`)
- `starts_at INTEGER NOT NULL`
- `expires_at INTEGER NOT NULL`
- `status TEXT NOT NULL CHECK(status IN ('active','expired','revoked'))`
- `created_at INTEGER NOT NULL`
- index on `(user_uid, status, expires_at)`

### game_call_invites
- `call_id TEXT PRIMARY KEY`
- `room_id TEXT NOT NULL UNIQUE`
- `caller_uid TEXT NOT NULL`
- `recipient_uid TEXT NOT NULL`
- `match_id TEXT`
- `status TEXT NOT NULL CHECK(status IN ('pending','accepted','declined','expired','ended'))`
- `created_at INTEGER NOT NULL`
- `expires_at INTEGER NOT NULL`
- `responded_at INTEGER`
- `client_request_id TEXT NOT NULL`
- unique `(caller_uid, client_request_id)`
- indexes on `(recipient_uid, status, expires_at)` and `(caller_uid, status)`

## Atomicity and abuse controls

- Use conditional updates such as `UPDATE ... WHERE status='pending' AND expires_at > now`; check affected row count.
- Gift acceptance and entitlement creation must be one transaction. Enforce `source_gift_id` uniqueness.
- Call acceptance and room allocation must be atomic with a four-participant maximum.
- Add per-user invitation rate limits, expiry cleanup, duplicate request idempotency, and audit logs that do not contain media content.
- Never deduct coins for declined, expired, or failed calls. If a call fee is introduced later, use a server-side reservation and refund on setup failure; do not trust client wallet values.
- Do not store video/audio content. Device permissions and camera/microphone opt-in remain local and explicit.
- This implementation is promotional only. Do not add user-paid gifting, coin-funded gifting, or direct-payment proof to this flow.

## Implementation order

1. Add D1 tables and indexes through a reviewed migration.
2. Add authenticated gift routes with transaction tests and expiry tests.
3. Add call invitation/status routes and room-capacity tests.
4. Connect Unity adapters to these routes.
5. Add a reviewed WebRTC service for media only after privacy and safety review.
6. Run migration, API, Unity compile, and Android device tests before marking features live.

## Release acceptance

- A non-friend cannot invite or gift another user.
- Either-direction block prevents both actions.
- Only the recipient can accept/decline.
- Gift cannot be redeemed twice, and client cannot invent expiry or membership status.
- Membership is active only after server transaction succeeds and lasts six calendar months without auto-renewal.
- Calls cannot start before recipient acceptance; camera and microphone remain off until separately enabled.
- Declined/expired/failed calls do not charge coins.
- Four-person room cap is enforced by the server, not the client.
