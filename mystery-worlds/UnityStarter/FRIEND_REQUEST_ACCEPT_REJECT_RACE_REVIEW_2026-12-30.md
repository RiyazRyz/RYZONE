# RIYZONE Friend Request, Accept and Reject Race Review — 2026-12-30

**Review basis:** static findings recorded in `WORKER_SOURCE_STATIC_SECURITY_REVIEW_2026-12-30.md`, based on Worker source pasted by the project owner. This review does not confirm that the pasted source is the exact active Cloudflare Worker.

**Status:** staging-only review and test specification. No D1 query, schema change, migration, Worker edit, production write, or deployment was performed.

## 1. Static findings

The reviewed friend-request creation route performs read-before-insert checks. Two requests can pass those checks concurrently unless the database has suitable uniqueness constraints or the write itself is guarded. The static review also notes that friend acceptance uses a conditional request-state UPDATE followed by two `INSERT OR IGNORE` friendship writes. That is safer against duplicate friendship rows than an unguarded insert, but concurrent accept/reject and crossed-request outcomes still need verification.

The exact table names, column names, request status vocabulary, and indexes must be confirmed from the actual staging schema. This document does not assume or invent them.

## 2. Required invariants

1. A pending request represents one logical requester/recipient pair, not multiple duplicate rows.
2. The authenticated user can only create, accept, or reject requests where they are the authorized participant.
3. A request can transition from pending to one terminal outcome only once.
4. Acceptance creates the intended friendship relationship exactly once and only if the acceptance transition actually won.
5. Rejection must not create friendship rows.
6. A late accept after a successful reject must not create friendship.
7. A late reject after a successful accept must not undo a valid friendship unless the product explicitly defines that behavior.
8. Crossed requests (A requests B while B requests A) must resolve to one documented, consistent outcome.
9. Repeated requests and retries must be idempotent and must not create duplicate logical requests or friendships.
10. Block state and any applicable age/safety policy must be checked at the authoritative server/database decision point.
11. Capacity or other eligibility checks must be revalidated at write time where concurrent changes can invalidate an earlier read.
12. Notifications must be emitted only for confirmed state transitions and must not change the truth of the underlying request result.

## 3. Race scenarios

### A. Duplicate same-direction request creation
Two identical request attempts may both pass read-before-insert checks. Database constraints or a guarded write must ensure only one pending logical request exists.

### B. Crossed requests
A sends B a request while B sends A a request. Define whether the second action auto-accepts the existing pending request, returns a conflict, or follows another explicit product rule. Whichever behavior is selected must be atomic and consistent under concurrency.

### C. Accept versus reject
The recipient sends accept and reject requests concurrently. Only one pending-to-terminal transition may win. Friendship rows must be created only if acceptance won.

### D. Duplicate accept
A recipient retries accept after a timeout or duplicate tap. The API must not create extra friendship rows or report a new transition if the request was already terminal. The exact idempotent response contract should be documented.

### E. Duplicate reject
Repeated reject requests must not create friendship rows or mutate a later/new request that happens to use the same pair.

### F. Request versus block
A block may be created after initial request validation but before insertion or acceptance. The final guarded write must respect the current block policy in both directions.

### G. Request versus friendship already established
Concurrent request creation and friendship creation must not leave a redundant pending request for a pair that is already friends, unless the product explicitly requires a different state.

### H. Stale request identifier
A delayed response using an old request ID must not act on a replacement request or another pair's request.

## 4. Implementation constraints

- Keep authentication and participant checks, but ensure the database transition itself is conditional on the correct request ID, recipient, and pending state.
- Friendship insertion must depend on proof that the current accept operation changed the request from pending to accepted—not merely on finding a row whose status is already accepted.
- Verify D1/SQLite `changes()` semantics for the exact batch sequence before relying on them.
- Confirm unique indexes for logical request pairs and friendship pairs, including how reverse-direction requests are represented.
- Define and implement one crossed-request policy. Do not let timing decide product behavior accidentally.
- Re-check both-direction block state in the authoritative write path.
- Keep notification creation downstream of a confirmed transition. Notification failure handling must be explicit and observable.
- Do not invent schema columns, indexes, triggers, or executable SQL before inspecting the actual D1 schema.

## 5. Staging test matrix

Run only against isolated staging data and the confirmed active staging Worker.

| ID | Scenario | Expected invariant |
|---|---|---|
| FR-01 | One user sends a normal request | One pending logical request is created. |
| FR-02 | Same request is submitted twice concurrently | No duplicate pending logical request. |
| FR-03 | A and B send crossed requests concurrently | Outcome follows the documented crossed-request policy exactly once. |
| FR-04 | Recipient accepts a pending request | One accepted transition and one logical friendship. |
| FR-05 | Recipient rejects a pending request | One rejected transition; no friendship created. |
| FR-06 | Accept races with reject | Exactly one terminal transition wins; friendship exists only if accept wins. |
| FR-07 | Two accepts race | One transition and no duplicate friendship rows. |
| FR-08 | Two rejects race | One terminal transition; no friendship rows. |
| FR-09 | Accept is retried after timeout | No duplicate friendship; response follows documented idempotency contract. |
| FR-10 | Old request ID is used after a new request is created | Old ID cannot mutate the new request. |
| FR-11 | Request creation races with block | No request is created if the applicable block policy disallows it at the guarded write. |
| FR-12 | Acceptance races with block | Acceptance outcome follows the documented block ordering/policy; no disallowed friendship. |
| FR-13 | Request creation races with friendship creation | No inconsistent duplicate pending request/friendship state. |
| FR-14 | Wrong user attempts accept/reject | No state change and no private request details disclosed. |
| FR-15 | Notification insert fails after successful transition | Request/friendship result remains accurate; notification retry/monitoring is explicit. |

For each test, record initial rows, request IDs, request ordering, HTTP responses, final request/friendship/block rows, affected-row counts, and notification state. Repeat concurrent cases to expose timing-sensitive failures.

## 6. Evidence required before patching

1. Exact active Worker source for request creation, accept, reject, block, and friendship removal.
2. Read-only staging D1 definitions for friend requests, friendships, blocks, and related notification tables.
3. Unique indexes, foreign keys, partial indexes, and triggers affecting those records.
4. Current frontend request ID and retry behavior.
5. Existing API response contract for crossed requests and terminal retries.
6. Verified D1 transaction/batch and affected-row semantics for the exact statement sequence.

## 7. Release gates

- [ ] Exact active Worker source confirmed; secrets redacted.
- [ ] Actual staging schema, indexes, and triggers inspected read-only.
- [ ] One crossed-request policy approved and documented.
- [ ] Accept/reject transition and friendship writes are guarded as one consistent operation.
- [ ] FR-01 through FR-15 pass on staging.
- [ ] Friend-message/block and team race regression tests pass.
- [ ] No duplicate logical requests, duplicate friendships, or stale-ID mutations.
- [ ] Frontend retry and response behavior remain compatible.
- [ ] Explicit approval obtained before production migration or deployment.

## 8. Conclusion

The static review identifies a plausible duplicate-request race in read-before-insert creation and unresolved concurrency outcomes for accept/reject and crossed requests. A schema-aware guarded transition, uniqueness review, explicit crossed-request policy, and staging concurrency tests are required. This document is a review only; no live fix has been applied.
