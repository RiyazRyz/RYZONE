# RIYZONE — Premium and six-month gift entitlement integration contract

Status: integration contract only. It does not change the live Worker, D1 schema, or Premium UI.

## Confirmed schema boundary

The existing `premium_entitlements` table is the paid/verified Premium source in the supplied D1 schema audit. It restricts plan duration to 1–365 days and requires `verified_at` for active rows.

The proposed gift migration creates two separate tables:

- `game_friend_gifts`: `gift_id`, `sender_uid`, `recipient_uid`, `gift_sku`, `gift_source`, `status`, `created_at`, `expires_at`, `responded_at`, `entitlement_id`, `client_request_id`.
- `game_membership_entitlements`: `entitlement_id`, `user_uid`, `source_gift_id`, `membership_sku`, `starts_at`, `expires_at`, `status`, `created_at`.

Exact migration constraints:

- `gift_sku` and `membership_sku` are both fixed to `membership_6_months`.
- `gift_source` is fixed to `approved_promo`.
- Gift status is one of `pending`, `accepted`, `declined`, `expired`, or `cancelled`.
- Gift entitlement status is one of `active`, `expired`, or `revoked`.
- `game_friend_gifts.entitlement_id` is UNIQUE.
- `game_membership_entitlements.source_gift_id` is UNIQUE and references `game_friend_gifts(gift_id)`.
- The database timestamp column is `starts_at`, not `started_at`. The API may alias it to `started_at` only if the existing client contract requires that field.

Do not insert a promotional gift into `premium_entitlements` by fabricating a payment verification timestamp. Gift entitlement must remain separately traceable to its source gift.

## Required Premium-status behavior

The server is the source of truth. A user has effective Premium access when at least one eligible entitlement is active at the current server time:

1. Existing paid entitlement: active, verified, and not expired.
2. Accepted gift entitlement: active, started, and not expired (`starts_at <= unixepoch()` and `expires_at > unixepoch()`).

A declined, pending, expired, cancelled, or revoked gift must never grant Premium.

The response must preserve the current `/premium/status` JSON contract. Additive fields are preferred:

- `source`: `paid` or `gift`
- `planName`
- `startsAt`
- `expiresAt`
- `autoRenew`: false for gifts

If the existing app expects only one entitlement object, do not silently change its shape. First inspect the exact deployed Worker and every frontend consumer, then map the effective entitlement to the existing response format while retaining source/expiry metadata where compatible.

## Precedence rule

If a user has both a verified paid entitlement and a gift entitlement, preserve the existing paid-plan display unless the product explicitly approves another precedence rule. Both sources must remain auditable. Do not select the row with the latest expiry as an implicit precedence rule, and never mislabel a gift as a paid purchase.

Recommended data model: retrieve both eligible entitlement sources, calculate effective access independently, and apply the approved display precedence in the API mapping layer. Never extend a paid entitlement by mutating its expiry when a gift is accepted unless that behavior is explicitly designed and tested.

## SQL and route-patch review notes

The current route patch contains a draft `UNION ALL ... ORDER BY expires_at DESC LIMIT 1` query. That query is **not approved for production** because it can select a gift over a paid entitlement solely because the gift expires later. It must not replace the existing `/premium/status` query until the deployed response contract and precedence are confirmed.

The route patch's gift listing and entitlement insertion use the migration's actual `gift_sku`, `membership_sku`, and `starts_at` column names. Keep those names aligned; do not substitute `plan_name`, `membership_sku` on the gift table, or `started_at` in SQL.

The displayed duration value `183` is an estimate only. The actual six-calendar-month entitlement is defined by the server-computed `expires_at`; clients must display the actual expiry date rather than calculating six months locally.

## Required staging checks

- Paid-only account: existing response and access remain unchanged.
- Gift-only account: Premium access begins only after acceptance and when server `starts_at` is reached; it ends at server `expires_at`.
- Pending/declined/expired/cancelled gift: no Premium access.
- Revoked or expired entitlement: no Premium access.
- Paid + gift account: both sources remain auditable; paid display precedence remains unchanged unless explicitly approved.
- Expired gift: access ends without auto-renewal.
- Client clock changed: no effect on server authorization.
- Direct client request claiming Premium: rejected; client-side UI or PIN cannot grant access.
- Gift API replay and concurrent acceptance: at most one entitlement per source gift.
- No coin debit or payment transaction occurs for the promotional gift.

## Deployment gates

1. Retrieve and preserve the exact deployed Worker source.
2. Inspect the existing `/premium/status` route and every frontend consumer before changing the response.
3. Apply the additive gift migration only in staging first.
4. Integrate the gift lookup without removing the paid entitlement path or changing its established display precedence.
5. Run the test plan in `MEMBERSHIP_GIFT_ACCEPTANCE_TEST_PLAN.md`.
6. Deploy only after regression tests and explicit production approval.

The repository's `worker.js` placeholder must not be used as a replacement for the deployed Worker. This contract does not deploy anything or activate any memberships.
