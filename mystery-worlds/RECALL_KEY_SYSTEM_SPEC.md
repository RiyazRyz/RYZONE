# MYSTERY WORLDS — Recall Key System Specification

## Purpose
Allow a team to bring back one eliminated teammate through a deliberate, limited-use team resource. Until a valid recall completes, an eliminated player remains spectator-only.

## Agreed player-facing rules
- Team sizes remain 1–4 players.
- Recall is a team feature for a three-player team. A team must have three registered members in the match before a Recall Key can be earned or used.
- One Recall Key can recall one eliminated teammate once. The same key cannot be reused.
- The eliminated teammate cannot move, attack, use powers, collect items or affect the match while waiting. They may only spectate active teammates.
- A successful recall returns the teammate with one life, not a full set of lives.
- A recall must not be possible after the team round has ended, after the match authority has closed the round, or if the selected player is already active.
- The match/game service must be authoritative for team membership, elimination state, key ownership/consumption and recall completion. A local client must not be able to grant itself a key or revive a player.

## Recall Key acquisition routes
1. **Boss route:** The team visits the existing Boss character and completes the Boss's defined challenge/request. The Boss grants one Recall Key as the reward. The exact dialogue, challenge and reward conditions must use the already-agreed Boss character design; do not invent a replacement Boss identity.
2. **Purchase Home route:** If the Boss route is unavailable, the team may visit the existing shared Purchase Home / Sponsor Hall and obtain a Recall Key there. The exact currency, price, availability limits and purchase approval flow are intentionally unspecified until the game economy and guardian/platform requirements are defined. Do not add a forced ad or make a real-money purchase mandatory.

## Recall interaction flow
1. The eliminated teammate remains in spectator mode.
2. An active teammate with the team's valid unused Recall Key opens the team recall interaction.
3. The team selects the eliminated teammate to recall.
4. The authoritative game service checks: three-player team eligibility, round still active, target is a member of this team and eliminated, key is valid and unused, and no recall is already processing.
5. On success, the service atomically consumes the key and restores the selected teammate with one life at a safe team-approved respawn point.
6. The recalled player exits spectator-only mode and may play again. All other eliminated players remain spectators.
7. On failure, the key is not consumed and the UI explains the reason.

## Safety, fairness and technical requirements
- Never allow duplicate, concurrent or replayed recall requests to consume one key more than once.
- Never recall into an unsafe location, inside an obstacle, or directly into an active hazard.
- Do not grant temporary invulnerability or other combat advantage unless separately balanced and approved.
- Keep an auditable match event for key acquisition, use, player recalled and failure reason.
- If connectivity is lost during recall, the server's final state is authoritative; clients must reconcile rather than guessing.
- Keep spectator camera behaviour active until the authoritative recall-success event is received.

## Current implementation status
This document records the agreed design only. The current Level 1 Unity prototype has local elimination and spectator-camera code, but no production Boss reward integration, Purchase Home inventory integration, server-authoritative Recall Key inventory, safe respawn service, or networked recall flow. Do not mark recall as implemented until those pieces are added and tested.
