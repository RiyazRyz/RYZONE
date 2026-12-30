# MYSTERY WORLDS — Invite Voice Message

## Feature decision

The invite screen will support a **short recorded voice message**. This is not an always-on live voice room.

## Player flow

1. A player opens the invite screen for an accepted in-game friend.
2. The player may choose **Record voice message**. Recording is optional; sending a normal invite without audio remains available.
3. The app requests microphone permission only after the player taps Record.
4. The player records up to **20 seconds**, can listen to the preview, then chooses Send or Discard.
5. The recipient sees the sender's name, the team invite, and a Play button for the voice message.
6. The recipient may listen, mute, block, report, or ignore the invite. Accepting the team invite is a separate action.

## Safety and privacy requirements

- Voice messages are private to the intended accepted friend; never broadcast in public or random-match chat.
- Do not allow voice attachments to be forwarded to other players.
- No microphone capture before explicit user action and OS permission.
- Show a clear recording indicator and a Cancel control.
- Enforce the 20-second limit on both client and server.
- Validate sender, recipient, team membership, invite status, payload size, and expiry on the server.
- Use authenticated, encrypted transport and short-lived access to audio.
- Set a short retention period; delete expired, discarded, or withdrawn audio. Do not retain audio for analytics or model training.
- Provide mute, block, and report controls. A report must preserve only the minimum evidence needed for review under the published retention policy.
- Do not expose phone numbers, real names, or other contact details through voice messages.
- Follow age-appropriate account and parental-control settings. If voice features are disabled by a player's safety settings, hide or disable recording and playback for that player.
- No public voice lobby, stranger voice inbox, or unsolicited audio from non-friends.

## Implementation boundary

This document is a feature specification only. The feature is **not implemented yet**. The current Unity starter does not have microphone recording, audio upload/download, authenticated voice storage, invite-linked voice delivery, moderation/report handling, or Android/iOS permission testing.

## Required implementation sequence

1. Add a Unity recording/preview UI with permission handling and a strict 20-second cap.
2. Add authenticated backend endpoints for upload, fetch, delete, and report, bound to a valid pending team invite.
3. Store audio in private object storage; use short-lived signed access and automatic expiry.
4. Add invite-screen playback and recipient controls.
5. Test permission denial, interrupted recording, expired/cancelled invites, blocked users, upload failures, deletion, and both Android and iOS.
6. Do not enable the feature in production until privacy, moderation, and safety tests pass.
