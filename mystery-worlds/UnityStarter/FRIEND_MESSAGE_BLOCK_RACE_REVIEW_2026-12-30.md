# RIYZONE Friend Message and Block Race Review — 2026-12-30

**Review basis:** static findings from `WORKER_SOURCE_STATIC_SECURITY_REVIEW_2026-12-30.md`, based on Worker source pasted by the project owner. This is not proof that the pasted source matches the active deployed Worker.

**Status:** staging-only review and test specification. No live D1 query, schema change, Worker edit, production write, or deployment was performed.

## 1. Static finding

The reviewed `/friends/messages/send` route checks block state and room/friendship state before inserting a message. It may reactivate an ended room, but the reviewed reactivation check does not verify that exactly one row changed. The final message INSERT does not itself re-check that the room is still active, the friendship is still mutual, and neither participant has blocked the other.

A block can therefore race with the earlier checks. A successful early check is not sufficient proof that the relationship remains allowed at the moment the message is inserted.

## 2. Required invariants

1. A message may be inserted only for the authenticated sender and the intended recipient in the correct friendship room.
2. At the message-insert decision point, the room must be in an allowed active state.
3. At that same decision point, the friendship must still be mutual and neither direction of block may exist.
4. If a block operation has already taken effect before the message's guarded insertion, the message must not be inserted.
5. A send request that loses the race must return a non-success result; it must not report that a message was sent.
6. Room reactivation must be conditional on current friendship and block state and must confirm that the intended transition actually changed a row.
7. A duplicate client retry must not create duplicate messages if the API supports a client request/idempotency identifier.
8. The sender must not be able to use a room identifier to send as another user or to an unrelated recipient.
9. A failed or zero-row guarded INSERT must not trigger a success notification.
10. The block route and send route must have a clearly defined concurrency/serialization policy, validated against the actual D1 runtime.

## 3. Race scenarios to resolve

### A. Sender blocks recipient while send is in flight
The send route may pass an initial block check before the block commits. The final insertion must be guarded against current block state. If the block wins, no message row is inserted.

### B. Recipient blocks sender while send is in flight
The same rule applies in the reverse direction. Both block directions must be considered in the guarded database predicate.

### C. Friendship is removed while send is in flight
A stale room read must not allow a message after the mutual friendship relationship is no longer valid.

### D. Two requests reactivate the same ended room
Only a valid transition should reactivate the room. A retry or competing request must not infer success merely because the room is already active. Confirm the intended idempotency contract.

### E. Room is blocked or closed while send is in flight
The final message insertion must not succeed against a room whose current state disallows messaging.

### F. Duplicate send retry
If the client retries after a timeout, the API should use an existing request identifier or a schema-supported idempotency mechanism to avoid duplicate message rows. Do not invent a new column before schema review.

## 4. Implementation constraints

- Preserve authentication and existing participant checks as early validation, but do not rely on them as the final authorization decision.
- Put the decisive friendship, room-state, and bidirectional block predicates into the final guarded INSERT or an equivalent transaction-safe operation supported by the actual D1 schema.
- Check the final INSERT affected-row count and return a conflict/forbidden outcome when no row was inserted.
- Guard room reactivation with the same relationship predicates and verify the affected-row count.
- Do not assume that separate D1 batch statements are serialized against another request in the way required. Verify transaction semantics and statement ordering in staging.
- Define the observable ordering rule: if the block transition commits first, later message insertion must fail; if message insertion commits first, the block takes effect afterward. Ensure the API and UI behavior match that rule.
- Avoid leaking whether a recipient exists or has a particular relationship state in unauthorized responses.
- Keep notifications downstream of confirmed message insertion. If notification delivery is asynchronous, use a durable retry/outbox design only after the actual schema and helper behavior are reviewed.

No executable SQL is included because the exact table names, columns, constraints, triggers, and active Worker route must be confirmed first.

## 5. Staging test matrix

Run only against isolated staging data and the confirmed active staging Worker.

| ID | Scenario | Expected invariant |
|---|---|---|
| FB-01 | Normal mutual friends send a message | Exactly one valid message is inserted. |
| FB-02 | Sender blocks recipient before send | No message inserted; request is rejected. |
| FB-03 | Recipient blocks sender before send | No message inserted; request is rejected. |
| FB-04 | Send races with sender blocking recipient | Result follows the defined commit ordering; no message is inserted after the block takes effect. |
| FB-05 | Send races with recipient blocking sender | Same bidirectional block invariant holds. |
| FB-06 | Send races with friendship removal | No message is inserted once the friendship is no longer mutual. |
| FB-07 | Two concurrent room reactivation attempts | Room reaches one valid active state; no request falsely claims an unperformed transition. |
| FB-08 | Send races with room closure/block state change | No message is inserted into a disallowed room state. |
| FB-09 | Client retries a send after simulated timeout | Idempotency contract is preserved; no duplicate message if request identifier support exists. |
| FB-10 | Authenticated user supplies another user's room ID | No cross-user message access or insertion. |
| FB-11 | Final guarded INSERT affects zero rows | API returns non-success and does not send a success notification. |
| FB-12 | Notification write fails after a valid message insert | Message result remains accurate; notification retry/monitoring behavior is explicit. |
| FB-13 | Database error occurs during guarded send/reactivation | No misleading success response; final persisted state is inspected. |

For each race test, record request start/commit ordering where available, response status/body, final room/friendship/block/message rows, affected-row counts, and notification state. Repeat concurrency tests to expose timing-sensitive failures.

## 6. Evidence required before patching

1. Exact active Cloudflare Worker source for send, block, friendship removal, and room reactivation routes.
2. Read-only staging D1 definitions for friendship, block, room, and message tables.
3. Unique indexes, foreign keys, and triggers affecting these records.
4. Existing client message/request identifier contract, if any.
5. D1 runtime evidence for transaction/batch semantics and guarded INSERT affected-row reporting.
6. Existing notification helper schema and retry/monitoring behavior.

## 7. Release gates

- [ ] Exact active Worker source confirmed and secrets redacted.
- [ ] Actual staging schema, indexes, and triggers inspected.
- [ ] Final message INSERT is guarded by current room, mutual friendship, and both block directions.
- [ ] Room reactivation is guarded and its transition result checked.
- [ ] FB-01 through FB-13 pass on staging.
- [ ] Existing friend request/accept and team race regression tests pass.
- [ ] No message is accepted after a block transition has taken effect.
- [ ] Frontend response and retry behavior remain compatible.
- [ ] Explicit approval obtained before production deployment.

## 8. Conclusion

The static review identified a plausible send-versus-block/reactivation race because the final message insertion is not shown to repeat the decisive relationship predicates. A schema-aware guarded write and concurrent staging tests are required. This document is a review only; no live fix has been applied.
