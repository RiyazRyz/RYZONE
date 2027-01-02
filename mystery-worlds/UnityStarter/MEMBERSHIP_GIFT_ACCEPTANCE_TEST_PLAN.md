# RIYZONE — six-month membership gift acceptance test plan

Status: test specification only. No production database or Worker was changed by this document.

## Preconditions

1. Review and apply `BACKEND_SOCIAL_CALL_GIFT_D1_MIGRATION.sql` in a disposable/staging D1 database.
2. Integrate the gift routes into the actual Worker source; do not replace the repository's placeholder `worker.js`.
3. Keep `ENABLE_PROMOTIONAL_MEMBERSHIP_GIFTS` unset or false except in an approved, funded staging promotion.
4. Use test Firebase accounts A (sender), B (recipient), and C (unrelated user). A and B must be accepted mutual friends and not blocked for the positive cases.
5. Never run destructive or synthetic entitlement tests against production accounts.

## Acceptance test cases

| ID | Scenario | Expected result |
|---|---|---|
| GFT-01 | Create gift while promotion flag is disabled | HTTP 503; no gift row; no entitlement; no coin/payment activity |
| GFT-02 | A creates a gift to accepted friend B with a new request ID | HTTP 201; pending gift; seven-day response window; paymentRequired=false and coinCost=0 |
| GFT-03 | A retries the same clientRequestId | Same gift ID and current status returned; no second gift |
| GFT-04 | A attempts to gift self | HTTP 400; no row |
| GFT-05 | A gifts C, who is not an accepted mutual friend | HTTP 403; no row |
| GFT-06 | Block exists in either direction | HTTP 403; no row |
| GFT-07 | C attempts to accept B's gift | HTTP 404; no status change and no entitlement |
| GFT-08 | B declines a pending gift | Status becomes declined; no entitlement |
| GFT-09 | B accepts a valid pending gift | Status accepted; exactly one active entitlement for B; startsAt is acceptance time; expiresAt is six UTC calendar months later; autoRenew=false |
| GFT-10 | B repeats accept after successful acceptance | Returns existing accepted status; no second entitlement |
| GFT-11 | Two accept requests race | At most one entitlement for the gift; one request succeeds and the other safely reports already handled/conflict |
| GFT-12 | B responds after gift expiry | HTTP 410; gift expired; no entitlement |
| GFT-13 | Pending gift is listed after expiry | It is marked expired; no entitlement |
| GFT-14 | Gift is declined or expired, then accept is attempted | No entitlement is created |
| GFT-15 | Premium status for B after acceptance | Existing verified paid entitlement remains supported; accepted gift is also recognized while active |
| GFT-16 | Gift reaches its entitlement expiry | It no longer qualifies as active premium; no auto-renewal |
| GFT-17 | Sender or recipient has no profile display name | Gift listing still succeeds; sender_name may be null |
| GFT-18 | SQL batch fails during entitlement creation | Transaction rolls back; no half-accepted gift or orphan entitlement |

## UTC calendar-month boundary tests

Test the helper `addSixCalendarMonthsUtc` independently with a fixed clock. Expected values are UTC; preserve the time-of-day.

| Acceptance timestamp (UTC) | Expected expiry (UTC) |
|---|---|
| 2026-01-31 12:00:00 | 2026-07-31 12:00:00 |
| 2026-08-31 12:00:00 | 2027-02-28 12:00:00 |
| 2024-08-31 12:00:00 | 2025-02-28 12:00:00 |
| 2023-08-30 12:00:00 | 2024-02-29 12:00:00 |
| 2026-12-31 23:59:59 | 2027-06-30 23:59:59 |

## Read-only staging verification SQL

Run only after the test cases. Replace the sample IDs with staging IDs.

