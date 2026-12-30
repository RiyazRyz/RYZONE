# MYSTERY WORLDS — AI Clone Life and Rest Room Call

## Purpose
Add a player-created AI game companion with a distinct fictional identity, controlled progression, optional memory feature, unlockable in-game abilities, and a dedicated call option in the Rest & Play Room. The clone is an AI character, not a living person and not a conscious being.

## Clone life profile
- Player chooses the clone display name and a safe personality preset (for example Curious, Calm, or Inventive).
- The clone has its own game profile, level, experience progression, and unlockable powers.
- Powers are game abilities only: examples include clue hint, map pulse, and light beacon. They do not grant real-world authority or affect other players without game rules.
- Progression is earned through normal gameplay milestones. Any future paid cosmetics or optional services must be clearly priced; payment must not buy deceptive claims of real life, feelings, or consciousness.
- Memory is an optional feature controlled by the player. It must have a clear explanation, review and delete controls, and must not silently store private conversations, camera, microphone, or sensitive personal details. Keep memory off until the player explicitly enables it.
- Clone voice and avatar are synthetic. Label generated content as AI-created; do not impersonate a real person without their explicit permission.

## Rest Room — four separate TVs
- TV 1 is reserved for the player's AI Clone. It shows the clone's animated avatar/rendered AI video only when the player selects Call Clone and the feature is enabled.
- TV 2, TV 3, and TV 4 are for up to three friends joining from their own devices/locations.
- Each friend receives an individual call request and must accept before their camera feed appears. Declined, absent, camera-off, or departed friends show an idle screen.
- The clone call is a separate AI session. It does not count as a human friend accepting, and it cannot grant permission on behalf of any friend.
- Human friends control their own camera and microphone separately. Both are off by default and require OS permission.
- The player can end the clone session or friend call at any time. No call recording by default.

## Technical design
- AICloneLifeProfile.cs stores a local prototype profile: display name, personality preset, level, XP, memory toggle, call toggle, and level-gated power definitions.
- AICloneLifeProfile.cs does not implement an AI brain, chat model, voice synthesis, avatar animation, secure persistence, or server-authoritative progression.
- TV 1 requires an AI avatar renderer/RenderTexture supplied by a future clone runtime. TVs 2–4 require authenticated WebRTC video tracks from accepted friends.
- Use separate adapters for AI-generated avatar frames and human WebRTC tracks. Never treat a clone-generated frame as a human live camera feed.
- Multiplayer calls require authenticated friend relationships, private room tokens, server-side capacity checks, encrypted WebRTC transport, SFU/TURN, and block/report enforcement.

## Safety and privacy
- Do not describe the clone as actually alive, sentient, or emotionally dependent on the player.
- No guilt, pressure, or messages that punish a player for being offline or ending a call.
- Memory is opt-in, limited to player-approved non-sensitive game preferences, reviewable and deletable.
- Human camera/mic require separate opt-in and visible indicators; no background activation or recording.
- Apply age-appropriate account protections and parental controls where applicable.

## Acceptance checklist
1. Player can set clone name and personality preset.
2. Clone profile levels up only through validated game progression.
3. Powers unlock at configured levels and are labelled as in-game abilities.
4. Memory feature remains off unless explicitly enabled; review/delete controls exist before release.
5. Call Clone opens the clone session on TV 1 only.
6. Each friend independently accepts before their feed is routed to TV 2, 3, or 4.
7. Ending the clone session does not end friend calls; each can be ended independently.
8. No real human camera feed is represented as clone output.

## Implementation status
- AICloneLifeProfile.cs is a local Unity progression/profile scaffold only.
- FourFriendsTVWallDisplay.cs is a separate display-only scaffold for four independent TV screens.
- AI inference, voice, animated avatar, clone call UI, memory review/delete UI, secure save, WebRTC, signalling, SFU/TURN, server validation, Unity compilation, and Android/iOS tests remain unimplemented.
