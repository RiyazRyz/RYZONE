# RIYZONE — Social Call Lease Migration Cross-Check

**Date:** 2026-12-30  
**Status:** Static repository review only. No D1 database was queried or changed. No Worker was deployed.

## Files compared

- `BACKEND_SOCIAL_CALL_GIFT_D1_MIGRATION.sql`
- `BACKEND_SOCIAL_CALL_RACE_LEASE_MIGRATION.sql`
- `WORKER_SOCIAL_CALL_GIFT_ROUTE_PATCH.md`
- `WORKER_SOCIAL_CALL_RACE_LEASE_PATCH.md`
- `SOCIAL_CALL_RACE_LEASE_STAGING_TEST_RUNBOOK.md`

## Findings

### 1. Migration order is consistent, but the second migration is one-time only

The base migration creates `game_call_invites` with the fields used by the lease migration. The lease migration then adds `last_activity_at` and `lease_expires_at`. The runbook correctly requires the base migration first and the lease migration exactly once.

**Gate:** Before applying the lease migration, inspect `PRAGMA table_info(game_call_invites)`. If either lease column already exists, stop and inspect the actual schema. Do not rerun the ALTER TABLE statements.

### 2. Legacy accepted-call backfill needs explicit staging review

The lease migration gives every existing `status='accepted'` row a fresh 90-second lease when `lease_expires_at` is NULL. This is a deliberate staging recovery policy, but it can temporarily treat an old abandoned accepted row as active.

**Gate:** Review the staging rows and approve the backfill behavior before running the migration. Do not assume that a newly assigned lease proves a call is actually connected.

### 3. Trigger and Worker responsibilities are complementary

The lease-aware triggers provide the final database guard for overlapping active calls. The Worker patch performs cleanup of expired or NULL-lease accepted rows and maps the trigger conflict to HTTP 409.

**Gate:** Test concurrent HTTP requests against Cloudflare D1. Local SQLite smoke tests do not prove D1 concurrency behavior or Worker error mapping.

### 4. Route patch must be integrated together with the lease patch

The original call route patch does not initialize or renew leases and its end/status handlers do not include all lease cleanup/idempotency behavior. The lease patch supplies replacement logic for those routes.

**Gate:** Do not deploy only one of the two route patches. Integrate the compatible combined route behavior into the exact active Worker source, then run the full staging regression suite.

### 5. Notification helper remains an unresolved dependency

The route patch calls `createFriendNotification`, but its implementation and schema contract are not included in the route patch. Existing review notes also identify a possible state-change-success / notification-write-failure gap.

**Gate:** Inspect the actual helper, notification schema, deduplication behavior, and retry/outbox design before release. Do not invent a replacement helper or swallow notification errors.

### 6. Call signalling is not media transport

The route responses correctly use `mediaReady: false`. The database schema stores invitation state only; it does not implement WebRTC, audio/video transport, camera/microphone permission flow, or group calls.

**Gate:** Keep UI copy and release notes explicit that these files describe invitation/signalling only.

## Required staging sequence

1. Positively identify a disposable staging D1 database and its Worker binding.
2. Capture the current schema and existing accepted-call rows.
3. Confirm the base schema matches the migration assumptions.
4. Apply the base migration if required and verified.
5. Apply the lease migration once only if both lease columns are absent.
6. Verify the two lease triggers and the resulting table schema.
7. Integrate both call route patches into the exact staging Worker source.
8. Run concurrent invite, accept, heartbeat, expiry, end, notification, and regression tests.
9. Record failures as BLOCKED/FAIL; do not infer success from static review.
10. Obtain a separate explicit approval before any production change.

## Verification boundary

- Repository file contents fetched and compared: YES.
- SQL syntax/semantics newly tested in Cloudflare D1: NO.
- Staging migration executed: NO.
- Worker source integrated: NO.
- Concurrent HTTP tests run: NO.
- Production deployment: NO.

**Conclusion:** The documented migration order and intended integration are broadly aligned, but the backfill policy, exact active Worker source, notification helper, and Cloudflare D1 concurrency behavior remain release gates. This review authorizes no database or Worker changes.
