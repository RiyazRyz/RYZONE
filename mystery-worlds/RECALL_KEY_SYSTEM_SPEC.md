# MYSTERY WORLDS — Recall Key System Specification

## Purpose
Allow a team to bring back one eliminated teammate through a deliberate, limited-use team resource. Until a valid recall completes, an eliminated player remains spectator-only.

## Agreed player-facing rules
- Team sizes remain 1–4 players.
- Recall is a team feature for a three-player team. A team must have three registered members in the match before either recall route can be used.
- One Recall Key can recall one eliminated teammate once. The same key cannot be reused.
- The eliminated teammate cannot move, attack, use powers, collect items or affect the match while waiting. They may only spectate active teammates and use the spectator recall-consent interface.
- A successful recall returns the teammate with one life, not a full set of lives.
- An alternative life-transfer recall is available when the team has no usable Recall Key: one active teammate may voluntarily give one life to recall one eliminated teammate.
- Before a life transfer, the donor must have at least two remaining lives. After donating one, the donor therefore retains at least one life; the recalled teammate returns with one life.
- Both donor and recipient must explicitly consent. The recipient may consent through the spectator interface. No transfer may occur from silence, a default selection or an unconfirmed action.
- Each recipient may be recalled by life transfer only once per round. A Recall Key recall does not consume a donor life.
- A recall must not be possible after the team round has ended, after the match authority has closed the round, or if the selected player is already active.
- The match/game service must be authoritative for team membership, elimination state, lives, key ownership/consumption and recall completion. A local client must not be able to grant itself a key, donate lives or revive a player.

## Recall Key acquisition routes
1. **Boss route:** The team visits the existing Boss character and completes the Boss's defined challenge/request. The Boss grants one Recall Key as the reward. The exact dialogue, challenge and reward conditions must use the already-agreed Boss character design; do not invent a replacement Boss identity.
2. **Purchase Home route:** If the Boss route is unavailable, the team may visit the existing shared Purchase Home / Sponsor Hall and obtain a Recall Key there. The exact currency, price, availability limits and purchase approval flow are intentionally unspecified until the game economy and guardian/platform requirements are defined. Do not add a forced ad or make a real-money purchase mandatory.

## Recall interaction flow
1. The eliminated teammate remains in spectator mode.
2. The team chooses an available route: use a valid unused Recall Key, or request a life-transfer recall if no usable key is available.
3. For a key recall, an active teammate starts the recall and selects an eliminated teammate.
4. For a life-transfer recall, an active donor with at least two lives selects an eliminated teammate. Both players review and explicitly confirm the transfer.
5. The authoritative game service checks: three-player team eligibility, round still active, target is a member of this team and eliminated, donor is active and has at least two lives (life-transfer route), both consents are valid (life-transfer route), recipient has not already received a life-transfer recall this round, and no recall is already processing.
6. On success, the service atomically consumes the key or deducts exactly one donor life, then restores the selected teammate with one life at a safe team-approved respawn point.
7. The recalled player exits spectator-only mode and may play again. All other eliminated players remain spectators.
8. On failure or cancellation, no key or life is consumed and the UI explains the reason.

## Safety, fairness and technical requirements
- Never allow duplicate, concurrent or replayed recall requests to consume a key or donor life more than once.
- A life-transfer operation must be atomic: either the donor loses exactly one life and the recipient is recalled with one life, or neither change happens.
- Never allow a donor with fewer than two lives to donate.
- Never recall into an unsafe location, inside an obstacle, or directly into an active hazard.
- Do not grant temporary invulnerability or other combat advantage unless separately balanced and approved.
- Keep an auditable match event for key acquisition, key use, life donation, player recalled and failure reason.
- If connectivity is lost during recall, the server's final state is authoritative; clients must reconcile rather than guessing.
- Keep spectator camera behaviour active until the authoritative recall-success event is received.

## Current implementation status
This document records the agreed design only. The current Level 1 Unity prototype has local elimination and spectator-camera code, but no production Boss reward integration, Purchase Home inventory integration, server-authoritative Recall Key inventory, life-transfer transaction, safe respawn service, or networked recall flow. Do not mark recall as implemented until those pieces are added and tested.