```sql
-- A gift must map to no more than one entitlement (schema also enforces UNIQUE).
SELECT source_gift_id, COUNT(*) AS entitlement_count
FROM game_membership_entitlements
GROUP BY source_gift_id
HAVING COUNT(*) > 1;

-- Inspect the gift and its linked entitlement.
SELECT
  g.gift_id, g.sender_uid, g.recipient_uid, g.status,
  g.entitlement_id,
  e.user_uid, e.starts_at, e.expires_at, e.status AS entitlement_status
FROM game_friend_gifts AS g
LEFT JOIN game_membership_entitlements AS e
  ON e.source_gift_id = g.gift_id
WHERE g.gift_id = 'STAGING_GIFT_ID';

-- Accepted gifts should have exactly one linked entitlement.
SELECT g.gift_id, g.status, COUNT(e.entitlement_id) AS entitlement_count
FROM game_friend_gifts AS g
LEFT JOIN game_membership_entitlements AS e
  ON e.source_gift_id = g.gift_id
WHERE g.status = 'accepted'
GROUP BY g.gift_id
HAVING COUNT(e.entitlement_id) <> 1;

-- No declined/expired/cancelled gift should have an entitlement.
SELECT g.gift_id, g.status, e.entitlement_id
FROM game_friend_gifts AS g
JOIN game_membership_entitlements AS e
  ON e.source_gift_id = g.gift_id
WHERE g.status IN ('declined', 'expired', 'cancelled');

-- Check currently active gift entitlements for one staging user.
SELECT entitlement_id, user_uid, starts_at, expires_at, status
FROM game_membership_entitlements
WHERE user_uid = 'STAGING_RECIPIENT_UID'
  AND status = 'active'
  AND starts_at <= unixepoch()
  AND expires_at > unixepoch();
```

## Release blockers to verify

- Confirm the actual Worker uses the same table/column names and the existing `/premium/status` response contract before merging the query.
- Confirm D1 `batch()` rollback behavior in staging and verify all three statements succeed atomically.
- Verify that the app's Premium screen displays gift membership expiry and source clearly, and does not show it as a paid purchase.
- Add server-side rate limits and age/safety policy checks before public release.
- The earlier draft Premium-status `UNION ALL` query has been removed from the route patch because selecting the latest expiry is not an approved precedence rule. Preserve existing paid-plan display semantics unless an explicit product decision approves a change.
- Do not enable the promotion flag without a funded/approved promotion and abuse controls.

## Not implemented by this test plan

This document does not run migrations, deploy Worker routes, issue real memberships, charge coins, or activate premium access. It is a staging test checklist only.

## Premium UI contract tests (additional staging gate)

The current `premium.html` must not be treated as gift-entitlement integration: its current account callback displays a static “Premium activation is not connected yet” message and does not call `/premium/status`. It also has no gift inbox/acceptance UI. Keep the following tests blocked until the actual Worker route and UI integration are implemented.

| ID | Scenario | Expected result |
|---|---|---|
| GFT-19 | Signed-in user opens the current Premium page before integration | Page must not claim that a gift was activated or imply that paid Premium is active; current static “activation is not connected” state is acceptable until integration ships |
| GFT-20 | Premium UI is integrated and API returns an active gift entitlement | Show Premium access, source as promotional gift, and the server-provided start/expiry dates; do not label it as a paid purchase |
| GFT-21 | Premium UI receives a paid entitlement only | Preserve the existing paid-plan display and response behavior |
| GFT-22 | Account has both verified paid Premium and an active gift | Keep paid-plan display precedence; retain gift source/expiry as separately auditable information where the UI contract supports it |
| GFT-23 | API returns pending, declined, expired, cancelled, or revoked gift | Do not display active Premium access from that gift |
| GFT-24 | API request fails, returns malformed data, or user is signed out | Fail closed: do not infer Premium access from local UI state; show a safe unavailable/sign-in state |
| GFT-25 | Client device clock differs from server time | Display the server-provided expiry and never calculate or extend gift validity using the client clock |

### Current repository UI inspection

- `premium.html` authenticates the Firebase user, then sets `membershipStatus` to the static text “Membership: Premium activation is not connected yet.”
- No `/premium/status` request is present in the page's current module script.
- No incoming six-month gift list or accept/decline controls are present.
- Therefore GFT-20 through GFT-25 are future integration tests, not tests that can currently pass. Do not claim gift activation is complete based on the existing test specification.

