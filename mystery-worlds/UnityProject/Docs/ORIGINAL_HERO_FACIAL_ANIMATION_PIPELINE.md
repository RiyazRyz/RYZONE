# MYSTERY WORLDS — Original Hero Facial Animation Pipeline

## Status
This is a production specification only. It does not create a face rig, blendshapes, eye animation, voice assets, or lip-sync system. The hero's face and expressions must be original and must not imitate a recognisable game, film, celebrity, or other protected character.

## 1. Facial design goals
- Keep the hero's identity, proportions, and facial silhouette consistent across all expressions.
- Expressions should be readable but restrained at the normal third-person camera distance.
- Avoid exaggerated deformation, uncanny eye motion, teeth penetration, or expression popping.
- Gameplay readability takes priority: facial motion must not obscure critical animation or camera framing.
- Provide a neutral face state that can be restored reliably after every expression.

## 2. Facial rig architecture
Use one validated approach or a deliberate hybrid:
- Blendshape-based facial controls for expressions and mouth shapes.
- Bone-based controls for eye aim, jaw rotation, and any carefully planned facial regions.
- Keep control names stable and documented for animator and runtime integration.
- Ensure the rig remains compatible with the chosen Humanoid body rig and animation workflow.
- Do not add unnecessary controls that cannot be authored, tested, and maintained.

## 3. Recommended expression set
Create original, subtle expression targets:
- Neutral / relaxed.
- Soft smile.
- Concern / focused.
- Surprise.
- Effort / exertion.
- Pain reaction.
- Determined / ability activation.
- Blink and gentle squint.

Expression targets should blend smoothly and return to neutral without leaving residual weights. Avoid combining incompatible extremes.

## 4. Blendshape naming and evidence
Use consistent names or a documented mapping, for example:
| Purpose | Suggested name |
|---|---|
| Left blink | Blink_L |
| Right blink | Blink_R |
| Jaw open | Jaw_Open |
| Smile | Smile |
| Brow raise | Brow_Raise |
| Brow lower | Brow_Lower |
| Mouth A / E / O | Viseme_A / Viseme_E / Viseme_O |

These are suggested conventions, not mandatory names. A bone-based or alternative facial rig may be valid if its mapping is documented and tested. Name matching alone is not proof of a working facial rig.

## 5. Eye movement
- Use stable eye pivots with anatomically plausible rotation limits.
- Keep both eyes converged on a shared target; avoid independent wandering.
- Add subtle saccades only where they improve life-like behaviour.
- Clamp eye aim to prevent unnatural extreme angles and visible eye-socket intersections.
- Test gaze targets at close, medium, and gameplay distances.
- Blinks should be coordinated and should not leave eyes partially closed after interruption.

## 6. Lip-sync and dialogue
- Use a small, well-tested set of viseme shapes rather than attempting a separate shape for every sound.
- Map dialogue timing to viseme timing through a documented data interface.
- Smooth transitions and clamp blend weights; avoid simultaneous incompatible mouth shapes.
- Provide a neutral fallback when timing data or voice playback is unavailable.
- For non-dialogue gameplay, use authored jaw and mouth poses for effort, breathing, and reactions.
- Do not assume a voice recording automatically provides accurate lip-sync; review timing manually or with a validated pipeline.
- Use original or properly licensed voice performances. Do not imitate or clone a real person's voice without clear permission.

## 7. Runtime and mobile performance
- Keep the number of simultaneously active facial blendshapes limited.
- Prefer baked facial animation for distant characters and non-interactive background NPCs.
- Reduce facial update frequency or disable detailed facial animation when the face is too small on screen.
- Keep the neutral state and essential expressions available on all graphics tiers.
- Profile skinned mesh and blendshape cost on the actual Android device; do not infer performance from mesh triangle count alone.

## 8. Animation integration
- Facial expressions must coordinate with Idle, Walk, Run, Jump, Land, ability, and hit-reaction animations.
- Use short, controlled transitions to avoid abrupt expression changes.
- Define priority rules so a temporary gameplay reaction can override a low-priority idle expression and then restore it.
- Ensure interrupted dialogue, scene changes, respawn, and character disable/enable restore a valid neutral state.
- Keep facial animation independent from movement root motion.

## 9. Validation checklist
- [ ] Original facial design and expression set approved.
- [ ] Rig controls and naming map documented.
- [ ] Left/right blink and eye aim tested.
- [ ] Jaw and mouth shapes tested for intersections.
- [ ] Expressions blend and return to neutral correctly.
- [ ] Dialogue visemes reviewed against timing.
- [ ] Facial motion tested during all core body animations.
- [ ] Near, medium, and gameplay-distance readability reviewed.
- [ ] Low-tier fallback verified.
- [ ] Android frame-time and memory evidence recorded.
- [ ] Voice asset provenance and permissions recorded.

## Current project reality
No finished hero face rig, blendshape set, eye controller, dialogue system, voice assets, or lip-sync implementation is included by this document. All checklist items remain open until implementation and testing are completed in Unity and on the target Android device.