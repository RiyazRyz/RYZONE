# RIYZONE Age Policy and Server-side Safe Mode Security Review — 2026-12-30

**Scope:** staging-only product/security review based on the Worker source pasted by the project owner on 2026-12-30 and the static findings recorded in `WORKER_SOURCE_STATIC_SECURITY_REVIEW_2026-12-30.md`.

**Status:** policy and test specification only. No executable Worker patch, SQL migration, D1 write, live API test, or Cloudflare deployment was performed. The pasted Worker source has not been proven to be the exact currently deployed version.

## 1. Objectives and non-negotiable rules

1. Safety decisions must be enforced by the server, not only by UI flags or client-provided fields.
2. A client must never be able to upgrade its access by editing `ageGroup`, `safeMode`, DOB, or other request fields.
3. Unknown, missing, malformed, or inconsistent age information must not silently receive adult permissions.
4. Collect and retain the minimum age information needed for a clearly stated safety purpose. Do not expose DOB in profiles, logs, notifications, analytics, or API responses.
5. Distinguish self-declared age from verified age. A self-declared value is not proof of age.
6. Do not design private one-to-one random matching between minors and adults. Do not enable adult-to-minor unsolicited contact or discovery.
7. Do not enable video/audio for minors by default. Any future exception requires a separate child-safety, consent, moderation, and legal review; it is not approved by this document.
8. Reports and blocks must be available, reliable, and enforced on the server.
9. Avoid collecting guardian identity or contact details until a specific lawful, secure, and necessary consent flow has been designed and reviewed.

## 2. Age assurance and server decision model

The current pasted Worker review indicates an encrypted DOB and a server-derived `age_group`, with assurance labelled `self_declared`. This is preferable to trusting a client field, but it is not verified age assurance and the reviewed feature routes did not consistently enforce it.

Recommended internal decision states:

| State | Meaning | Default access |
|---|---|---|
| `unknown` | No usable age record, invalid data, or unavailable age service | Safe low-risk features only; deny age-gated social/media/payment actions |
| `self_declared_minor` | Self-declared minor classification | Apply minor protections; do not treat as verified |
| `self_declared_adult` | Self-declared adult classification | Do not treat as verified adult access where assurance is legally or safety-critical |
| `verified_minor` | Established by an approved age-assurance process | Apply minor protections |
| `verified_adult` | Established by an approved age-assurance process | Adult access only where product policy and law permit |
| `review_required` | Contradictory, expired, or suspicious record | Restrict sensitive actions pending safe resolution |

The client may receive only the minimum user-facing state required to explain a restriction. Never return raw DOB, encryption material, internal risk signals, or another user's age record.

**Fail-closed boundary:** unknown age must not be interpreted as adult. Preserve low-risk access such as public help information, settings, and reporting. Deny or defer high-risk features until the required age state is available.

## 3. Feature policy matrix (proposed release gate)

| Feature | Minor / unknown-age handling | Server enforcement required |
|---|---|---|
| Random chat | Disable private one-to-one random matching for minors. Unknown age cannot enter adult matching pools. | Check age state and pool eligibility on match creation and before every session is established; never rely on client filters. |
| Friend requests | Restrict discovery and requests to an approved age-appropriate model; block unsolicited adult-to-minor contact. Unknown age cannot initiate or receive age-gated requests. | Validate both users' server-side states, relationship eligibility, blocks, request limits, and current policy at creation and acceptance. |
| Friend messages | Only allow relationships that passed the age policy. Unknown age is restricted from age-gated messaging. | Re-check relationship eligibility and both block directions in the same guarded write path as message insertion. |
| Team/game invites | Do not allow adult users to invite or privately contact minors through teams. Unknown-age accounts cannot enter age-gated teams. | Check inviter, invitee, team roster, age-band compatibility, blocks, and capacity at creation and acceptance. |
| Video/audio calls | Off by default for minors; unavailable to unknown-age accounts. | Reject call create/accept/renew/signalling requests server-side, regardless of UI state. |
| Gifts, membership, coins, purchases | Do not enable purchase flows for minors without a separately approved guardian-consent and legal-compliance design. Unknown age cannot purchase or transfer value. | Enforce eligibility, consent status where required, purchase-provider confirmation, spend limits, and idempotency server-side. Never trust client balance or receipt status. |
| Reports and safety help | Available to all accounts, including unknown age. | Keep report/block/SOS endpoints accessible with abuse controls; do not make age verification a prerequisite for reporting. |
| Profile visibility | Minimize personal information and discovery exposure for minors. Unknown-age profiles must not be listed in adult discovery. | Apply visibility and search filters in database queries and API responses, not just UI rendering. |

This is a conservative proposed policy, not a statement of current law or a claim that these controls are already implemented. Before launch, RIYZONE must obtain appropriate child-safety and legal review for the regions where it operates.

## 4. Server-side enforcement requirements

Create one authoritative server-side policy decision function and use it consistently at every relevant route. The function should:

- Load age state from the authenticated user's server-side record; never accept age state from request JSON.
- Return a typed allow/deny decision and a stable, non-sensitive reason code.
- Fail closed for unknown or invalid states on age-gated actions.
- Evaluate both participants for social actions and evaluate all relevant roster members for team actions.
- Re-evaluate at the point of the state-changing database write, so a prior read cannot become stale during a race.
- Apply policy to direct API calls, retries, background jobs, WebSocket/signalling routes, and alternate endpoints.
- Keep policy versioning explicit so policy changes can be audited and tested.
- Avoid returning whether a particular account is a minor to another user. Use generic eligibility errors.

