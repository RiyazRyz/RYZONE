# RIYZONE — Social call race/lease static code review

Status: static review of repository patch documents only. No deployed Worker source was available. No D1 migration or Worker deployment was performed.

Reviewed:
- `WORKER_SOCIAL_CALL_RACE_LEASE_PATCH.md`
- `WORKER_SOCIAL_CALL_GIFT_ROUTE_PATCH.md`
- `BACKEND_SOCIAL_CALL_RACE_LEASE_MIGRATION.sql`

## Findings

### F1 — High: active-call pre-check is not lease-aware

The gift-route patch currently checks:

```sql
(status = 'pending' AND expires_at > unixepoch())
OR status = 'accepted'
```

This treats every accepted row as active, including rows whose lease is expired or NULL. The race/lease patch cleans up expired accepted leases before the pre-check, but that does not cover accepted rows with a NULL lease. Such a row can block a new invitation indefinitely even though the database trigger correctly ignores accepted rows without a valid lease.

Recommended replacement:

```sql
SELECT call_id FROM game_call_invites
WHERE (caller_uid = ? OR recipient_uid = ?)
  AND (
    (status = 'pending' AND expires_at > unixepoch())
    OR (status = 'accepted' AND lease_expires_at > unixepoch())
  )
LIMIT 1
```

Apply only after the lease migration has run. This aligns the friendly pre-check with the trigger's active-row definition.

### F2 — Medium: migration backfill renews every accepted row for 90 seconds

The migration sets every accepted row with a NULL lease to `unixepoch() + 90`. That includes genuinely stale accepted calls. For a staging migration this may temporarily treat old calls as active again.

Before applying the migration, inspect accepted rows and decide whether they should be ended or deliberately receive a fresh staging lease. Safer staging sequence: snapshot/list accepted rows, end stale rows according to an agreed cutoff, then backfill only calls explicitly considered active. Do not change production data without an approved policy and backup.

### F3 — Medium: expired accepted cleanup and lease-aware pre-check must stay consistent

The cleanup currently expires accepted rows only when `lease_expires_at IS NOT NULL AND lease_expires_at <= unixepoch()`. This is appropriate for explicit expired leases, but NULL-lease accepted rows remain accepted. The pre-check must therefore use the lease predicate in F1 rather than a bare `status = 'accepted'`. Also add a staging test for an accepted row with NULL lease to confirm it does not block a new invite after migration policy is applied.

### F4 — Medium: heartbeat failure path can mask a database guard error

The heartbeat UPDATE changes `lease_expires_at`, which is included in the update trigger. If another active call overlaps, the trigger may abort the heartbeat UPDATE. The current heartbeat handler does not catch/map that trigger error. In normal valid state this should be rare, but staging should verify it and the handler should return a controlled conflict response for the known guard error rather than an unhandled server error.

### F5 — Low: acceptance lease duration is duplicated

The shared constant is `CALL_LEASE_SECONDS = 90`, but the acceptance UPDATE embeds `unixepoch() + 90`. Use a bound `?` parameter with the shared constant so acceptance and heartbeat cannot silently drift apart.

## Integration checks

- Preserve the existing invite idempotency lookup before creating a new invitation.
- Keep the DB trigger as the final race-safe guard; the SELECT pre-check is only for a friendly response.
- Preserve existing participant authorization, mutual-friend/block checks, and notification behavior.
- Keep accept as one conditional UPDATE that sets status and lease together; map the known trigger abort to HTTP 409.
- Keep end/status queries participant-scoped.
- Keep terminal states from blocking new calls.
- Do not paste the patch into the repository placeholder `worker.js`; integrate only into the exact deployed Worker source after it is obtained and reviewed.
- Signalling records and leases do not implement WebRTC or live audio/video.

## Required staging tests before deployment

1. New invite is allowed when the only previous accepted row has an expired lease.
2. New invite is allowed when the only previous accepted row has a NULL lease, according to the agreed migration cleanup policy.
3. New invite is blocked by a valid accepted lease.
4. New invite is blocked by an unexpired pending invitation.
5. Two overlapping accepts cannot both become accepted.
6. Heartbeat renews only a valid accepted call for a participant.
7. Nonparticipant heartbeat changes no row.
8. Heartbeat after expiry cannot revive the call.
9. Heartbeat trigger conflict returns a controlled HTTP response.
10. Repeated end is idempotent and terminal rows do not block future calls.
11. Existing random-chat, friend, team, age-profile, Premium, and coin routes pass regression tests.

## Release boundary

This is a static document review, not an execution test. No Cloudflare D1 schema was inspected or changed; no deployed Worker source was changed; no live HTTP/concurrency tests were run. Production deployment remains blocked until the exact Worker source is reviewed, the migration is applied and tested in staging, and explicit production approval is received.
