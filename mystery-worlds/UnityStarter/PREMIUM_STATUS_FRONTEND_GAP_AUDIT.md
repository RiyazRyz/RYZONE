# RIYZONE — Premium status frontend integration gap audit

Status: repository static audit. No frontend, Worker, D1, Firebase, or production account was changed by this document.

## Files inspected

- `premium.html`
- `worker.js`
- `docs/WORKER-AUDIT.md`
- `docs/D1-SCHEMA-AUDIT.md`
- `mystery-worlds/UnityStarter/BACKEND_SOCIAL_CALL_GIFT_D1_MIGRATION.sql`
- `mystery-worlds/UnityStarter/WORKER_SOCIAL_CALL_GIFT_ROUTE_PATCH.md`
- `mystery-worlds/UnityStarter/PREMIUM_GIFT_ENTITLEMENT_INTEGRATION_CONTRACT.md`

## Observed frontend state

The current `premium.html`:
- Authenticates the Firebase user with `onAuthStateChanged`.
- Shows a static message: “Premium activation is not connected yet.”
- Does not call `GET /premium/status`.
- Does not call `GET /game/social/gifts`.
- Does not show an accepted gift, its source, or its server-provided expiry.
- Keeps payment and plan selection as previews; no payment is collected.

The Worker API base URL used by other RIYZONE pages is:
`https://ryzon-friends-api.riyazsahail.workers.dev`

The repository's `worker.js` is only a placeholder. The exact deployed Worker source and the exact JSON response currently returned by `GET /premium/status` have not been retrieved in this audit.

## Safe integration decision

Do not wire `premium.html` to an assumed JSON shape. First obtain and inspect the exact deployed Worker route and the existing app response contract. This prevents a UI change that incorrectly labels a free account as Premium, hides an existing paid plan, or displays a fabricated expiry.

## Required API contract before frontend implementation

The server should return a stable response based on server-side entitlement checks. Suggested additive contract (not yet confirmed as the live contract):

```json
{
  "ok": true,
  "hasPremium": true,
  "entitlements": [
    {
      "source": "gift",
      "planName": "membership_gift_6_months",
      "startsAt": 1790000000,
      "expiresAt": 1805552000,
      "status": "active",
      "autoRenew": false
    }
  ]
}
```

The actual response must retain compatibility with the existing app. The suggested JSON is a proposal only; it must not be treated as the deployed API response.

## Frontend behavior once the API contract is confirmed

1. Obtain a fresh Firebase ID token from the signed-in user.
2. Request `GET /premium/status` with `Authorization: Bearer <ID token>`.
3. Render Premium only when the server confirms an eligible active entitlement.
4. For gift access, display “Gift Membership”, the actual server expiry date, and “Auto-renew: Off”.
5. For paid access, preserve the existing paid plan name and expiry.
6. For no entitlement, show Free Plan.
7. On API failure, show “Could not verify membership” and do not assume Premium.
8. Never grant access based only on local storage, a client-side PIN, a selected plan, or a client-supplied expiry.

## Required backend and staging checks

- The gift D1 migration has been applied in staging.
- The gift route is integrated into the exact deployed Worker source, not the repository placeholder.
- `/premium/status` checks both verified paid entitlements and accepted, active, unexpired gift entitlements.
- A pending, declined, expired, cancelled, or revoked gift grants no Premium access.
- Paid + gift accounts preserve both entitlement records and follow an explicitly approved display precedence.
- API tests cover unauthenticated, expired-token, paid-only, gift-only, no-entitlement, and paid-plus-gift accounts.
- Frontend tests confirm API errors never display Premium as active.

## Blocking dependency

To complete the actual Worker route integration safely, the current deployed Worker source is required. The old pasted-source audit from 2026-11-17 is not proof of current deployment parity. Do not overwrite or deploy the repository's placeholder `worker.js`.

## Current completion state

- Static Premium page audit: complete.
- Frontend integration contract: documented.
- Frontend API wiring: pending exact Worker response contract.
- Gift migration in live D1: not confirmed.
- Gift routes deployed: not confirmed.
- Premium gift activation in production: not enabled or claimed.
