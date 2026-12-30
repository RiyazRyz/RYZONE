# MYSTERY WORLDS — Four-Friend Live Video Call

## Goal
Support a private real-time video/voice call for up to four verified friends who are playing from different places. In the Rest & Play Room, the call is shown on four separate physical TV screens, not as a single combined screen or floating phone-style tiles.

## Four-TV Rest Room experience
- Place exactly four separate TV screens in the Rest & Play Room.
- A Video Call option lets a player request/join the private friends call.
- Each person must explicitly accept/join. Only participants who accept and enable their camera appear on a TV.
- Each accepted participant gets one individual TV slot; each TV shows that person's own live camera feed. Empty slots remain on an idle/waiting screen.
- If a participant declines, does not join, turns their camera off, or leaves, their TV returns to the idle screen. Never show a camera feed without that person's consent.
- Up to four accepted participants can appear at once. A fifth participant is rejected by the server.
- Provide per-person name/status, camera-off/muted/disconnected indicators and clear Leave Call, Mic Mute and Camera On/Off controls.
- Camera and microphone are separate opt-ins. Both are OFF by default and require OS permission.
- The player can minimise the call or leave it; minimising must not silently switch the camera or microphone on.
- Optional small call-status HUD may remain while walking away from the TVs; no forced gameplay overlay.

## Technical architecture
- Unity client: four TV screen Renderers, interaction/control UI, consent and OS permission flow, WebRTC tracks and audio routing.
- FourFriendsTVWallDisplay.cs maps up to four already-authorised live textures to four separate TV Renderers. It is display-only and does not capture, transmit, receive or authenticate media.
- FourFriendVideoCallPolicy.cs is a local consent/participant-limit scaffold; a trusted authenticated adapter must enforce the same rules on the server.
- Signalling service: authenticated room-scoped offer/answer and ICE exchange; validate friend relationship, room membership and each call acceptance.
- SFU media relay for four-way calls and TURN for restrictive networks; encrypted WebRTC transport (DTLS-SRTP), short-lived room tokens, rate limits and server-side participant caps.
- Use adaptive bitrate and pause remote video when hidden or bandwidth is constrained, while keeping voice available.
- Do not store or record calls by default.

## Privacy and safety
- Camera and microphone are OFF by default and require separate explicit user actions and OS permissions.
- Display persistent camera/microphone indicators and a clear leave control.
- Friends-only calls; no stranger discovery or unsolicited calls. Provide block/report and invite controls.
- Apply age-appropriate account protections and applicable guardian/parental controls.
- Never log raw audio/video. Provide voice-only mode and an option to hide video.

## Acceptance tests
1. Four authenticated friends in different locations can accept and join the same private call; a fifth is rejected by the server.
2. Each accepted camera feed appears on its own separate TV; no combined 2×2 TV is used.
3. Declined, absent, camera-off or departed participants do not appear on a TV; the slot shows the idle screen.
4. No camera/mic track starts before the relevant player's action and OS permission.
5. Camera-off and mic-muted states propagate to every participant.
6. Denied camera permission does not block voice-only use.
7. A blocked or removed friend cannot join, even with an old invite/token.
8. Hiding/minimising the TV does not silently reactivate camera/mic.
9. Android and iOS tests cover low bandwidth, battery, audio echo and device routing.
10. No media is recorded or persisted.

## Implementation status
- Four separate TV slots are specified.
- FourFriendsTVWallDisplay.cs is a Unity display-only scaffold. Assign four TV screen Renderers in the Inspector and feed each slot an already-authorised video texture from a future WebRTC adapter.
- FourFriendVideoCallPolicy.cs is a local consent/participant-limit scaffold, not a media engine.
- Real video/voice transport, signalling, SFU/TURN deployment, room-token and friend validation, consent UI, audio routing, idle-screen artwork, Unity compilation and physical-device tests remain required before this can be called a working live call.
