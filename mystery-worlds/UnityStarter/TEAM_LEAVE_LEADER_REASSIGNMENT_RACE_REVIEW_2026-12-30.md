# RIYZONE Team Leave and Leader Reassignment Race Review — 2026-12-30

**Review basis:** static findings recorded in `WORKER_SOURCE_STATIC_SECURITY_REVIEW_2026-12-30.md`, based on Worker source pasted by the project owner. This is a design and test review, not confirmation of the currently deployed Worker or live D1 schema.

**Status:** staging-only review. No SQL migration, D1 query, production write, Worker edit, or deployment was performed.

## 1. Confirmed concern from the static review

The `/teams/leave` route performs a membership-removal UPDATE and then executes leader reassignment and empty-team cancellation statements in the same batch. The route checks the membership UPDATE's change count only after the batch has completed.

If the membership UPDATE changes zero rows—for example, because another request already removed the member—the later statements may still execute. This can cause a duplicate leave request to affect leader or team state even though that request did not remove a membership.

**Required invariant:** leader reassignment and team cancellation must occur only when the current leave operation successfully removes exactly one active membership. A zero-row removal must be an idempotent no-op for all downstream team state.

## 2. Leader reassignment rules

Before implementing a fix, confirm the real schema and current route transaction structure. The intended invariants are:

- A departing leader must not remain the active leader after their membership is removed.
- The replacement must be a currently active member of the same team.
- The departing user must never be selected as their own replacement.
- Concurrent leader-leave requests must not produce two leaders or leave a non-member as leader.
- Selection must be deterministic under concurrency, using a documented ordering rule supported by the actual schema (for example, a stable membership timestamp plus unique user identifier). Do not assume column names before schema inspection.
- The membership removal, leader assignment, and any team-state transition must be coordinated so partial outcomes cannot leave inconsistent state.
- If no eligible active member remains, the team must transition to its terminal/cancelled state consistently.

Do not implement leader reassignment as an unconditional follow-up UPDATE based only on a pre-read list of members. That list can become stale before the write.

## 3. Last-member departure and invite cleanup

When the last active member leaves:

- The team must not remain joinable or appear active.
- Pending invitations associated with the closed team must no longer be accept-able.
- Invite acceptance racing with final-member departure must not create a new active membership in a team that has already become terminal.
- Team closure and invite invalidation must be part of a guarded, consistent database operation.
- Repeated leave requests must not reopen, reassign, or otherwise mutate the closed team.

The exact terminal status values and invite table/column names must be read from the actual D1 schema; this review intentionally does not invent them.

## 4. Leave versus invite-accept race

A member leaving while another user's invite is being accepted creates a critical consistency case. The acceptance path must verify that the team is still eligible to accept members at the point the membership is inserted—not merely from an earlier read.

Required outcome: once the team is terminal/closed, no concurrent or retried invite acceptance may create an active membership. The accept path and leave/close path must use compatible guarded state transitions. Validate SQLite/D1 transaction and `changes()` semantics on staging before choosing an implementation.

## 5. Staging test matrix

Run these only after the exact schema and exact active Worker source have been confirmed in a non-production environment.

| ID | Scenario | Expected invariant |
|---|---|---|
| TL-01 | Ordinary member leaves a team | Exactly that active membership is removed; leader and team remain valid. |
| TL-02 | Leader leaves with one eligible member remaining | Remaining active member becomes the only leader. |
| TL-03 | Leader leaves with multiple eligible members | Exactly one eligible active member is selected by the documented deterministic rule. |
| TL-04 | Last active member leaves | Team reaches its terminal state; no active membership remains. |
| TL-05 | Same user repeats leave after successful leave | Idempotent result; no additional leader/team mutation. |
| TL-06 | Two leave requests for the same member run concurrently | At most one operation removes the membership; the losing request causes no downstream changes. |
| TL-07 | Two leader departure operations race | No duplicate leader and no leader who is no longer an active member. |
| TL-08 | Leader leave races with invite acceptance | Final state satisfies team capacity, membership, and leadership invariants; no membership is created in a terminal team. |
| TL-09 | Membership removal affects zero rows | Reassignment and cancellation statements do not execute their state changes. |
| TL-10 | Database error occurs during reassignment/closure | No partial state is committed; verify actual D1 batch/transaction rollback behavior. |
| TL-11 | Last-member leave races with pending invite acceptance | Closed team has no newly accepted active member; pending invite cannot bypass closure. |
| TL-12 | Team closes with multiple pending invitations | All invitations are rendered unusable by guarded state or cleanup; no orphaned actionable invite remains. |

For each test, record initial rows, exact requests and ordering, response codes, final rows, and relevant statement change counts. Use isolated staging data and repeat concurrency tests enough times to expose timing-sensitive outcomes.

## 6. Schema and source evidence required before executable patch

Collect and review:

1. Exact D1 table definitions for teams, memberships, and team invitations.
2. All relevant unique, partial, and foreign-key indexes.
3. Triggers affecting membership, team status, leader identity, or invite state.
4. Exact current `/teams/leave` and invite-accept route implementations from the active Worker.
5. Existing transaction/batch boundaries and the D1 runtime's verified `changes()` behavior.
6. Existing status vocabulary and any cleanup/notification helpers invoked by these routes.

Do not guess table or column names, add a migration, or write a drop-in SQL patch until this evidence is available.

## 7. Release gate

- [ ] Exact active Worker source confirmed; secrets redacted.
- [ ] D1 schema, indexes, and triggers inspected read-only.
- [ ] Guarded leave/reassignment logic reviewed against actual schema.
- [ ] All TL-01 through TL-12 staging tests pass.
- [ ] Regression tests for team invite accept/decline and ready/leave races pass.
- [ ] Final state checked for orphaned memberships, multiple leaders, and actionable invites on closed teams.
- [ ] Explicit approval obtained before any production migration or deployment.

**Current conclusion:** the zero-row membership-removal issue is a confirmed static concern in the pasted source. Deterministic leader selection, last-member closure, and leave-versus-accept handling require schema-aware staging validation. No live fix has been applied.