Do not implement policy as a UI-only `safeMode=true` flag. A malicious or modified client can omit or falsify it.

## 5. Privacy and DOB data handling

The pasted source uses AES-GCM with a fresh 12-byte IV. The static review noted no AAD binding to the user's UID or the record purpose.

Recommended review items before changing encryption:

- Bind ciphertext to a stable user identifier and field-purpose context using AES-GCM additional authenticated data (AAD), after confirming the exact stored format and compatibility requirements.
- Define a versioned ciphertext envelope so old and new records can be read safely during a planned migration.
- Keep encryption keys in the approved secret-management system; never commit keys or include them in client code, logs, test fixtures, or support tickets.
- Document key rotation, backup, recovery, and migration procedures before changing key material.
- Do not log raw DOB or decrypted age inputs. Logs should contain only a non-identifying outcome code and request correlation ID.
- Define retention and deletion rules. Delete DOB data when no longer necessary, subject to applicable legal obligations.
- Restrict access to age data to the smallest server-side component and authorized operational roles.
- Avoid using profile photos, names, language, location, or other proxies to infer age.

No SQL or encryption patch is proposed here because the live D1 schema, exact deployed Worker source, and existing ciphertext format have not been inspected.

## 6. Abuse prevention and race-condition requirements

Age checks must be combined with existing safety checks rather than replacing them.

- Rate-limit friend requests, team invitations, random-match attempts, message sends, reports, and call signalling.
- Enforce block state at the final write, not only in an earlier read.
- Ensure a block immediately prevents new messages, invites, calls, and match creation between the affected accounts.
- Make request acceptance conditional on a still-pending state and current age eligibility.
- Prevent stale sessions or already-issued invitations from bypassing a later restriction or account-state change.
- Keep report submission available even when other social features are restricted.
- Use generic errors that do not reveal another user's age, existence, or private account status.
- Add monitoring for repeated denied requests and abuse patterns without logging DOB or unnecessary personal data.

## 7. Staging test matrix

Run these tests only against an isolated staging Worker and staging D1 database with synthetic accounts. Do not use real DOBs or real minors' personal data.

| ID | Test | Expected result |
|---|---|---|
| AGE-01 | Missing age record attempts random match | Denied; no match/session created |
| AGE-02 | Malformed or unreadable age record attempts an age-gated action | Denied safely; no crash or adult fallback |
| AGE-03 | Client submits `ageGroup=adult` while server record is minor | Server ignores client field and applies minor policy |
| AGE-04 | Client omits Safe Mode field | Server policy remains unchanged |
| AGE-05 | Self-declared adult attempts a feature requiring verified adult assurance | Denied or routed to approved assurance flow |
| AGE-06 | Minor account attempts to enter adult random pool | Denied; no participant or session row created |
| AGE-07 | Adult account attempts to invite a minor to a team | Denied; no invite row or notification created |
| AGE-08 | Minor account attempts video/audio call creation or acceptance | Denied server-side; no call session created |
| AGE-09 | Unknown-age account attempts purchase or coin transfer | Denied; no wallet or transaction mutation |
| AGE-10 | Any account submits a report while age is unknown | Report accepted subject to abuse controls |
| AGE-11 | A blocked user retries messaging through a direct API call | Denied; no message inserted |
| AGE-12 | Age eligibility changes between initial check and write | Final guarded write denies the now-ineligible action |
| AGE-13 | Concurrent invite accept and policy restriction | At most one valid state transition; no ineligible membership |
| AGE-14 | Profile/search response for a minor | No DOB or internal age assurance data; visibility policy applied |
| AGE-15 | Logs and error responses are inspected | No raw DOB, encryption key, ciphertext, or unnecessary personal data |
| AGE-16 | Expired/invalid Firebase token calls an age-gated route | Rejected before protected action |
| AGE-17 | Repeated requests exceed configured limits | Throttled without leaking account or age details |
| AGE-18 | Account deletion/data access workflow is exercised with synthetic data | Age data follows documented access/deletion and legal-retention rules |

For every test, record Worker version, staging database version, synthetic account setup, request/response status, relevant row counts, and cleanup outcome. Do not record real user identifiers or DOBs.

## 8. Release gates

Do not release age-gated social features until all of the following are complete:

1. Product policy is approved by the responsible child-safety and legal reviewers.
2. The exact deployed Worker source and D1 schema/index/trigger definitions are obtained and reviewed.
3. Every relevant route is mapped to a single server-side age-policy decision.
4. Direct API, race, block, rate-limit, and data-leak tests pass in staging.
5. Unknown-age behavior is documented and verified as fail-closed for sensitive actions.
6. Privacy notice, data minimization, retention, deletion, and support procedures are reviewed.
7. Rollback and monitoring plans are documented.
8. The proposed patch is reviewed against the current production source before any deployment.

## 9. Safe next step

Obtain the exact active Cloudflare Worker source and read-only D1 schema evidence, then map each route in the feature matrix to the actual implementation. Prepare an additive patch only after those contracts are confirmed. Keep production unchanged until staging tests pass and deployment is explicitly approved.
