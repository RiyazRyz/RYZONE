# MYSTERY WORLDS — Four-Friend Live Video Call

## Goal
Support a private, real-time video and voice call for up to four verified members of the same friends-only game room. The primary presentation is an in-world television/display inside the game, not only floating phone-style video tiles.

## In-game TV experience
- Place a dedicated FRIENDS LIVE TV screen in the Rest & Play Room / shared lounge. Players can walk up and interact to open or minimise it.
- The TV shows a live four-person call layout: up to four participant video tiles in a 2×2 grid, with clear names and camera-off/muted/disconnected indicators.
- Each participant sees the same room call, but can independently minimise the TV, hide remote video, or switch to voice-only.
- TV controls: Join Call, Leave Call, Mic Mute, Camera On/Off, Full Screen / Minimise, and TV Volume.
- The TV must not auto-start a call or camera. It first displays an idle screen; a player must choose Join Call. Each person separately opts in to camera and microphone.
- When no call is active, show a neutral idle screen such as Friends Call — Waiting for friends. Never show another player's camera unless they joined and consented.
- Provide a small optional call-status HUD while the player walks away from the TV; do not force a large overlay over gameplay.
- The real-time media service must composite or provide the four remote video tracks for the TV's RenderTexture/material. A Unity screen script alone cannot create live video.

## Technical architecture
- Unity client: in-world TV interaction, call UI, local permission/consent state, camera/mic controls, WebRTC media tracks, reconnection and audio routing.
- TV surface: a Unity Renderer/RawImage receives a RenderTexture produced by the WebRTC video compositor. The TV controller only displays/hides that texture; it is not a media engine.
- Signalling service: authenticated room-scoped offer/answer and ICE exchange; validate room membership and call invitations on every operation.
- SFU media relay: use an SFU for four-way calls and TURN for restrictive networks.
- Use encrypted WebRTC transport (DTLS-SRTP), short-lived room tokens, rate limits and server-side participant caps.
- Use adaptive bitrate and pause remote video when hidden or bandwidth is constrained, while keeping voice available.
- Do not store or record calls by default.

## Privacy and safety
- Camera and microphone are OFF by default and require separate, explicit user actions and OS permissions.
- Display persistent camera/microphone indicators and a clear leave control.
- Friends-only calls; no stranger discovery or unsolicited calls. Provide block/report and invite controls.
- Apply age-appropriate account protections and applicable guardian/parental controls.
- Never log raw audio/video. Provide voice-only mode and an option to hide all video tiles.

## Acceptance tests
1. Four authenticated friends can join the same private call; a fifth is rejected by the server.
2. The in-world TV displays all opted-in live participant tiles and status indicators.
3. No camera/mic track starts before the relevant player action and OS permission.
4. Camera-off and mic-muted states propagate to every participant.
5. Denied camera permission does not block voice-only use.
6. A blocked or removed room member cannot join, even with an old invite/token.
7. Hiding/minimising the TV does not silently reactivate camera/mic.
8. Android and iOS tests cover low bandwidth, battery, audio echo and device routing.
9. No media is recorded or persisted.

## Implementation status
- The in-world TV requirement is part of this specification.
- FourFriendVideoCallPolicy.cs is a local consent/participant-limit scaffold, not a media engine.
- Real video/voice transport, signalling, SFU/TURN deployment, room-token validation, TV UI interaction, video compositor, Unity compilation and physical-device tests remain required before this can be called a working live call.