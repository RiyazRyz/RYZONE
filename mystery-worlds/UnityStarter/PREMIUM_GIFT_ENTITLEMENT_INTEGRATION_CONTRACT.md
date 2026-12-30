# RIYZONE — Premium and six-month gift entitlement integration contract

Status: integration contract only. It does not change the live Worker, D1 schema, or Premium UI.

## Confirmed schema boundary

The existing `premium_entitlements` table is the paid/verified Premium source in the supplied D1 schema audit. It restricts plan duration to 1–365 days and requires `verified_at` for active rows.

The proposed gift migration creates a separate `game_membership_entitlements` table with:
- `user_uid`
- `source_gift_id` (UNIQUE)
- `membership_sku`
- `starts_at`
- `expires_at`
- `status`

Do not insert a promotional gift into `premium_entitlements` by fabricating a payment verification timestamp. Gift entitlement must remain separately traceable to its source gift.

## Required Premium-status behavior

The server is the source of truth. A user has effective Premium access when at least one eligible entitlement is active at the current server time:

1. Existing paid entitlement: active, verified, and not expired.
2. Accepted gift entitlement: active, started, and not expired.

A declined, pending, expired, cancelled, or revoked gift must never grant Premium.

The response should preserve the current `/premium/status` JSON contract. Additive fields are preferred:
- `source`: `paid` or `gift`
- `planName`
- `startsAt`
- `expiresAt`
- `autoRenew`: false for gifts

If the existing app expects only one entitlement object, do not silently change its shape. First inspect the exact deployed Worker and frontend consumer, then map the effective entitlement to the existing response format while retaining source/expiry metadata where compatible.

## Precedence rule requiring product confirmation

If a user has both a verified paid entitlement and a gift entitlement, the backend must not accidentally hide paid-plan details or mislabel a gift as a purchase.

Recommended data model: return both eligible entitlements in an internal list, then calculate effective access independently. If the public response must return one plan, preserve the existing paid-plan display unless the product explicitly defines a different precedence. Never extend a paid entitlement by mutating its expiry when a gift is accepted unless that behavior is explicitly designed and tested.

## SQL review notes

The gift patch's example query uses `UNION ALL` and selects the row with the latest expiry. This is not automatically equivalent to the product's desired precedence. Treat it as a draft, not a production-ready replacement.

The gift table's `starts_at` column should be exposed as an alias (for example, `started_at`) only at the API mapping layer if the existing client expects that field name. Do not rename the database column casually.

The displayed duration value `183` is an estimate only. The actual six-calendar-month entitlement is defined by the server-computed `expires_at`; clients must display the actual expiry date rather than calculating six months locally.

## Required staging checks

- Paid-only account: existing response and access remain unchanged.
- Gift-only account: Premium access begins only after acceptance and is limited by server `starts_at` / `expires_at`.
- Pending/declined/expired gift: no Premium access.
- Paid + gift account: both sources remain auditable; response precedence follows the approved product rule.
- Expired gift: access ends without auto-renewal.
- Client clock changed: no effect on server authorization.
- Direct client request claiming Premium: rejected; client-side UI or PIN cannot grant access.
- Gift API replay: no duplicate entitlement.
- No coin debit or payment transaction occurs for the promotional gift.

## Deployment gates

1. Retrieve and preserve the exact deployed Worker source.
2. Inspect the existing `/premium/status` route and every frontend consumer before changing the response.
3. Apply the additive gift migration only in staging first.
4. Integrate the gift lookup without removing the paid entitlement path.
5. Run the test plan in `MEMBERSHIP_GIFT_ACCEPTANCE_TEST_PLAN.md`.
6. Deploy only after regression tests and explicit production approval.

The repository's `worker.js` placeholder must not be used as a replacement for the deployed Worker. This contract does not deploy anything or activate any memberships.
