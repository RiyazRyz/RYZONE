# Match: Join Current Game HUD

## Purpose
A compact Unity UI binding displays the active roster count and companion-creature count, and exposes a **JOIN CURRENT GAME** button only when a trusted service has verified a friend invitation and the roster still has an open slot.

## Unity setup
1. Add `MatchJoinCurrentGameUI` to an active scene object.
2. Assign the existing `MatchPartyCreatureRoster`.
3. Create a UI Button and assign it to `Join Current Game Button`.
4. Optionally assign the button's child Text to `Join Button Label`.
5. Optionally assign a separate Text element to `Roster Status Label`.
6. Subscribe a trusted match-service adapter to `JoinCurrentGameRequested`. The adapter must revalidate the invitation, player identity, match state and available slot on the server before calling `TryJoinMidMatch`.

## Behaviour
- Displays active player count out of four and current companion-creature count.
- The join button is hidden by default.
- The trusted service calls `SetVerifiedJoinOffer(true)` only after verifying an eligible friend invitation.
- The UI rechecks the local roster's open-slot state before emitting the join request.
- The server must perform the final authoritative validation; this UI is not a security boundary.

## Not implemented by this component
No friend presence lookup, invite transport, online matchmaking, server validation, network player spawn, progress synchronisation, reconnect, host migration, creature prefab creation, or reward handling. It is a local UI adapter only. Unity compilation and Android/iOS testing remain pending.
