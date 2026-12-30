# RIYZONE — Social call and gift route regression/security review

Status: static review of repository patch documents and D1 schema only. No deployed Worker source or staging D1 was available. This report is not runtime test evidence and does not authorize deployment.

## Scope reviewed

- `WORKER_SOCIAL_CALL_GIFT_ROUTE_PATCH.md`
- `WORKER_SOCIAL_CALL_RACE_LEASE_PATCH.md`
- `BACKEND_SOCIAL_CALL_GIFT_D1_MIGRATION.sql`
- `BACKEND_SOCIAL_CALL_RACE_LEASE_MIGRATION.sql`
- `SOCIAL_CALL_RACE_LEASE_STAGING_TEST_RUNBOOK.md`

## Findings

### 1. Call participant access boundaries — static pass, runtime pending

- Invite creation requires mutual friendship and checks blocks.
- Respond is scoped to the recipient UID.
- End and heartbeat are scoped to either participant UID.
- Status listing is scoped to the authenticated UID as caller or recipient.
- The database trigger checks both caller/recipient positions, including role crossover.

Required staging tests: attempt invite/respond/end/heartbeat/status using unrelated accounts and confirm no other participant's records or call state can be accessed.

### 2. Call state and expiry — static pass with staging dependency

- Pending invitations are considered active only while `expires_at > unixepoch()`.
- Accepted calls are considered active only while their lease is non-NULL and in the future.
- Expired and NULL-lease accepted rows are finalized by the updated Worker cleanup snippets.
- Heartbeat requires an accepted, unexpired lease and an authenticated participant; it cannot revive a lease after expiry.
- Trigger guard is the final database-level check for overlapping calls.

Required staging tests: S1–S12 in the staging runbook, including role crossover and legacy NULL-lease rows. Sequential requests are not sufficient for concurrency proof.

### 3. Notification delivery is not transactionally coupled to call/gift state — integration risk

The route patches mutate the D1 row and then call `createFriendNotification`. If notification creation fails after the state change, the HTTP request may fail even though the invite/gift exists. A retry with the same client request ID can return the existing record without necessarily retrying notification creation.

Before release, inspect the actual `createFriendNotification` implementation and decide on a durable retry/outbox strategy or an explicit best-effort notification contract. Do not silently swallow notification errors.

### 4. Gift acceptance — schema supports one entitlement per gift; concurrency proof pending

- `game_membership_entitlements.source_gift_id` is UNIQUE.
- `game_friend_gifts.entitlement_id` is UNIQUE.
- The proposed acceptance uses a D1 batch and checks that the gift update, entitlement insert, and gift linkage each affect one row.

This is a reasonable defensive shape, but it has not been tested against concurrent accept requests in D1. Add tests for two simultaneous accept requests, accept-versus-decline, duplicate request retries, and rollback behavior when entitlement insertion conflicts. Verify the exact D1 batch atomicity behavior in staging.

### 5. Gift and Premium entitlement precedence — intentionally unresolved

The route patch correctly blocks changing `/premium/status` until the exact deployed query and frontend response contract are inspected. Do not add gift entitlements by replacing the existing paid-plan lookup. Preserve paid-plan state and expose gift entitlement separately unless an explicit product rule says otherwise.

### 6. Abuse controls and age-safety — release blockers

The patch document itself identifies rate limits, abuse monitoring, and age-safety checks as prerequisites. Confirm the actual Worker authentication middleware, request-size limits, per-user invite/gift rate limits, block enforcement, and age-policy rules before enabling these routes publicly. Do not enable promotional gifts until funding and eligibility rules are approved.

## Regression matrix to execute in staging

| Area | Required check | Expected |
|---|---|---|
| Existing routes | Random chat, friend requests/list/remove, profile, team, coin, Premium | Existing response contracts and behavior unchanged |
| Auth | Missing/invalid Firebase identity | Rejected before route logic |
| Call privacy | Non-participant reads or mutates a call | Denied or returns not found; no data leak |
| Call concurrency | Parallel invite and accept requests | At most one active call per participant |
| Call expiry | Pending expiry, accepted lease expiry, NULL lease | Correct terminal state; cannot revive |
| Notification | Notification insert failure after route mutation | Observable and recoverable; no silent lost notification |
| Gift concurrency | Parallel accept/decline and duplicate retry | Exactly one entitlement per gift |
| Gift eligibility | Blocked/non-friend and expired gift | Rejected; no entitlement created |
| Premium | Paid-only, gift-only, paid-plus-gift | Existing paid plan preserved; gift source separately represented |

## Deployment decision

**Do not deploy yet.** The route design has useful static safeguards, but notification consistency, gift concurrency, abuse controls, age-safety, existing-route regression, and real D1/Worker concurrency remain unverified.

The exact deployed Worker source must be inspected before integration. The repository `worker.js` placeholder must not be replaced. Apply migrations only to disposable staging D1 first. Production changes require passing staging evidence and explicit approval.

