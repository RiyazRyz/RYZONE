# RIYZONE Team Invite Creation and Capacity Race Review — 2026-12-30

**Review basis:** static findings in `WORKER_SOURCE_STATIC_SECURITY_REVIEW_2026-12-30.md`, based on Worker source pasted by the project owner. This review does not confirm that the pasted source is the exact active Cloudflare Worker.

**Status:** staging-only review and test specification. No D1 query, schema change, migration, Worker edit, production write, or deployment was performed.

## 1. Static finding

The reviewed team invite-creation route checks team capacity, friendship, online presence, and whether the recipient already belongs to an active team before inserting an invite. These are read-before-write checks. Their results can become stale if another request changes the team membership, recipient membership, friendship, or invite state before the INSERT.

The static review therefore requires database uniqueness/guard protections for duplicate pending invitations and authoritative validation when an invite is accepted. A successful invite creation must not be treated as a reservation of a team slot unless the product and schema explicitly implement slot reservation.

## 2. Required invariants

1. A team must never exceed its configured active-member capacity. The currently reviewed product logic uses a four-member team; confirm the exact deployed policy before implementation.
2. Concurrent invite creation must not bypass the active-member capacity rule.
3. A recipient who is already in an active team must not receive an actionable invite if the product policy disallows it.
4. A recipient must not be accepted into more than one active team through concurrent invitations.
5. Only eligible participants may invite; friendship and any applicable block rules must be checked authoritatively.
6. Duplicate pending invites for the same logical team/recipient pair must be prevented or resolved by a documented idempotent policy.
7. A pending invite must not become an active membership unless acceptance revalidates team status, capacity, recipient eligibility, and current invite state.
8. Expired, withdrawn, declined, or otherwise terminal invites must not be accepted by a delayed request.
9. Team closure/cancellation must invalidate or make unusable all outstanding invites.
10. Invite retries must not create duplicate notifications or multiple actionable invitations.
11. Online presence must not be treated as a durable authorization or membership guarantee; it may change immediately after a pre-check.
12. Every successful response must correspond to a persisted invite transition, not merely a successful earlier read.

## 3. Race scenarios

### A. Multiple invitations compete for the final team slot
Two or more invite requests may observe the same available capacity and insert invites concurrently. If pending invites reserve slots, reservation must be atomic. If they do not reserve slots, acceptance must perform the definitive capacity check. The product must document which model applies.

### B. Multiple invite acceptances compete for the final slot
Two recipients may accept different pending invites for the same team at nearly the same time. The final active membership count must remain within capacity.

### C. One recipient receives invitations from multiple teams
The same recipient may be invited by different teams and accept both concurrently. The database/route design must ensure the recipient cannot become an active member of multiple teams if the product permits only one active team per user.

### D. Duplicate invite creation
The inviter double-taps or retries after a timeout. Only one logical pending invite should remain actionable, with a stable response contract.

### E. Friendship or block changes during invite creation
A friendship or block may change after the initial check. The invite must not be inserted if current policy disallows the relationship at the guarded write point.

### F. Recipient membership changes during invite creation
The recipient joins another team after the pre-check but before the invite insert. The resulting invite must be non-actionable or rejected according to the documented policy; acceptance must still enforce the one-active-team invariant.

### G. Team closes while invites are being created or accepted
A delayed invite creation or acceptance must not leave an actionable invitation for a terminal team or create membership after closure.

### H. Inviter leaves or loses eligibility
The inviter may leave the team or lose permission after the initial check. The write must confirm current inviter membership/role and team state.

### I. Presence changes
The recipient may go offline after the online check. Define whether presence is only a user-experience hint or a hard invitation requirement. Do not assume a stale presence read remains true.

## 4. Implementation constraints

