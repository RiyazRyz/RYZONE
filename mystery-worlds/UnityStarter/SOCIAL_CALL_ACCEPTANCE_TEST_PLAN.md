# RIYZONE — friend call signalling acceptance test plan

Status: test specification only. No Worker, D1 database, media service, or client UI was changed by this document.

## Scope

This plan covers the one-to-one invitation/signalling routes in `WORKER_SOCIAL_CALL_GIFT_ROUTE_PATCH.md`:

- `POST /game/social/calls/invite`
- `POST /game/social/calls/respond`
- `POST /game/social/calls/end`
- `GET /game/social/calls/status`

These routes create and update invitation records only. They do not establish an audio/video session and do not provide WebRTC, TURN/SFU, camera/microphone permission handling, or a four-player room. Do not describe a call as media-connected based only on an `accepted` database status.

## Preconditions

1. Use a disposable/staging D1 database with `BACKEND_SOCIAL_CALL_GIFT_D1_MIGRATION.sql` applied.
2. Integrate the route patch into the exact Worker source in staging; do not replace the repository's placeholder `worker.js`.
3. Use test accounts A and B as accepted mutual friends, and C as an unrelated account.
4. Confirm block checks in both directions and confirm the existing authentication middleware supplies `user.uid`.
5. Use unique client request IDs for independent test cases.
6. Keep camera and microphone disabled; no media transport is in scope.

## Invitation and access tests

| ID | Scenario | Expected result |
|---|---|---|
| CALL-01 | A invites accepted, unblocked friend B | HTTP 201; one pending invite; 60-second response window; `mediaReady=false` |
| CALL-02 | A retries the same `clientRequestId` | Same call ID and current status; no duplicate row or notification |
| CALL-03 | A invites self | HTTP 400; no row |
| CALL-04 | A invites unrelated C | HTTP 403; no row |
| CALL-05 | Either direction is blocked | HTTP 403; no row |
| CALL-06 | Request omits or malforms `clientRequestId` | HTTP 400; no row |
| CALL-07 | A or B already has an unexpired pending invitation | HTTP 409; no second active/pending invitation |
| CALL-08 | A or B already has an accepted call record | HTTP 409; no new invitation until the accepted record is ended |
| CALL-09 | Expired pending invitation exists | It is changed to expired and does not block a new invitation |
| CALL-10 | Invite notification delivery fails after row insertion | API behavior is observable and retry/reconciliation is defined; no duplicate invite is created |
| CALL-11 | A requests status | Only A's own sent/received call records are returned |
| CALL-12 | C requests another user's call status by guessing an ID | No private call record is exposed |

## Response and lifecycle tests

| ID | Scenario | Expected result |
|---|---|---|
| CALL-13 | B accepts a valid pending invitation | HTTP 200; status accepted; camera/microphone remain off; `mediaReady=false` |
| CALL-14 | B declines a valid pending invitation | HTTP 200; status declined; no media session |
| CALL-15 | A attempts to respond to its own outgoing invite | HTTP 404; recipient-only response enforced |
| CALL-16 | C attempts to respond to B's invite | HTTP 404; no status change |
| CALL-17 | B responds after the 60-second expiry | HTTP 410; status expired; no acceptance |
| CALL-18 | B submits malformed `accept` value | HTTP 400 |
| CALL-19 | B submits two competing accept/decline requests | At most one transition from pending succeeds; final state is not overwritten |
| CALL-20 | Either participant ends an accepted call | HTTP 200; status ended and `ended_at` set |
| CALL-21 | Unrelated C attempts to end an accepted call | HTTP 404; active call remains unchanged |
| CALL-22 | A tries to end a pending or declined invitation | HTTP 404 under the current route contract; no invalid transition |
| CALL-23 | A or B starts another call after the previous call is ended | New invitation may be created |
| CALL-24 | Accepted call is abandoned because a client disconnects without calling `/end` | Flag as a lifecycle gap: accepted row can remain active and block future calls; do not release it by client-side guesswork. Add a server-authoritative heartbeat/lease or reviewed timeout policy before production. |

## Concurrency and database checks

- Fire two invite requests from the same user with different request IDs at the same time. Confirm the application does not create two pending/accepted call records. The current route's read-then-insert sequence is not a database-enforced single-active-call constraint; add a transactional or database-enforced guard before relying on this under concurrency.
- Fire two responses for the same invite at the same time. Confirm exactly one pending-to-terminal/accepted transition succeeds.
- Confirm `UNIQUE(caller_uid, client_request_id)` prevents duplicate retries.
- Confirm `room_id` is unique.
- Confirm accepted calls remain visible after the original 60-second invitation expiry.
- Confirm expired pending invitations do not appear as accepted/active.
- Confirm no call route deducts coins or changes membership.
- Confirm notifications contain only the intended recipient and do not expose private profile or match data to unrelated users.

## Release blockers

1. The current invite handler performs a read-then-insert check for existing pending/accepted calls. Concurrent requests can pass the check together unless a database-level or transactional invariant is added. Do not claim one-active-call enforcement is race-safe until this is fixed and tested.
2. Accepted calls have no server-side lease or automatic stale-call recovery. A client crash can leave an accepted row blocking later calls. Choose and test a server-authoritative lifecycle policy before production.
3. The patch relies on helper signatures and authentication/CORS behavior from the actual deployed Worker. Validate them against that exact source.
4. Add rate limiting, abuse controls, age/safety policy checks, audit logging, and integration tests.
5. Do not deploy until staging tests pass and production approval is explicit.

## Not implemented

This document does not implement live audio/video, group calls, WebRTC signalling beyond the stored invitation state, media permissions, four-player room membership, or any production deployment.
