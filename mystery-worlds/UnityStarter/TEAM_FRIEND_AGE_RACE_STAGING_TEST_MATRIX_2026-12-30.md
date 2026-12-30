# RIYZONE — Team & Friend Race Staging Test Matrix
**Date:** 2026-12-30  
**Status:** Test specification only — not executed  
**Environment:** Isolated staging only  
**Production:** No changes authorized

## Preconditions — stop unless all are true
- [ ] The D1 database is positively identified as staging (record database ID).
- [ ] The exact active Worker source/version is captured and matched to the code under test.
- [ ] Actual table names, columns, unique indexes, partial indexes, and triggers are captured from sqlite_master and PRAGMA output.
- [ ] Test accounts are synthetic and controlled by the tester.
- [ ] No production user data or tokens are used.
- [ ] Baseline rows and expected state are recorded before each test.

Do not assume historical table names. Use only names confirmed by the schema inventory.

## Test execution method
For each race, launch the two requests as close together as the staging harness allows. Preserve sanitized request IDs, timestamps, HTTP status, response body shape, database row counts, and relevant state snapshots. Do not record authorization headers, tokens, DOB, or message contents. Repeat each race at least 20 times; increase repetitions if outcomes vary.

## A. Team invite acceptance and membership

| ID | Concurrent actions | Required invariant / expected result |
|---|---|---|
| TA-01 | Two accept requests for the same pending invite | Exactly one request claims the pending transition; at most one active membership is created. A losing request receives a stable conflict/already-processed response. |
| TA-02 | Accept and decline the same pending invite | Exactly one terminal state wins. The losing action must not create membership or overwrite the winner. |
| TA-03 | Two invites accepted for the same user into different teams | User must not end in two active teams if product rule is one active team per user. |
| TA-04 | Multiple users accept while team has one remaining slot | Active member count never exceeds the approved capacity. |
| TA-05 | Duplicate invite creation to same recipient/team | No duplicate active pending invite unless product policy explicitly allows it; response is deterministic. |
| TA-06 | Invite acceptance races with team closure | No membership is created in a closed/cancelled team. |
| TA-07 | Invite acceptance races with recipient leaving/cancelling eligibility | Final state follows the approved state machine; no stale membership or accepted invite inconsistency. |

## B. Team leave and readiness

| ID | Concurrent actions | Required invariant / expected result |
|---|---|---|
| TL-01 | Same member sends two leave requests | Membership is removed once; leader reassignment/closure runs only after a successful removal. |
| TL-02 | Leader leave races with another member leave | At most one valid leader remains while team is active; empty team is closed consistently. |
| TL-03 | Leave races with invite acceptance | No orphan membership; active count and team state remain consistent. |
| TL-04 | Ready toggle races with leave | A departed member cannot remain counted as ready. |
| TL-05 | Two readiness updates race with match start | Match start uses a consistent current membership/ready snapshot and does not start from stale readiness. |

## C. Friend request, messaging and block

| ID | Concurrent actions | Required invariant / expected result |
|---|---|---|
| FB-01 | Two crossed friend requests for the same pair | One logical friendship/request state; no duplicate directional records. |
| FB-02 | Accept races with reject for same request | Exactly one terminal request state; friendship rows exist only if accept wins. |
| FB-03 | Send message races with block | Once block wins, no later message from the blocked relationship is inserted. |
| FB-04 | Two message sends race while room is ended/reactivated | One valid room state; no duplicate active rooms if the schema intends one. |
| FB-05 | Duplicate send with same idempotency key | At most one stored message; retry returns the same logical result. |
| FB-06 | Unfriend races with message send | No message is accepted after friendship is no longer valid, according to the approved product rule. |

## D. Age-policy server enforcement

Use synthetic accounts representing unknown age, self-declared minor, self-declared adult, and verified states only if the product has an approved verification process. Do not treat self-declared adult as verified.

| ID | Account state | Attempt | Required result |
|---|---|---|---|
| AGE-01 | Unknown | Protected chat/team capability | Denied or restricted according to the approved matrix; server decides. |
| AGE-02 | Self-declared minor | Adult-only capability | Denied server-side. |
| AGE-03 | Self-declared adult | Adult-only capability | Must not be granted solely because of self-declaration if verification is required. |
| AGE-04 | Minor/unknown | Report, block, or SOS | Safety tools remain reachable under the approved safety policy. |
| AGE-05 | Any state | Client tampers with ageGroup in request body | Server ignores/rejects client-supplied authority; stored server state controls. |
| AGE-06 | Any state | Directly calls route bypassing UI | Same policy result as the UI path; no client-only enforcement. |

## Evidence record (copy for each test)
- Test ID:
- Staging database ID:
- Worker version / source hash:
- Synthetic account labels:
- Initial state snapshot:
- Request A ID / timestamp / HTTP result:
- Request B ID / timestamp / HTTP result:
- Final state snapshot:
- Invariant satisfied? PASS / FAIL:
- Sanitized log or screenshot reference:
- Repeat number:
- Reviewer:

## Failure handling
Any capacity overflow, duplicate active membership, inconsistent invite/request terminal state, blocked-message insertion, stale ready membership, age-policy bypass, or unhandled partial write is a release blocker. Stop the run, preserve sanitized evidence, and do not patch production directly.

## Exit gate
A test suite is considered ready for code review only when every applicable case passes repeatedly, schema invariants are demonstrated, the active Worker version is confirmed, and frontend response compatibility is checked. This document does not approve a Worker patch, D1 migration, or deployment.
