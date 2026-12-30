# RIYZONE Staging Evidence Cross-Reference — 2026-12-30

## Purpose

This index connects existing static reviews, staging test specifications, and evidence templates for RIYZONE Worker/D1 social features. It is a navigation and release-coordination document only.

**Status boundary:** No staging API tests are recorded as executed by this document. No D1 schema inspection, migration, Worker edit, or deployment is performed here. A written test specification is not evidence that a test passed.

## Evidence map

| Area | Static review / design | Test specification or runbook | Evidence capture |
|---|---|---|---|
| Call lifecycle and lease | [Call race/lease Worker patch](WORKER_SOCIAL_CALL_RACE_LEASE_PATCH.md); [cross-check](SOCIAL_CALL_LEASE_MIGRATION_CROSSCHECK_2026-12-30.md) | [Call lease staging runbook](SOCIAL_CALL_RACE_LEASE_STAGING_TEST_RUNBOOK.md) | [D1 schema and staging evidence template](D1_SCHEMA_EVIDENCE_AND_STAGING_TEST_RECORD_TEMPLATE.md) |
| Call/gift routes | [Gift route patch proposal](WORKER_SOCIAL_CALL_GIFT_ROUTE_PATCH.md); [security review](SOCIAL_CALL_GIFT_ROUTE_REGRESSION_SECURITY_REVIEW.md) | [Call lease staging runbook](SOCIAL_CALL_RACE_LEASE_STAGING_TEST_RUNBOOK.md) | [D1 schema and staging evidence template](D1_SCHEMA_EVIDENCE_AND_STAGING_TEST_RECORD_TEMPLATE.md) |
| Team invite accept/decline | [Team invite accept/decline race review](TEAM_INVITE_ACCEPT_DECLINE_RACE_REVIEW_2026-12-30.md) | [Team/friend/age staging matrix](TEAM_FRIEND_AGE_RACE_STAGING_TEST_MATRIX_2026-12-30.md) | [D1 schema and staging evidence template](D1_SCHEMA_EVIDENCE_AND_STAGING_TEST_RECORD_TEMPLATE.md) |
| Team leave and leader reassignment | [Team leave race review](TEAM_LEAVE_LEADER_REASSIGNMENT_RACE_REVIEW_2026-12-30.md) | [Team/friend/age staging matrix](TEAM_FRIEND_AGE_RACE_STAGING_TEST_MATRIX_2026-12-30.md) | [D1 schema and staging evidence template](D1_SCHEMA_EVIDENCE_AND_STAGING_TEST_RECORD_TEMPLATE.md) |
| Team ready/leave | [Team ready/leave race review](TEAM_READY_LEAVE_RACE_REVIEW_2026-12-30.md) | [Team/friend/age staging matrix](TEAM_FRIEND_AGE_RACE_STAGING_TEST_MATRIX_2026-12-30.md) | [D1 schema and staging evidence template](D1_SCHEMA_EVIDENCE_AND_STAGING_TEST_RECORD_TEMPLATE.md) |
| Team invite capacity | [Team invite creation/capacity race review](TEAM_INVITE_CREATION_CAPACITY_RACE_REVIEW_2026-12-30.md) | [Team/friend/age staging matrix](TEAM_FRIEND_AGE_RACE_STAGING_TEST_MATRIX_2026-12-30.md) | [D1 schema and staging evidence template](D1_SCHEMA_EVIDENCE_AND_STAGING_TEST_RECORD_TEMPLATE.md) |
| Friend requests | [Friend request accept/reject race review](FRIEND_REQUEST_ACCEPT_REJECT_RACE_REVIEW_2026-12-30.md) | [Team/friend/age staging matrix](TEAM_FRIEND_AGE_RACE_STAGING_TEST_MATRIX_2026-12-30.md) | [D1 schema and staging evidence template](D1_SCHEMA_EVIDENCE_AND_STAGING_TEST_RECORD_TEMPLATE.md) |
| Friend messages and blocks | [Friend message/block race review](FRIEND_MESSAGE_BLOCK_RACE_REVIEW_2026-12-30.md) | [Team/friend/age staging matrix](TEAM_FRIEND_AGE_RACE_STAGING_TEST_MATRIX_2026-12-30.md) | [D1 schema and staging evidence template](D1_SCHEMA_EVIDENCE_AND_STAGING_TEST_RECORD_TEMPLATE.md) |
| Age and Safe Mode | [Age policy security review](AGE_POLICY_SERVER_SIDE_SAFE_MODE_SECURITY_REVIEW_2026-12-30.md); [route enforcement checklist](AGE_POLICY_ROUTE_ENFORCEMENT_CHECKLIST_2026-12-30.md); [shared guard design](SHARED_AGE_POLICY_GUARD_INTEGRATION_DESIGN_2026-12-30.md); [route-by-route checklist](AGE_GUARD_ROUTE_BY_ROUTE_INTEGRATION_CHECKLIST_2026-12-30.md) | [Team/friend/age staging matrix](TEAM_FRIEND_AGE_RACE_STAGING_TEST_MATRIX_2026-12-30.md) | [D1 schema and staging evidence template](D1_SCHEMA_EVIDENCE_AND_STAGING_TEST_RECORD_TEMPLATE.md) |

## Required prerequisites before executable staging tests

1. Obtain the complete, exact Worker source from the intended staging Worker/environment. The repository's worker.js placeholder is not a substitute.
2. Confirm the target D1 database is staging, not production. Capture read-only schema evidence using [the D1 inspection preparation guide](D1_READ_ONLY_SCHEMA_INSPECTION_RACE_FIX_PREP.md).
3. Reconcile actual route names, request/response shapes, table names, indexes, triggers, and helper functions against the source and schema. Do not infer them from review documents.
4. Use synthetic test accounts and non-sensitive test data. Record the exact Worker version, database identity, test IDs, request pair, timestamps, response status/body summary, and resulting row state. Do not include tokens, OTPs, passwords, or personal data.
5. Run each race test only against the confirmed staging environment. Capture both requests and final database state; a single successful response is not enough to establish race safety.
6. Record each test as PASS, FAIL, BLOCKED, or NOT RUN, with evidence. Never mark a test PASS from code inspection alone.
7. Review regressions and release gates before any production approval.

## Current blockers

- Complete active Worker source has not been supplied/verified; the repository placeholder is only a placeholder.
- Actual D1 schema and trigger definitions have not been inspected in a confirmed staging database.
- The listed route patches and policy designs are proposals/checklists, not integrated or deployed Worker code.
- The test matrices/runbooks are specifications; no execution results are asserted here.
- Notification helper behavior, age assurance semantics, and unresolved schema/helper contracts must be verified from the exact source and staging environment.

## Safe stop conditions

Stop without writes if the environment cannot be positively identified as staging, if the Worker source/version differs from the reviewed source, if any required table/column/index/trigger is missing or ambiguous, or if test execution could affect real users or production records.

## Release evidence checklist

- [ ] Exact staging Worker source/version archived and reviewed.
- [ ] Staging D1 identity confirmed; read-only schema evidence captured.
- [ ] Route and helper contracts reconciled with source.
- [ ] Migrations reviewed and applied only to staging with rollback plan.
- [ ] Race, authorization, age-policy, abuse-limit, and regression tests executed.
- [ ] Each result includes reproducible evidence and final row-state verification.
- [ ] No unresolved blocker remains; separate explicit production approval obtained.
