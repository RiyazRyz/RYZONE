# MYSTERY WORLDS — Original Hero Rig & Animation Pipeline

## Status
This is a production workflow specification, not an implemented rig or animation set. It depends on an approved original character mesh and does not author or import any third-party character asset.

## 1. Source asset preparation
- Confirm the hero concept and originality review are approved.
- Freeze model scale, forward axis, neutral pose, mesh groups, and material slots.
- Apply or document transforms consistently.
- Check mesh normals, topology, UVs, material assignments, and naming.
- Keep a clean source-model version before adding skeletons or skin weights.

## 2. Skeleton and rig design
- Use a Unity Humanoid-compatible bone hierarchy for the main human skeleton.
- Keep a clear root, hips, spine, chest, neck, head, arms, hands, legs, and feet hierarchy.
- Add only extra bones required for approved hair, mantle, sash, or accessories.
- Keep helper bones clearly named and separate from Humanoid mapping.
- Set a consistent bind pose and verify left/right bone orientation.
- Avoid unnecessary bones that increase skinning and animation cost.

## 3. Skinning and deformation
- Weight the mesh around shoulders, elbows, wrists, hips, knees, ankles, neck, jaw, and fingers.
- Inspect extreme poses as well as neutral poses.
- Correct pinching, volume loss, twisting, clipping, and detached-looking joints.
- Test mantle, straps, and sash against the body in every core movement.
- Keep facial deformation separate from body skinning where practical.
- A successful Avatar mapping alone is not sufficient; deformation review is mandatory.

## 4. Required animation clips
| Clip | Required behaviour | Review focus |
|---|---|---|
| Idle | Subtle breathing and attentive posture | No looping pops or excessive sway |
| Walk | Controlled explorer gait | Foot contact and natural arm swing |
| Run | Faster forward movement | Stable stride and equipment motion |
| Start | Transition from stillness | No sudden pose snap |
| Stop | Decelerate into idle | Foot plant and balance |
| Turn left/right | Change facing direction | No foot sliding or spinning in place |
| Jump | Take-off and airborne pose | Clear anticipation and stable root |
| Fall | Airborne descent | Consistent orientation |
| Land | Impact and recovery | No floor penetration |
| Ability ready | Brief instrument/power preparation | Readable, original gesture |
| Ability use | Approved fantasy action | Clear timing and no copied signature move |
| Hit reaction | Brief readable response | Gameplay clarity and recovery |

Each clip must have an explicit loop setting, duration, root-motion policy, and source-file reference.

## 5. Unity Animator structure
Suggested parameters: Speed (float), IsGrounded (bool), IsJumping (bool), VerticalSpeed (float), and Action (integer or a documented trigger-based scheme).

Suggested state flow:
- Locomotion blend tree: Idle / Walk / Run.
- Jump: take-off → airborne → land → locomotion.
- Turn and stop transitions with controlled blend durations.
- Ability and hit-reaction layers only where masking and interruption rules are defined.
- Avoid transitions that repeatedly retrigger while a condition remains true.
- Keep gameplay movement ownership explicit so root motion and the controller do not move the character twice.

## 6. Root motion and gameplay integration
- Decide per clip whether root motion is enabled.
- For controller-driven movement, keep locomotion clips in-place unless a tested design requires otherwise.
- Use animation parameters from the gameplay controller rather than moving the character independently from both systems.
- Synchronise jump state, grounded state, and vertical velocity.
- Verify turning, stopping, and landing do not cause unexpected rotation or displacement.

## 7. Facial, hair, and cloth animation
- Facial expressions should use original authored blendshapes or a documented facial rig.
- Hair and cloth secondary motion must not obscure the face, clip through the torso, or destabilise gameplay.
- Prefer a small number of controlled secondary-motion bones for mobile.
- If cloth simulation is used, provide a low-cost fallback and validate collisions and bounds.
- Essential gameplay animation must remain readable with secondary simulation disabled.

## 8. Import and validation in Unity
1. Import the approved model and animation files into documented project folders.
2. Configure the rig as Humanoid and validate the Avatar.
3. Inspect Avatar mapping and hierarchy.
4. Configure each clip's loop and root-motion settings.
5. Build the Animator Controller and assign parameters exactly.
6. Test each clip individually in the Animation/Animator preview.
7. Test transitions in Play Mode with the actual controller and camera.
8. Check foot contact, clipping, pose continuity, animation culling, and skinned mesh bounds.
9. Test on the target Android device at High, Balanced, and Low graphics tiers.
10. Record screenshots, logs, frame-time, memory, and defects before marking a gate passed.

## 9. Acceptance evidence
- [ ] Approved original model and source provenance.
- [ ] Humanoid Avatar valid in Unity.
- [ ] Skin weights and joint deformation reviewed.
- [ ] All required clips present and individually reviewed.
- [ ] Animator transitions tested in Play Mode.
- [ ] Root-motion/controller interaction verified.
- [ ] Facial expressions reviewed.
- [ ] Hair and cloth fallback tested.
- [ ] Android performance and visual review passed.
- [ ] No unresolved originality or licence concern.

## Current project reality
No production hero model, rig, animation clips, Animator Controller, or Unity Play Mode evidence is supplied by this document. The acceptance items remain open until the assets are created and tested.
