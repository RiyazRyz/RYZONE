# RIYZONE — Social call race/lease local verification

Status: local SQLite checks only. This is not Cloudflare D1 staging evidence and does not authorize deployment.

## Checks completed

Executed the migration trigger logic and representative Worker SQL statements against an in-memory SQLite database using the base `game_call_invites` schema.

| Check | Result |
|---|---|
| Migration column/index/trigger SQL parses and installs | PASS |
| Second active pending call sharing either participant is rejected | PASS |
| Expired pending invitation does not block a new invitation | PASS |
| Active accepted lease blocks a second call, including caller/recipient role crossover | PASS |
| Expired accepted lease does not block a new call | PASS |
| Accept update initializes `last_activity_at` and `lease_expires_at` | PASS |
| Authenticated participant heartbeat renews a valid lease | PASS |
| Non-participant heartbeat updates zero rows | PASS |
| Heartbeat after lease expiry updates zero rows | PASS |
| Participant end update transitions accepted call to ended | PASS |

## Scope and limitations

- Tests used local SQLite in memory, not Cloudflare D1.
- No real concurrent HTTP requests were sent; the race guarantee still needs concurrent staging requests.
- No deployed Worker source was available for integration review or deployment.
- No staging database was identified or modified.
- The 90-second lease and 30-second heartbeat remain staging proposals.
- Audio/video transport, WebRTC, camera/microphone permissions, and group calls are not implemented by these checks.

## Required next gate

Run the full S1–S10 suite in `SOCIAL_CALL_RACE_LEASE_STAGING_TEST_RUNBOOK.md` against a disposable D1 staging database and a staging Worker built from the exact deployed source. Do not proceed to production until all tests pass and production approval is explicit.
