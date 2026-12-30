# RIYZONE — D1 Schema Evidence & Staging Test Record

**Status:** Documentation template only. No database statements are executed by this file.  
**Environment:** STAGING ONLY  
**Production changes:** Prohibited without a separate review and explicit approval.

## 1. Environment identity

- Cloudflare account/workspace label:
- Worker name:
- Worker environment (must say staging):
- Active Worker version / deployment ID:
- D1 database name:
- D1 database ID (do not include credentials):
- Worker D1 binding name:
- Inspection date/time (UTC):
- Inspector:

**Stop if:** the environment cannot be positively identified as staging, or the binding points to production.

## 2. Source evidence

- Exact active Worker source file/version reviewed:
- Source commit or version identifier:
- Source captured from Cloudflare dashboard on:
- Secrets and private values removed: YES / NO
- Auth middleware/helper identified:
- Notification helper identified:
- Rate-limit implementation identified:
- Relevant route names:

Do not paste API tokens, private keys, service-account JSON, passwords, or secret values into this record.

## 3. Schema inventory

Attach or paste the read-only inspection output from the companion SQL guide.

| Object | Exists? | Columns / definition captured? | Notes |
|---|---|---|---|
| team_members | | | |
| team_invites | | | |
| friend_rooms | | | |
| friend_messages | | | |
| blocks / block list table (actual name) | | | |
| friend request table (actual name) | | | |
| game_call_invites | | | |
| gift table (actual name) | | | |
| entitlement table (actual name) | | | |
| notification table(s) (actual names) | | | |

Record the actual names discovered in sqlite_master. Do not assume optional table names exist.

## 4. Constraints and indexes

For each relevant table, record:
- Primary key and unique constraints:
- Unique index definitions:
- Foreign keys:
- Check constraints:
- Relevant triggers:
- Whether active membership / active call uniqueness is enforced by the database:

**Do not proceed** when the required uniqueness or state-transition guarantees are absent or unclear.

## 5. Race-condition test evidence

Run only in an isolated staging environment with test accounts and test data. Record request IDs and sanitized logs; never record access tokens.

| Test | Expected result | Actual result | Pass / Fail | Evidence reference |
|---|---|---|---|---|
| Two users accept the same team invite concurrently | One accepted transition and one membership | | | |
| Accept and decline same invite concurrently | Exactly one terminal state | | | |
| Duplicate team membership attempt | Unique constraint prevents duplicate active membership | | | |
| Leave request repeated / raced | Membership and leader changes remain consistent | | | |
| Message send races with block action | Blocked message is not inserted | | | |
| Two friend requests for same pair | One logical pending request | | | |
| Team capacity race | Capacity is never exceeded | | | |
| Ready-state race | Team status reflects current membership | | | |
| Two call invites sharing a participant | At most one active call | | | |
| Accepted call lease expires | Stale call no longer blocks a new call | | | |
| Duplicate gift acceptance | One entitlement only | | | |
| Accept/decline gift race | Exactly one terminal outcome | | | |
| Notification persistence failure | State and notification retry behavior are explicit and recoverable | | | |
| Rate-limit and age-policy checks | Server enforces documented policy | | | |

## 6. Compatibility and release gates

- Frontend response contract checked:
- Existing paid entitlement precedence preserved:
- Notification retry/outbox behavior proven:
- Firebase authentication and token validation proven:
- Server-side rate limits proven:
- Server-side age policy reviewed and tested:
- Logs contain no secrets or unnecessary personal data:
- Rollback plan rehearsed:
- Independent reviewer:

## 7. Decision

Choose one:

- [ ] STOP — evidence incomplete or a test failed.
- [ ] READY FOR CODE REVIEW — staging evidence complete; no production deployment implied.
- [ ] APPROVED FOR STAGING PATCH — explicit approval recorded separately.

Production deployment requires a separate change review and explicit approval. This template itself does not authorize any migration, Worker update, or deployment.
