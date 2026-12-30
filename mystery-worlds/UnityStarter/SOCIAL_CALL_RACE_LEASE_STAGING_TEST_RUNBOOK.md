# RIYZONE — Social call race/lease staging runbook

Status: staging instructions only. No Cloudflare database or Worker was changed by this document.

## Safety boundary

- Use a disposable **staging D1 database**, never production.
- Confirm a backup/export and record the database name before applying SQL.
- Apply `BACKEND_SOCIAL_CALL_GIFT_D1_MIGRATION.sql` first.
- Apply `BACKEND_SOCIAL_CALL_RACE_LEASE_MIGRATION.sql` second, exactly once. It adds columns with ALTER TABLE and is not re-runnable.
- Integrate `WORKER_SOCIAL_CALL_RACE_LEASE_PATCH.md` into a copy of the exact Worker source used by staging. Do not replace the repository placeholder `worker.js`.
- Keep the 90-second lease and 30-second heartbeat as staging-only values until product approval.

## 1. Pre-migration checks

Run against staging D1:

```sql
SELECT name, sql
FROM sqlite_master
WHERE type = 'table' AND name = 'game_call_invites';

PRAGMA table_info(game_call_invites);

SELECT status, COUNT(*) AS rows
FROM game_call_invites
GROUP BY status;
```

Confirm the base table exists and has the expected columns from the base migration. If the race/lease columns already exist, stop: do not run the one-time migration again. Investigate the current schema first.

## 2. Apply migrations

1. Apply `BACKEND_SOCIAL_CALL_GIFT_D1_MIGRATION.sql`.
2. Verify `game_call_invites` exists.
3. Apply `BACKEND_SOCIAL_CALL_RACE_LEASE_MIGRATION.sql` once.
4. Verify the new columns and triggers:

```sql
PRAGMA table_info(game_call_invites);

SELECT name, sql
FROM sqlite_master
WHERE type = 'trigger'
  AND name IN (
    'trg_game_call_invites_one_active_insert_lease',
    'trg_game_call_invites_one_active_update_lease'
  );

SELECT call_id, status, last_activity_at, lease_expires_at
FROM game_call_invites
WHERE status = 'accepted';
```

The migration backfills existing accepted rows with a 90-second staging lease. Confirm that this temporary recovery policy is acceptable for the staging dataset.

## 3. Worker staging checks

Use two or more test accounts that are already mutual friends and are not blocked. Use unique clientRequestId values for each independent invitation.

| Test | Action | Expected result |
|---|---|---|
| S1 | One caller sends invitations to two friends at nearly the same time | One succeeds; the other receives 409 |
| S2 | Two callers invite the same recipient at nearly the same time | One succeeds; the other receives 409 |
| S3 | Reuse one participant in opposite caller/recipient roles | Second active invitation is rejected |
| S4 | Accept two overlapping pending invitations concurrently | At most one becomes accepted |
| S5 | Wait until a pending invite expires, then invite again | New invite is not blocked by the expired pending row |
| S6 | Let the original 60-second invite expiry pass after acceptance, but heartbeat within the lease | Accepted call remains active while lease is valid |
| S7 | Call heartbeat as a non-participant | No lease renewal |
| S8 | Let the lease expire, then send heartbeat | HTTP 410; expired lease cannot be revived |
| S9 | End an accepted call, then repeat end | First ends it; repeat returns the terminal state idempotently |
| S10 | Run regression checks for existing friend, random-chat, team, age-profile, Premium and coin routes | No unrelated regression |\n| S11 | Seed an accepted legacy row with `lease_expires_at IS NULL`, then run invite/status cleanup | It is finalized as ended and does not remain displayed as an active call |\n| S12 | Send heartbeat for an accepted row with a NULL lease | HTTP 410; row is finalized as ended; no lease is revived |

For concurrency tests, send requests from separate clients at nearly the same time; sequential requests do not prove race safety.

## 4. Database post-checks

```sql
SELECT call_id, caller_uid, recipient_uid, status,
       expires_at, last_activity_at, lease_expires_at, ended_at
FROM game_call_invites
ORDER BY created_at DESC
LIMIT 30;

SELECT status, COUNT(*) AS rows
FROM game_call_invites
GROUP BY status;
```

Review that no participant has more than one unexpired pending or unexpired accepted call. Terminal rows (declined, expired, ended) should not block a new invitation. Also inspect for legacy accepted rows with a missing lease; after cleanup, none should remain accepted for the tested participants:\n\n```sql\nSELECT call_id, caller_uid, recipient_uid, status, lease_expires_at\nFROM game_call_invites\nWHERE status = 'accepted' AND lease_expires_at IS NULL;\n```

## 5. Pass criteria and rollback

- All S1–S12 pass.
- Trigger conflict maps to HTTP 409; unrelated database errors are not swallowed.
- A heartbeat cannot renew a lease after expiry or for a non-participant.
- Existing routes pass regression tests.
- No media readiness is inferred from signalling status. This patch does not implement WebRTC/audio/video.

If any test fails, stop staging rollout and preserve logs. Do not deploy to production. For rollback, first disable the staging Worker route change and restore the prior staging Worker version. Do not drop the new columns or triggers until dependent staging code is rolled back and the data/schema impact has been reviewed.

## Current verification record

- Local in-memory SQLite syntax/guard smoke test: passed.
- Cloudflare D1 staging migration: not run.
- Worker integration and concurrency tests: not run.
- Production deployment: not performed.