- Confirm whether pending invitations reserve team capacity. Do not silently switch between reservation and acceptance-time capacity models.
- If pending invites reserve slots, implement an atomic capacity reservation model with schema-backed constraints or a transaction-safe guarded operation.
- If pending invites do not reserve slots, enforce capacity at acceptance time using a guarded write that cannot overfill the team under concurrent accepts.
- Check recipient active-team eligibility at acceptance time, not only invite-creation time.
- Ensure one-active-team-per-user and team-capacity invariants are supported by the actual schema and transaction strategy.
- Add or confirm uniqueness protection for one logical pending invite per team/recipient pair, accounting for terminal historical rows.
- Guard invite creation with current inviter membership/role, team state, and current relationship policy.
- Treat online presence as advisory unless the product explicitly requires it and can revalidate it safely.
- Do not rely on JavaScript read-before-insert checks as the sole concurrency protection.
- Verify D1/SQLite transaction and affected-row semantics on staging before using a multi-statement batch.
- Do not invent table names, columns, indexes, triggers, or executable SQL before inspecting the actual schema.

## 5. Staging test matrix

Run only against isolated staging data and the confirmed active staging Worker.

| ID | Scenario | Expected invariant |
|---|---|---|
| TI-01 | Valid member invites an eligible friend | One valid pending invite is created. |
| TI-02 | Same invite is submitted twice concurrently | One logical actionable invite; retry behavior is documented and stable. |
| TI-03 | Multiple invite creations compete for the last available slot | Capacity model is respected; no overbooking if invites reserve slots. |
| TI-04 | Two recipients accept different invites for the final team slot | Active team membership never exceeds configured capacity. |
| TI-05 | One recipient accepts invitations from two teams concurrently | Recipient ends in at most one active team. |
| TI-06 | Recipient joins a team after invite creation but before acceptance | Acceptance is rejected or resolved by the documented policy; no second active team. |
| TI-07 | Friendship is removed before invite insertion | Invite is not created if current policy requires friendship. |
| TI-08 | Either participant blocks the other during invite creation | Current block policy is enforced at the guarded write. |
| TI-09 | Inviter leaves or loses invite permission before insertion | Unauthorized/stale invite creation does not succeed. |
| TI-10 | Team closes while invite creation is in flight | No actionable invite remains for the closed team. |
| TI-11 | Team closes while invite acceptance is in flight | No active membership is created in the terminal team. |
| TI-12 | Invite expires before delayed acceptance | No membership is created. |
| TI-13 | Recipient goes offline after presence pre-check | Outcome follows the documented advisory/mandatory presence policy. |
| TI-14 | Duplicate pending invite already exists | No second logical actionable invite is created. |
| TI-15 | Notification insert fails after invite creation | Invite result remains accurate; notification retry/monitoring is explicit. |
| TI-16 | Inviter is not an active team member or lacks required role | Invite creation is rejected without state change. |
| TI-17 | Database error occurs during guarded creation/acceptance | No misleading success; persisted state and rollback behavior are inspected. |

For every test, record initial rows, capacity counts, invite IDs, request ordering, HTTP responses, final membership/invite rows, affected-row counts, and notification state. Repeat concurrency tests to expose timing-sensitive outcomes.

## 6. Evidence required before patching

1. Exact active Worker source for invite creation, invite acceptance/decline, team leave, team closure, and membership changes.
2. Read-only staging D1 definitions for teams, memberships, invitations, and friendship/block records.
3. Unique and partial indexes, foreign keys, and triggers relevant to capacity and one-active-team constraints.
4. Product decision on whether pending invitations reserve capacity.
5. Product decision on whether recipients may have multiple pending invitations and whether online presence is mandatory.
6. Verified D1 transaction/batch and affected-row semantics for the exact guarded operations.
7. Existing frontend retry, notification, and invite-expiry contracts.

## 7. Release gates

- [ ] Exact active Worker source confirmed; secrets redacted.
- [ ] Actual staging schema, indexes, and triggers inspected read-only.
- [ ] Pending-invite capacity model explicitly approved.
- [ ] One-active-team-per-user and max-team-capacity invariants protected under concurrency.
- [ ] TI-01 through TI-17 pass on staging.
- [ ] Team accept/decline, leave/reassignment, and ready/leave regression tests pass.
- [ ] No duplicate actionable invites or orphaned invites for closed teams.
- [ ] Frontend retry and notification behavior remain compatible.
- [ ] Explicit approval obtained before production migration or deployment.

## 8. Conclusion

The static review identifies stale read-before-insert checks in team invite creation and unresolved concurrency risks around team capacity and recipient eligibility. The capacity reservation policy must be decided before implementation. Schema-aware guarded writes and concurrent staging tests are required. This document is a review only; no live fix has been applied.
