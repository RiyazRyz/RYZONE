# RIYZONE — Team Invite Accept/Decline Race Review

**Date:** 2026-12-30  
**Status:** Static review and staging test specification only. No executable Worker patch or D1 migration is included. No database or Worker was changed.

## 1. Known finding from the supplied Worker source review

The earlier static review identified this unsafe pattern:

- A batch attempts to change a team invite from pending to accepted.
- A later membership INSERT selects an invite based on its accepted status.
- The INSERT is not proven to depend on the current request having performed the pending-to-accepted transition.
- JavaScript checks the first statement's affected-row count only after the batch has already executed.

This can allow a membership insert to occur even when this request did not win the state transition, depending on the exact SQL and transaction semantics. A later JavaScript check cannot undo a membership row that has already been committed.

The exact active Worker source and current D1 schema must be reviewed before turning this finding into executable SQL.

## 2. Required invariants

1. Only the intended recipient may accept or decline an invite.
2. Only a currently pending, unexpired invite may transition to accepted or declined.
3. Exactly one terminal transition may win when accept and decline race.
4. A membership row may be inserted only as part of the same successful acceptance transition.
5. Retrying an already accepted invite must not create another membership.
6. A declined, expired, cancelled, or otherwise terminal invite must never create membership.
7. Active membership uniqueness must be enforced by a database constraint/index compatible with historical inactive rows.
8. The response must distinguish a newly successful transition from an already-handled invite without exposing another user's data.

## 3. Safe design direction — not executable SQL

The implementation should make the membership insert conditional on proof that the current acceptance request performed the state transition.

Possible design directions to validate in staging:

- A single guarded SQL statement using UPDATE ... RETURNING and an INSERT ... SELECT based only on the rows returned by that same statement, if supported by the exact Cloudflare D1 SQLite version and API path.
- Or a D1 batch whose later statement explicitly depends on a request-unique transition marker written by the first statement, with transaction atomicity and statement ordering verified on the actual D1 runtime.

Do not rely on a plain status='accepted' lookup: it cannot distinguish the current winning request from an older accepted state.

Do not rely on a JavaScript meta.changes check after an unguarded membership INSERT has already executed.

Before choosing either design, test the exact SQL behavior in a disposable staging D1 database.

## 4. Accept/decline concurrency matrix

| Scenario | Required result |
|---|---|
| Two accept requests arrive concurrently | One transition wins; one active membership |
| Accept races with decline | Exactly one terminal outcome; membership only if accept wins |
| Two decline requests arrive concurrently | One decline transition; stable terminal response |
| Retry accept after successful acceptance | No duplicate membership |
| Accept an expired invite | No membership |
| Accept an already declined invite | No membership |
| Wrong user attempts accept/decline | No state or membership change |
| Duplicate membership insert | Database uniqueness guard prevents duplicate active membership |
| Invite expires while accept is in flight | Outcome follows one atomic database condition; no stale acceptance |

## 5. Required schema evidence

First inspect the actual staging database table inventory. Then capture exact metadata for the real table names discovered:

- Invite table columns, primary key, status values, expiry field, recipient field, team field.
- Membership table columns, active/inactive representation, primary key, and team/user fields.
- Unique indexes and their column order.
- Partial-index predicates, if used.
- Foreign keys and relevant triggers.
- Any request/idempotency marker columns already present.

Do not assume names such as team_invites or team_members are the deployed names. Do not create a migration until the exact schema is known.

## 6. Team leave must be reviewed separately

The earlier review also found that leader reassignment and team cancellation could run even if the membership removal changed zero rows.

Do not combine a leave fix with the invite acceptance patch until each state transition has its own proven guard. The leave path needs separate tests for repeated leave, leader leave, last-member leave, and leave racing with invite acceptance.

## 7. Staging acceptance gates

- [ ] Exact active staging Worker source confirmed.
- [ ] Exact staging D1 schema captured.
- [ ] Atomic accept/decline SQL behavior verified on Cloudflare D1.
- [ ] Concurrent accept/accept test passes.
- [ ] Concurrent accept/decline test passes.
- [ ] Duplicate retry test passes.
- [ ] Expired and terminal invite tests pass.
- [ ] Active membership uniqueness verified.
- [ ] Frontend response contract remains compatible.
- [ ] Existing team, friend, random chat, call, age-policy, and coin routes pass regression tests.
- [ ] Rate limiting and server-side age policy are separately reviewed.

## 8. Deployment boundary

This document is a review specification only. It does not change D1, does not contain a ready-to-run migration, and does not authorize a Worker deployment. Production changes require a separate review and explicit approval.
