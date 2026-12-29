# MYSTERY WORLDS — 4-Player Online Team Invites

Status: design/preparation only. This branch does not enable online play and does not change the production Worker or D1 database.

## Scope

- A team contains at most four players, including its leader.
- The leader can invite accepted RYZONE friends who are currently online and whose presence is visible.
- Invitations are in-game only. No phone numbers, external contact details, or stranger-search invitations.
- A recipient can accept or decline. Acceptance must be revalidated on the server.
- A team becomes Ready only when all four seats are occupied and each member confirms Ready.
- A player can belong to only one active team at a time.
- Either-direction blocks, removed friendships, invisible/offline presence, expired invitations, and full teams prevent an invite or acceptance.
- Invitations expire after five minutes; repeated invite attempts are rate-limited.
- Presence responses must honor `user_presence_settings` and `hide_last_seen`; never infer online state from stale messages.
- Do not expose presence to non-friends. For teen safety, keep invites limited to accepted friends and do not add public stranger invites or direct messaging to this feature.

## Proposed Worker API (must be added to the existing RYZONE Worker)

All routes require the existing Firebase Bearer-token verification. Never trust a client-supplied caller UID.

| Method | Route | Purpose |
|---|---|---|
| POST | `/teams/create` | Create a team; caller becomes leader |
| GET | `/teams/me` | Return caller's active team and safe member summaries |
| POST | `/teams/invites` | Invite one accepted, visible, online friend |
| GET | `/teams/invites/incoming` | List caller's pending invitations |
| POST | `/teams/invites/respond` | Accept or decline an invitation |
| POST | `/teams/ready` | Set caller's Ready state |
| POST | `/teams/leave` | Leave team; safely reassign leader or close team |
| POST | `/teams/heartbeat` | Refresh active-team presence while the game is open |

### Suggested D1 tables

These are proposals only; do not run migrations until compared with the live schema and existing Worker source.

- `game_teams`: team ID, leader UID, status, created/updated timestamps.
- `game_team_members`: team ID, member UID, ready state, joined timestamp; unique active membership per UID.
- `game_team_invites`: invite ID, team ID, sender UID, recipient UID, status, expiry, created timestamp; unique pending invite pair.

Use D1 constraints and atomic conditional writes to enforce a four-member maximum, one active team per player, and one-time invite responses. Do not rely on frontend checks.

## Acceptance and authorization rules

1. Verify Firebase token and derive caller UID from the verified token.
2. Require sender and recipient to be accepted friends.
3. Reject self-invites, either-direction blocks, duplicate pending invites, offline/invisible recipients, full/closed teams, and callers who are not the leader.
4. Re-check all conditions during acceptance; an old invite must not bypass a later block, friendship removal, or team closure.
5. Make accept/decline idempotent and ensure concurrent accepts cannot overfill the team.
6. Return only display name and approved avatar/profile fields. Never return email, phone, token, or private profile fields.
7. Add server-side rate limits and audit events for invite spam and repeated invalid responses.
8. Do not add paid invites, paid team slots, or paid retries.

## Required integration checks

Before changing the existing Worker, retrieve/export the exact currently deployed source and compare it with the source audit. The repository's `worker.js` is only a placeholder and must never be deployed. Preserve all current routes, Firebase verification, CORS, D1 binding `RANDOM_CHAT_DB`, and existing database tables.

Before deployment, test invalid/expired tokens, privacy and presence settings, blocks, friendship removal, duplicate invites, expired invites, simultaneous accepts into the last seat, leader departure, retry/idempotency, and regression of all existing Random Chat/Friends routes.

## Current blocker

The GitHub repository does not contain the deployed Worker source. The available audit notes describe source previously pasted by the project owner, but do not prove deployment parity. No Cloudflare account connection is available in this workflow. Therefore this branch intentionally contains only this implementation contract; no frontend is labelled online-ready, no Worker code is replaced, and no D1 migration is applied.
