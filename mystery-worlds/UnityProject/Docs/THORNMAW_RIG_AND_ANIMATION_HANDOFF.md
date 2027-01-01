# MYSTERY WORLDS — Thornmaw Boar Rig & Animation Handoff

**Creature ID:** `thornmaw-boar`  
**Unity destination:** `Assets/MysteryWorlds/Art/Characters/ThornmawBoar/`  
**Status:** Technical handoff specification only. No rig, animation, or production model is claimed to exist.

## 1. Coordinate, scale, and export contract

- Use metres; document the authored hoof-to-shoulder height and snout-to-rump length in the source scene.
- Apply object transforms before export; root scale must be (1, 1, 1).
- Use Unity-compatible Y-up, +Z forward consistently across model, armature, and clips.
- Keep the creature's origin at the ground-plane centre between the four hooves in its neutral stance.
- Export a single named root hierarchy. Avoid negative scale, unapplied rotation, duplicate armatures, and hidden deform meshes.
- Keep decorative thorn plates attached to the deforming upper-body regions; do not create detached physics props.

## 2. Recommended deform-bone hierarchy

The following is an artist-facing naming contract. It is not a Unity-generated rig and does not imply that any bones currently exist.

```text
TB_Root
└── TB_Pelvis
    ├── TB_Spine_01
    │   └── TB_Spine_02
    │       └── TB_Chest
    │           ├── TB_Neck_01
    │           │   └── TB_Neck_02
    │           │       └── TB_Head
    │           │           ├── TB_Jaw
    │           │           ├── TB_Ear_L
    │           │           ├── TB_Ear_R
    │           │           └── TB_TuskRoot_L / TB_TuskRoot_R
    │           ├── TB_Shoulder_L
    │           │   └── TB_ForeUpper_L → TB_ForeLower_L → TB_ForeHoof_L
    │           └── TB_Shoulder_R
    │               └── TB_ForeUpper_R → TB_ForeLower_R → TB_ForeHoof_R
    ├── TB_Hip_L
    │   └── TB_HindUpper_L → TB_HindLower_L → TB_HindHoof_L
    ├── TB_Hip_R
    │   └── TB_HindUpper_R → TB_HindLower_R → TB_HindHoof_R
    └── TB_Tail_01 → TB_Tail_02 → TB_Tail_03
```

- All deform bones use the `TB_` prefix. Non-deforming controls must be clearly separated and excluded from the exported deform skeleton where appropriate.
- Maintain a clean parent chain and consistent local bone axes; document any justified deviation before export.
- Root motion must be consistent across the ten clips. If in-place animation is chosen, root translation stays fixed and locomotion is driven by the existing Unity movement controller.
- Thorn plates, tusks, hooves, and eye meshes may use rigid or near-rigid weights, but remain correctly attached to the relevant deform region.

## 3. Skin-weight and deformation acceptance

- Maximum four influences per vertex for the mobile target.
- Normalize all weights; no unweighted vertices, invalid bone indices, NaN weights, or accidental influence from control bones.
- Shoulder, chest, neck, jaw, hip, and knee regions must deform without visible collapsing or severe volume loss.
- Hooves must retain stable contact and avoid sliding during idle and walk review.
- Test full range of motion for head turns, jaw opening, ear motion, tail sway, foreleg lift, and hind-leg flex.
- Inspect thorn-ridge intersections at maximum neck bend and during the run/charge pose.
- Do not solve deformation defects by adding excessive bones or expensive runtime constraints.

## 4. Exact imported animation clip contract

The existing prefab validation audit expects these exact ten clip names. Spelling and case are significant.

| Clip | Required motion intent | Loop |
|---|---|---|
| `TB_Idle` | Subtle breathing, balanced stance, small ear/head motion | Yes |
| `TB_Walk` | Stable four-beat quadruped walk with planted hooves | Yes |
| `TB_Run` | Faster quadruped gait, controlled body bounce | Yes |
| `TB_Charge` | Anticipation, short forward burst, controlled settle | No |
| `TB_Attack` | Clear anticipation, readable body/tusk movement, recovery | No |
| `TB_Hit` | Brief non-graphic reaction, return-ready pose | No |
| `TB_Retreat` | Calm disengage and move away from encounter | No |
| `TB_Turn_L` | Controlled left turn with coordinated foot placement | No |
| `TB_Turn_R` | Controlled right turn with coordinated foot placement | No |
| `TB_Stagger` | Short balance recovery without injury depiction | No |

The six conceptual actions in the original art brief are not a replacement for this ten-clip validator contract. Export ten distinct clips; do not create ten names that all reference the same animation.

## 5. Clip timing and transition guidance

- Suggested review ranges: idle 4–8 s; walk 1.5–2.5 s per cycle; run 0.8–1.5 s per cycle; turn 0.7–1.2 s; short reaction clips 0.5–1.2 s. These are authoring targets, not runtime guarantees.
- Use smooth transitions and avoid sudden snapping between locomotion and action states.
- Return to locomotion cleanly after charge, attack, hit, and stagger.
- Avoid root drift in idle and avoid foot sliding in walk/run.
- Keep attack-contact activation controlled by the existing gameplay component and its authored timing; animation events must not directly change player lives, health, rewards, or progression.
- Do not add screen flashes, rapid strobing, camera shake, or camera-obscuring animation effects.

## 6. Unity import and prefab handoff

- Import the artist-authored FBX/GLB through the project's supported importer.
- Confirm one intended root, expected armature, SkinnedMeshRenderer bone array, root bone, materials, and all ten distinct clips.
- Assign a runtime Animator Controller with the existing parameters: `IsMoving` (bool), `Speed` (float), and `Attack` (trigger).
- Preserve the existing gameplay interfaces and exact ID `thornmaw-boar`; inspect source before changing any API.
- Ensure the AI controller, combatant, and attack-contact component are wired according to `ART_BRIEF_THORNMAW_BOAR.md`.
- Create LOD0/LOD1/LOD2 and a separate collision mesh. Verify silhouette preservation at gameplay camera distance.
- Do not mark the prefab complete merely because a model file imports.

## 7. Required review evidence

1. Source project and ownership/licence evidence with file hashes.
2. Bone hierarchy screenshot and exported rig report.
3. Skin-weight validation report and deformation pose sheet.
4. Ten-clip import report proving distinct clips and exact names.
5. Front, side, and three-quarter neutral renders plus gameplay-distance views.
6. Unity prefab audit and encounter integration audit output.
7. Play Mode test and Android device performance evidence.

## 8. Acceptance boundary

This document is a handoff contract. It does not create a model, armature, skin weights, animation, Animator Controller, prefab, or VFX. Thornmaw Boar remains **Not asset-verified** until the actual deliverables are imported and inspected. Preserve all global restrictions: no worship-related structures or symbols, no guns, no gore, no copied proprietary designs, and static background scenery.
