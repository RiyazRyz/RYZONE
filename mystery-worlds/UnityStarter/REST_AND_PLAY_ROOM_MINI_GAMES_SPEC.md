# MYSTERY WORLDS — REST & PLAY ROOM SPEC

## Purpose
An optional social recreation room inside MYSTERY WORLDS. It is separate from the main mystery level path and never blocks level progression.

## Room capacity and entry
- One room supports 1–4 players.
- Players may enter solo, with two, three, or four players.
- A room leader can invite accepted in-game friends and choose a mini-game.
- Each player must explicitly accept an invite and choose Ready before a multiplayer round starts.
- If a player leaves, the round handles the departure gracefully; do not strand the remaining players or silently charge/reward anyone.
- Provide clear room status: Waiting, Ready, Playing, Results.

## Initial mini-games

### 1. Light Maze
Players guide a beam through mirrors, lenses, and gates to reach a target.
- Solo: solve a compact maze.
- Multiplayer: players take turns rotating different mirrors, or cooperate on separate controls.
- Scoring: completion, optional time bonus, and hint usage; avoid punishing accessibility options.

### 2. Escape Room
Players explore a small realistic 3D room and solve connected clues.
- Solo: all clues are available to one player.
- Multiplayer: clue information is distributed so players can communicate and combine findings.
- Every puzzle must have a fair clue path and be solvable without external purchases.

### 3. Mystery Box Challenge
Each player receives a different clue fragment. The group discusses and combines the fragments to identify the correct solution.
- Supports 1–4 players; solo mode provides all clue fragments to the solo player.
- Randomized but validated puzzle sets; no impossible combinations.

## Shared room systems
- A common realistic 3D lounge with seats, a mini-game selection display, clear exits, and optional ambient audio.
- Optional Ads TV in a separate corner. Ads are clearly marked, user-initiated or otherwise non-disruptive, and never cover gameplay or grant competitive advantages.
- Original visual/audio assets only; avoid copying recognizable games, characters, music, or branding.
- Mobile-first UI with large touch targets, readable prompts, subtitles/text alternatives for audio clues, and adjustable timing where practical.

## Coin reward rules
- Coins are in-game virtual rewards only; no cash-out, wagering, betting, or entry fee.
- Never require players to stake or risk existing coins to join.
- Reward amounts are configured server-side, displayed before the round, and granted only after server-validated completion.
- In a cooperative round, eligible participants receive the same published team reward.
- In a competitive round, show the reward rules before play; do not take coins from losing players.
- Add daily reward caps, repeat-completion cooldowns, server-side validation, and abuse monitoring to reduce farming.
- Disconnects, server errors, or abandoned rounds must not cause coin deductions. Results should be idempotent so reconnects cannot duplicate rewards.
- Do not promise a specific coin amount until balancing and backend validation are implemented.

## Safety, privacy, and moderation
- No public voice or text channel is required for the first version. If communication is later added, provide mute, block, report, and age-appropriate controls.
- Friend invitations are private and require acceptance.
- Do not expose personal contact details.
- Keep player conduct respectful; provide a leave-room control.

## Technical implementation stages
1. Build room and mini-game design specs.
2. Create local single-device prototypes for Light Maze, Escape Room, and Mystery Box.
3. Add room UI and 1–4 player session flow.
4. Connect authenticated multiplayer session state and server-authoritative coin rewards.
5. Add abuse controls, reconnect handling, accessibility checks, and mobile performance testing.
6. Add optional Ads TV integration only after the room works without ads.

## Current status and limitations
This document is a design/implementation specification only. It does not create playable mini-games, online multiplayer, coin rewards, ad playback, Unity scenes, or an Android/iOS build. Those require separate code, backend integration, Unity compilation, and device testing.
