# MYSTERY WORLDS — FIRST REST & PLAY MINI-GAME RELEASE

## Release priority
The first playable Rest & Play release focuses on these three games:
1. Light Maze
2. Escape Room
3. Mystery Box Challenge

Strategy Table, Hover Racing, and Rhythm Challenge remain in the six-game roadmap and are not removed.

## Shared room requirements
- A Rest & Play room supports 1–4 players.
- Solo, 2-player, 3-player, and 4-player sessions are supported.
- A host selects one of the first three games; each participant accepts the invite and marks Ready.
- A player can leave safely. No existing coins are staked or deducted.
- The room is optional and never blocks main MYSTERY WORLDS progression.
- The environment should use realistic cinematic 3D art, not cartoon styling.

## Game 1 — Light Maze
### Core loop
1. Show a small chamber with a light source, rotatable mirrors, lenses, and a receiver.
2. Players rotate or reposition assigned mirrors to guide the beam to the receiver.
3. The receiver lights up when the beam path is correct.
4. Display completion and the published virtual-coin reward.
### Player modes
- Solo: one player controls all puzzle pieces.
- 2–4 players: distribute mirror controls; players coordinate to complete one shared route.
### Acceptance checks
- Touch and mouse controls work.
- Reset and hint controls are available.
- Puzzle is solvable from its visible clues.
- Completion cannot be triggered by a client-only fake result in the eventual online version.

## Game 2 — Escape Room
### Core loop
1. Players enter a compact realistic 3D room.
2. They inspect objects and collect clue notes.
3. Clues reveal a logical sequence to unlock the exit.
4. The exit opens only after the validated solution is entered.
### Player modes
- Solo: all clues are available to the player.
- 2–4 players: distribute clue information among players, so they must share observations.
### Acceptance checks
- Every clue has a clear interaction prompt and text alternative.
- The puzzle has a fair, complete solution path.
- Reset/replay is available.
- No paid item is required to solve it.

## Game 3 — Mystery Box Challenge
### Core loop
1. A sealed original-design box appears in the room.
2. Each participant receives a different clue fragment.
3. Players share their clues and combine them to infer the correct solution.
4. The group submits one answer; the box opens only if the combined answer is correct.
5. Show the result and the published virtual-coin reward.
### Player modes
- 1 player: the solo player receives all clue fragments.
- 2 players: split clue fragments between both players.
- 3 players: split the fragments across three players.
- 4 players: each player receives a distinct clue.
### Fairness rules
- No player is randomly excluded from receiving a clue.
- Clues must be complementary, not contradictory.
- Provide a text-based clue view for accessibility.
- Validate each puzzle set before it is offered.
- A player leaving must not permanently block the remaining players; allow a fair reassign/rejoin flow.

## Virtual coin rules
- Coins are in-game virtual rewards only.
- No entry fee, wager, betting, or staking existing coins.
- Display the reward rules before the round.
- Cooperative wins grant the same published reward to eligible participants.
- No coin deduction for losing, leaving, disconnecting, or server errors.
- Final coin amounts and awards must be server-authoritative, capped, cooldown-protected, and duplicate-proof.
- Do not show a live reward claim until backend validation and grant processing exist.

## Ads TV
- Keep Ads TV in a separate lounge corner.
- Ads are clearly labelled and optional/non-disruptive.
- Never interrupt an active puzzle, cover clues, or provide a competitive advantage.
- The games must remain fully playable when ads are unavailable.

## Build sequence
1. Create and test local single-device puzzle logic for Light Maze, Escape Room, and Mystery Box.
2. Add the 1–4 player room interface and ready/invite flow.
3. Connect authenticated multiplayer state and server-validated coin rewards.
4. Add reconnect, leave/rejoin, accessibility, and abuse protections.
5. Integrate optional Ads TV after gameplay is stable.
6. Add Strategy Table, Hover Racing, and Rhythm Challenge in later releases.

## Status
This is an implementation-ready design and acceptance plan, not a completed playable build. It does not yet create Unity scenes, final 3D assets, working online multiplayer, coin transactions, ad playback, or a compiled Android/iOS game. Unity compilation and device testing are still required.
