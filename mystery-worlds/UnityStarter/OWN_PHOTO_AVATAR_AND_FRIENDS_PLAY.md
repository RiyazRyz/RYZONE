# MYSTERY WORLDS — Own-Photo Avatar and Friends Play

## Player avatar flow
1. Player chooses Create my avatar and is told what the photo will be used for.
2. Photo selection is limited to an image the player has the right to use. Do not upload another person's photo without their clear permission.
3. A separate, secure photo-to-3D service validates the image and returns a generated 3D avatar asset.
4. The game shows a preview (front, back and side views where available).
5. The player must explicitly approve. Until approval, keep the existing/default avatar.
6. On approval, the avatar replaces the player character appearance while preserving movement, gameplay abilities and equipment.
7. Player can reject, regenerate, or revert to the default avatar.

## Privacy and safety requirements
- Explain the purpose before photo selection and request clear consent.
- Do not expose source photos to other players.
- Do not use photos for face recognition, identity verification, advertising, or unrelated model training.
- Prefer deleting the source photo after generation; retain only the approved game asset if the player chooses to save it.
- Provide delete/reset controls and a clear retention notice.
- Use secure upload, access controls, moderation, and abuse reporting.
- For teen accounts, use age-appropriate safeguards and any legally required parent/guardian consent. Do not make public photo sharing the default.
- Never generate an avatar from another person's photo without permission.

## Friends and co-op play
- Friends connect through an in-game friend request that must be accepted.
- A player can invite accepted friends to a private co-op team; both players can leave or block.
- Do not require a romantic relationship or label another player as a girlfriend/boyfriend. The same co-op system works for any friends.
- Default to private party visibility and controlled text/voice settings; include report, mute and block.

## Unity hand-off implemented
Assets/Scripts/Gameplay/PlayerAvatarApproval.cs provides a local preview → approve/reject → replace-avatar hand-off. It accepts a generated prefab supplied by a future avatar-generation service. It does not access the camera, upload photos, generate a 3D model, persist avatar files, or connect multiplayer.

## Not implemented yet
- Secure photo upload and deletion service.
- AI photo-to-3D generation provider and validation.
- Final realistic avatar mesh, clothing recreation, rig and facial animation.
- Account-linked cloud avatar storage and cross-device sync.
- Friend-request backend integration and live co-op session.
- Unity compilation, Android build and device testing.

## Acceptance checks
- No avatar replacement before explicit player approval.
- Reject keeps the current avatar unchanged.
- Approve replaces only the visual avatar, not gameplay controllers.
- Source photo is not visible to other players.
- Player can revert to the default avatar and request deletion of stored avatar data.
