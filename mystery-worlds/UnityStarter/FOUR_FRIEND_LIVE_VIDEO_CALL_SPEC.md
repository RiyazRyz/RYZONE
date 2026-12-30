# MYSTERY WORLDS — Four-Friend Live Video Call

## Goal
Support a private, real-time video and voice call for up to four verified members of the same friends-only game room, while they continue playing. This is a production feature specification, not a claim that live calling is already connected.

## Player experience
- A player opens the in-game Call panel and explicitly chooses **Join call**.
- Camera and microphone start OFF. Each permission is requested only after the player taps its matching control.
- Show up to four live participant tiles, including the local preview, with compact and hideable layouts.
- Controls: Camera, Microphone, Minimise/Expand, Leave call. Show a clear camera/mic active indicator.
- If camera permission is denied, voice-only remains available. If microphone permission is denied, the player can still watch the call.
- Reconnecting, poor network, muted, camera-off and disconnected states must be visible.
- Call audio should duck game music/effects where appropriate; provide an in-game volume control.

## Room and identity rules
- Maximum four participants, all authenticated and verified as members of the same private friends room.
- No public/random-match auto-join, no silent invitation acceptance, no remote activation of a device camera or microphone.
- A player must actively accept the call invite and can leave at any time.
- Blocked users cannot call or join each other's call. Recheck membership and block status on the server at join time.
- Do not expose a participant's phone number, email, or other private account details in the call UI.

## Technical architecture
- Unity client: call UI, local permission/consent state, camera/mic controls, WebRTC media tracks, reconnection and audio routing.
- Signalling service: authenticated room-scoped offer/answer and ICE exchange; validate room membership and call invitations on every operation.
- SFU media relay: use an SFU for four-way calls rather than relying on every phone to upload three independent high-bitrate streams. Deploy TURN for restrictive networks.
- Use encrypted WebRTC transport (DTLS-SRTP), short-lived room tokens, rate limits and server-side participant caps.
- Select conservative mobile defaults (e.g. low-resolution thumbnails and adaptive bitrate); pause remote video when the call panel is hidden or bandwidth is constrained, while keeping voice available.
- Do not store or record calls by default. No screenshots/recording feature in this milestone.

## Privacy and safety
- Camera and microphone are OFF by default and require separate, explicit user actions and OS permissions.
- Display persistent camera/microphone indicators and a clear leave control.
- Friends-only calls; no stranger discovery or unsolicited calls. Provide block/report and invite controls.
- Apply age-appropriate account protections and applicable guardian/parental controls. Do not permit an adult account to bypass a younger player's safety settings.
- Obtain required consent before transmitting any media; document retention and deletion rules if any diagnostics are collected. Never log raw audio/video.
- Provide a voice-only mode and an option to hide all video tiles.

## Acceptance tests before release
1. Four authenticated friends can join the same private call; a fifth is rejected by the server.
2. No camera/mic track starts before the relevant player action and OS permission.
3. Camera-off and mic-muted states propagate to every participant.
4. Denied camera permission does not block voice-only use; denied mic permission does not start audio capture.
5. A blocked or removed room member cannot join, even with an old invite/token.
6. Network loss, app backgrounding, screen lock and reconnect do not silently reactivate camera/mic.
7. Android and iOS tests cover low bandwidth, thermal/battery load, audio echo, Bluetooth routing and safe-area layout.
8. No media is recorded or persisted.

## Implementation status
- This specification is committed as the implementation target.
- A Unity policy/controller scaffold may manage local opt-in state and the four-person limit, but it is not a media engine.
- Real video/voice transport, signalling, SFU/TURN deployment, room-token validation, UI wiring, Unity compilation and physical-device tests remain required before this can be called a working live call.
