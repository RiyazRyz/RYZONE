# MYSTERY WORLDS — Four-Player Lobby Invitation & Ready Backend Contract

Status: implementation contract only. This document does not create or deploy a server, database migration, realtime transport, or Unity integration.

## Goal
A private match lobby displays four stable player cards. The leader may invite eligible friends into empty slots. Each connected player controls only their own Ready state. The leader can start only after every occupied slot is connected and Ready. The trusted service, not the client, decides every authoritative transition.

## Lobby states
- `OPEN`: leader may invite eligible friends; players may join or leave.
- `STARTING`: server has atomically locked the roster after validating all readiness conditions.
- `IN_GAME`: no new lobby invitations or slot changes.
- `CLOSED`: match cancelled or completed.

Each lobby has a server-generated opaque identifier. Never treat a guessed room ID as authorization.

## Required records
- `game_lobbies`: lobby_id, leader_player_id, state, capacity (fixed at 4), revision, created_at, expires_at.
- `game_lobby_members`: lobby_id, player_id, slot_index (0–3), member_state, ready, joined_at, last_seen_at.
- `game_lobby_invites`: invite_id, lobby_id, inviter_player_id, invitee_player_id, status, created_at, expires_at, responded_at.
- Enforce unique active membership per player and unique occupied slot per lobby. Enforce one pending invite per lobby/invitee pair. Use foreign keys where supported and indexes for lobby/state, invitee/status/expiry, and player membership lookups.

## API contract
All routes require a verified identity token. Derive player identity from the verified token; never trust a client-supplied player ID for authorization. Validate request size and rate-limit invite creation and responses.

1. `POST /game/lobbies` — create an OPEN lobby; creator becomes leader and occupies one slot, initially Not Ready.
2. `GET /game/lobbies/:id` — return only the roster and safe lobby state to current members and eligible invited friends.
3. `POST /game/lobbies/:id/invites` — leader/member invites an eligible friend to an empty slot. Server checks friendship, blocks, invite limits, lobby state, capacity and expiry. Create a pending invite; do not reserve a slot indefinitely.
4. `GET /game/invites` — list the authenticated player's unexpired pending invites.
5. `POST /game/invites/:inviteId/respond` — accept or decline. Acceptance rechecks friendship/block status, lobby OPEN state and capacity inside one transaction; atomically allocate one free slot. Decline changes only invite status.
6. `POST /game/lobbies/:id/ready` — authenticated member updates only their own Ready state. Joining/reconnecting starts Not Ready.
7. `POST /game/lobbies/:id/start` — leader-only. In one transaction verify lobby OPEN, leader still present, at least one member, all occupied members connected and Ready, no duplicate player/slot, then set STARTING and increment revision. Reject otherwise with a stable reason code.
8. `POST /game/lobbies/:id/leave` — member leaves; clear their ready state and slot. If leader leaves, server elects a remaining member deterministically or closes lobby; never let client choose its own leader.
9. `POST /game/lobbies/:id/heartbeat` — update presence for the authenticated member. Use a server-defined grace period before marking OFFLINE.

## Realtime events
Deliver authenticated, lobby-scoped events: `invite.created`, `invite.updated`, `member.joined`, `member.ready_changed`, `member.presence_changed`, `member.left`, `leader.changed`, `lobby.starting`, `lobby.closed`. Every event carries lobby_id and monotonically increasing revision. Clients discard stale revisions and refresh the snapshot after gaps. Do not broadcast private invite data to non-members.

## Invariants and failure handling
- Capacity is exactly four; slot allocation is atomic under concurrent accepts.
- The four lobby cards always render: occupied slots show profile/avatar, display name, presence and Ready state; empty slots show Invite.
- Only the signed-in member can change their own Ready state; only the server changes membership, presence, leader and lobby state.
- Start is impossible if any occupied member is offline or Not Ready. The leader's Start control remains disabled until server state confirms eligibility.
- A reconnect restores the same player identity and slot, but sets Ready false until that player confirms again.
- Expired, declined, duplicated, blocked, stale, or already-used invitations cannot join a lobby.
- Use idempotency keys for create/invite/respond/start/leave mutations. Repeated requests must not duplicate members or start a match twice.
- Do not expose tokens, private profile fields, friend lists, or lobby details to unauthorized users.
- Keep the current local Unity roster as a UI prototype only until the API and realtime service are implemented and tested.

## Acceptance tests before production
1. One through four players appear in the correct slots; empty slots remain visible.
2. Invite accept joins exactly once; decline and expiry do not occupy a slot.
3. Two simultaneous accepts for the last slot result in exactly one success.
4. A member cannot set another player's Ready state.
5. Leader cannot start with any occupied player Not Ready or Offline.
6. Non-leader cannot start; duplicate start requests produce one transition.
7. Leader disconnect/leave follows server election/close policy.
8. Reconnect restores the same identity, slot and Not Ready state.
9. Blocked/non-friend/unauthenticated users cannot inspect or join a private lobby.
10. Unity compile, realtime integration, multi-device tests and server security review pass before marking this feature complete.

## Current limitation
Repository inspection found a local lobby UI and invite-panel bridge, plus specifications explicitly stating that live matchmaking, friend presence, invite notification, atomic server slot allocation, reconnect and progress synchronization are not implemented. This contract is the next implementation blueprint, not evidence that those services exist.
