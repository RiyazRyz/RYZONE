# In-Level Friend Social Panel UI Setup

Status: Unity UI adapter source only. It is not wired into a scene and has not been compiled or device-tested.

## Required components

Add these components to an in-level social controller object:

- `FourFriendVideoCallPolicy`
- `InLevelFriendSocialActions`
- `InLevelFriendSocialPanelUI`

The panel UI finds the first two on the same object if their Inspector fields are left empty.

## Unity UI references

Create a Canvas panel and assign these Unity UI Button references in the Inspector:

- VIDEO CALL
- ACCEPT CALL
- DECLINE CALL
- CAMERA ON/OFF
- MICROPHONE ON/OFF
- END CALL
- ACCEPT GIFT
- DECLINE GIFT

Assign three Unity UI Text fields for status, camera state, and microphone state. The panel script binds the buttons automatically. It does not create the Canvas or buttons at runtime.

## Friend picker integration

After the authenticated friend picker verifies the selected friend, call:

`SetSelectedVerifiedFriend(authenticatedFriendUserId)`

Do not pass a display name or a user ID supplied by an untrusted client. The backend must independently verify friendship and block status before sending the invitation.

## Backend adapter responsibilities

- Send and receive authenticated call invitations.
- Call `ReceiveVerifiedIncomingCall(callId)` only after validating the invitation.
- Call `JoinOutgoingCallAfterServerAcceptance(callId)` only after the recipient accepted and the secure call room is authorised.
- Call `ResolveOutgoingCallInvite(false)` for declined, expired, or failed invitations.
- Call `ReceiveVerifiedGift(giftId)` only after checking that the gift belongs to the signed-in recipient.
- Process `GiftClaimRequested` on the server and call `ConfirmGiftActivatedByServer(expiresAtUtc)` only after the entitlement is committed.
- Request camera/microphone OS permission only after the player explicitly enables that device. The current policy component only records opt-in state; it does not access devices.

## Important limits

This UI adapter does not create a friend picker, video-call transport, camera preview, microphone capture, coin wallet, gift ledger, billing flow, or membership entitlement. It cannot activate a six-month membership locally. Do not show a call as connected or a gift as active until the trusted backend confirms it. Real-money gifting for minors requires compliant store billing and appropriate guardian safeguards.
