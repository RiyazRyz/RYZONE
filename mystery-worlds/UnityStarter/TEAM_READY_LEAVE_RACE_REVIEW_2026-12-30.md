# RIYZONE Team Ready and Leave Race Review — 2026-12-30

**Review basis:** static Worker review and staging-only race-fix plan in this repository, both based on source text previously supplied by the project owner. This review does not confirm that the supplied source matches the active deployed Worker.

**Status:** documentation and test specification only. No D1 query, schema change, SQL migration, Worker edit, production write, or deployment was performed.

## 1. Static concern

The reviewed ready route updates a member's ready state and then separately updates the team state. The earlier static review identified that the team-state transition must be verified as dependent on a successful membership readiness update. A stale or concurrent request may otherwise cause the team state to reflect readiness that is no longer valid—for example, if a member leaves while the ready operation is in progress.

The exact route statements, table names, status values, and D1 transaction behavior must be checked against the exact active Worker and staging schema before implementation.

## 2. Required invariants

1. A user can become ready only while they are still an active member of the same team.
2. A ready transition must not be accepted for a member whose leave operation has already successfully removed their active membership.
3. Team readiness/start state must be derived from the current active membership set, not from stale client state or an earlier read.
4. The team must not enter a ready/start state unless the required number of active members are present and every required active member is ready.
5. If a member leaves, their readiness must no longer count toward the team's readiness condition.
6. Concurrent ready requests must not cause a false team-ready transition.
7. Concurrent leave requests must not leave stale ready flags or a team state that claims readiness without the required active members.
8. Repeated ready/leave requests must be idempotent and must not cause unrelated membership or team-state changes.
9. A closed/cancelled team must not be made ready again by a delayed or retried ready request.
10. Any response indicating success must correspond to a database state transition that actually occurred.

## 3. Race scenarios

### A. Ready versus leave for the same member
If a member's ready request races with their leave request, the final database state must not contain an active ready contribution from a user who is no longer an active member. The operations need compatible conditional predicates and transaction-safe ordering.

### B. Final ready request versus another member leaving
A team may appear to reach its required ready count while a different member is leaving. The team-state transition must re-evaluate the active member and ready counts at the point of transition.

### C. Multiple ready requests at the threshold
Two or more members may submit ready requests close together. The transition must happen only once the database confirms the required active membership and readiness conditions. Do not rely on a client-side count or a count fetched before the update.

### D. Ready retry after team closure
A delayed request or client retry must not move a terminal team back into a ready or active state.

### E. Concurrent departures
If multiple members leave close together, the team must not remain in a ready state based on members who have already left. If no eligible members remain, the existing team closure policy must apply consistently.

## 4. Staging test matrix

Run only against an isolated staging database after confirming the exact active Worker source and actual D1 schema.

| ID | Scenario | Expected invariant |
|---|---|---|
| TR-01 | One active member marks ready | Only that active member's ready state changes. |
| TR-02 | Non-member or already-removed user sends ready | No membership or team state changes; request is rejected. |
| TR-03 | Member ready races with same member leave | Final state has no active ready contribution from a removed member. |
| TR-04 | Last required ready request races with another member leave | Team does not enter ready/start state unless the final active-member set still satisfies the requirement. |
| TR-05 | Multiple members mark ready concurrently | Exactly the valid threshold transition occurs; no false-ready state. |
| TR-06 | Same ready request is retried | Stable idempotent outcome; no duplicate transition or side effect. |
| TR-07 | Two members leave concurrently near readiness threshold | Final team state matches the remaining active membership and ready states. |
| TR-08 | Ready request arrives after team closure | Closed team remains closed. |
| TR-09 | Ready update affects zero rows | Any dependent team-state transition is a no-op. |
| TR-10 | Database error occurs between readiness and team-state operations | No partial state is committed; confirm actual D1 transaction behavior. |
| TR-11 | Team has fewer than required active members but stale ready flags remain | Team cannot be marked ready based on stale flags. |
| TR-12 | Team reaches required active-member and ready count | Team transitions only once and only from an allowed prior state. |

For each test, record initial rows, exact request ordering, HTTP responses, final rows, affected-row counts, and whether any notification or other side effect occurred. Repeat concurrency tests to check timing-sensitive outcomes.

## 5. Schema/source evidence required

Before writing executable SQL or Worker code, inspect and record:

- Actual team and team-membership table definitions.
- Actual ready-state columns and allowed team/member status values.
- Unique indexes and constraints relevant to active membership.
- Triggers that modify readiness, membership, or team state.
- Exact ready, leave, and team-start route implementations from the active Worker.
- D1 batch/transaction behavior and affected-row/SQLite `changes()` semantics for the exact statement sequence.
- Existing frontend response contracts and any notification/side-effect behavior.

Do not assume table names or column names from older plans. Do not create migration SQL until the live staging schema is inspected read-only.

## 6. Release gates

- [ ] Exact active Worker source confirmed; secrets removed before sharing.
- [ ] Staging D1 schema, indexes, and triggers inspected read-only.
- [ ] Ready and leave transitions use compatible guarded predicates.
- [ ] TR-01 through TR-12 pass on staging.
- [ ] Existing invite-accept and leader-reassignment race tests still pass.
- [ ] No stale ready flags, false-ready teams, or closed teams reopened.
- [ ] Frontend response compatibility verified.
- [ ] Explicit approval obtained before production migration or deployment.

## 7. Conclusion

The key static risk is a team-state transition that is not proven to depend on a successful, current membership-ready update. Ready-versus-leave and threshold-versus-leave cases require schema-aware staging tests. This document is a review checklist only; no live fix has been applied.