## Current evidence

- Repository patch and migration text reviewed: yes.
- Local SQLite checks from the separate local verification report: yes, limited to listed checks.
- Cloudflare D1 staging migration: not run.
- Worker integration/runtime tests: not run.
- Parallel HTTP concurrency tests: not run.
- Production deployment: not performed.


## 7. Follow-up repository search: notification helper and abuse controls

A repository-wide code search was performed for `createFriendNotification`, `friend_notifications`, `INSERT INTO notifications`, `createNotification`, `rateLimit`, and Firebase token-verification terms.

Evidence found:

- `createFriendNotification` appears in the prepared route patch as an assumed existing helper, but no helper definition was found in the searchable repository files.
- The schema audit lists `friend_notifications` and push-delivery tables, but the actual insert helper/column contract was not found in the route patch.
- The historical Worker audit says the pasted Worker required Firebase Bearer-token authentication, but also explicitly records that server-side rate limiting was not visible in that source.
- The repository `worker.js` remains a one-line placeholder and is not the deployed Worker source.

Conclusion:

- Notification insertion semantics, deduplication, retry behavior, and push queue coupling remain **unknown**.
- Rate limiting in the current deployed Worker remains **unverified**; the historical audit records no visible server-side rate limiter in the pasted source.
- The route patch cannot safely be integrated by assuming these helpers exist. The exact current Worker source and notification table schema/helper must be inspected first.
- Do not add a guessed `createFriendNotification` implementation or overwrite `worker.js`; that could break existing notification and push behavior.

Required evidence before implementation: exact deployed Worker source, `PRAGMA table_info(friend_notifications)`, relevant notification indexes/triggers, and the current helper's call contract. Then design notification retry/outbox and per-user rate limits against the actual implementation.


## 8. Staging-only notification schema inspection checklist

This is read-only inspection guidance, not a migration. Run only against the intended staging D1 database after confirming its identity. Do not run INSERT, UPDATE, DELETE, CREATE, DROP, or ALTER statements as part of this inspection.

### Stop conditions

- If the staging database identity is unclear, stop.
- If friend_notifications or an expected push table is absent, record that fact; do not create a guessed replacement table.
- If observed columns or types differ from route assumptions, stop and reconcile the route design with the actual schema.
- Redact real user IDs, message content, tokens, and personal data from evidence shared in public issues or commits.

### Read-only SQL

```sql
SELECT name, type
FROM sqlite_master
WHERE type = 'table'
  AND name IN (
    'friend_notifications',
    'user_notification_settings',
    'push_subscriptions',
    'push_event_log',
    'push_delivery_queue'
  )
ORDER BY name;

PRAGMA table_info(friend_notifications);
PRAGMA index_list(friend_notifications);

SELECT type, name, sql
FROM sqlite_master
WHERE type IN ('index', 'trigger')
  AND tbl_name = 'friend_notifications'
ORDER BY type, name;

PRAGMA table_info(user_notification_settings);
PRAGMA table_info(push_subscriptions);
PRAGMA table_info(push_event_log);
PRAGMA table_info(push_delivery_queue);

SELECT type, name, tbl_name, sql
FROM sqlite_master
WHERE type IN ('index', 'trigger')
  AND tbl_name IN (
    'user_notification_settings',
    'push_subscriptions',
    'push_event_log',
    'push_delivery_queue'
  )
ORDER BY tbl_name, type, name;
```

If a table is absent, skip its PRAGMA command and record it as absent. An empty PRAGMA result for a missing table is not a valid schema confirmation.

### Evidence record template

| Item | Staging observation | Evidence captured? |
|---|---|---|
| Database identity | Non-secret staging identifier | Yes / No |
| friend_notifications exists | Yes / No | Yes / No |
| Notification columns and types | Redacted PRAGMA output | Yes / No |
| Notification unique indexes | Redacted index list | Yes / No |
| Notification triggers | SQL definitions, if any | Yes / No |
| Push tables present | Exact present/absent names | Yes / No |
| Push queue/event schema | Redacted PRAGMA output | Yes / No |
| Existing notification helper | Exact source location and function contract | Yes / No |

### Integration design gates after schema evidence exists

1. Stable deduplication key for each call/gift event, including retry behavior.
2. Exact recipient and actor fields, event type, payload contract, and timestamp/read-state fields supported by the real table.
3. Whether notification insert and call/gift state mutation can safely share one D1 transaction/batch.
4. If not, a durable outbox/queue with retry, idempotency, observable failure state, and bounded attempts.
5. Push delivery behavior separately from in-app notification persistence; push failure must not silently erase the in-app event.
6. Per-user and per-recipient rate limits, block checks, age eligibility, and audit logging against the actual authenticated UID.
7. Regression tests proving existing notification listing/read routes and push delivery remain compatible.

No notification helper, column name, unique key, queue state, or rate-limit storage contract is assumed. This checklist intentionally makes no schema mutations.
