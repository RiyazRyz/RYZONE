# Thornmaw Boar — Rig and Animation Production Blueprint

**Creature:** Level 1, Creature 01  
**Asset root:** `Assets/MysteryWorlds/Art/Characters/ThornmawBoar/`  
**Status:** Production instructions only. No rig, animation clips, or Unity prefab are created by this document.

## 1. Rig design

Use an original quadruped skeleton. Do not force this creature through Unity's Humanoid avatar system.

Suggested hierarchy (artist may add helper bones while preserving the named functional groups):

```text
root
└── pelvis
    ├── spine_01
    │   ├── spine_02
    │   │   ├── chest
    │   │   │   ├── neck
    │   │   │   │   └── head
    │   │   │   │       ├── jaw
    │   │   │   │       ├── ear_L
    │   │   │   │       ├── ear_R
    │   │   │   │       ├── tusk_L
    │   │   │   │       └── tusk_R
    │   │   ├── shoulder_L
    │   │   │   └── front_upper_L
    │   │   │       └── front_lower_L
    │   │   │           └── front_hoof_L
    │   │   └── shoulder_R
    │   │       └── front_upper_R
    │   │           └── front_lower_R
    │   │               └── front_hoof_R
    ├── hind_upper_L
    │   └── hind_lower_L
    │       └── hind_hoof_L
    ├── hind_upper_R
    │   └── hind_lower_R
    │       └── hind_hoof_R
    └── tail_01
        └── tail_02
```

Add dorsal bristle/keratin helper bones only if they improve silhouette motion and remain within the mobile bone budget. Tusks and keratin ridge are rigid attachments; avoid bending them like soft tissue.

## 2. Skinning and deformation requirements

- Weight each leg across its shoulder/hip and upper/lower limb joints; hooves remain rigid.
- Keep the torso volume stable during stride, turn, and charge anticipation.
- Neck and head must allow a readable forward thrust without collapsing the shoulder.
- Jaw motion is subtle and optional; tusks must not deform.
- Tail motion is small and secondary, not a large swinging propeller.
- No extreme joint twisting, mesh pinching, or visible gaps at shoulders, hips, jaw, or neck.
- Test deformation at full stride and at the lowest expected mobile LOD.

## 3. Required animation clips

Use a consistent forward axis, root-motion policy, frame rate, and naming convention across all clips.

| Clip | Suggested duration | Loop | Required readable action |
|---|---:|---|---|
| `TB_Idle` | 3–5 s | Yes | Breathing, slight head movement, subtle bristle settling |
| `TB_Walk` | 1.2–1.8 s | Yes | Stable four-beat walk with hoof contact |
| `TB_Run` | 0.8–1.2 s | Yes | Faster gait with controlled body bounce |
| `TB_Charge` | 1.0–1.6 s | No | Lower head, brace legs, accelerate forward |
| `TB_Attack` | 0.8–1.2 s | No | Short tusk-led feint/thrust; no gore |
| `TB_Hit` | 0.4–0.7 s | No | Brief recoil and recovery, non-graphic |
| `TB_Retreat` | 1.0–1.5 s | No | Turn away and withdraw |
| `TB_Turn_L` / `TB_Turn_R` | 0.6–1.0 s | No | Foot-planted directional turn |
| `TB_Stagger` | 0.6–0.9 s | No | Temporary balance loss, then recover |

Durations are starting targets, not final authored clips. Tune them against gameplay speed and combat readability.

## 4. Unity import and controller

- Import as a Generic rig; verify the root bone and skeleton hierarchy.
- Use a dedicated Animator Controller named `AC_ThornmawBoar`.
- Keep locomotion blend logic separate from one-shot combat/reaction states.
- Suggested parameters: `MoveSpeed` (float), `IsCharging` (bool), `Attack` (trigger), `Hit` (trigger), `Retreat` (trigger).
- Decide root motion per gameplay controller before final baking; do not mix in-place and root-motion clips without an explicit transition policy.
- Configure animation events only for gameplay timing markers; gameplay damage/hit validation must remain in code, not depend solely on an animation event.
- Validate transitions for interruption, recovery, and repeated triggers.

## 5. Mobile performance targets

These are initial budgets to profile, not guarantees:

- Main LOD target: 18k–30k triangles; lower LODs must be authored and tested.
- Keep deforming bone count compact; aim for no more than 65 deform bones in the main rig unless profiling justifies more.
- Limit material slots; pack texture maps where supported by the selected URP shader.
- Use baked/efficient shading where practical; avoid costly real-time fur simulation.
- Bristles should be modeled geometry or restrained cards, not thousands of independently simulated strands.
- Test animation CPU cost, skinning, memory, draw calls, and frame pacing on the actual target Android device.

## 6. Acceptance checklist

A reviewer must inspect the actual imported model and play every clip before marking it complete.

- [ ] Original creature silhouette approved.
- [ ] Mesh topology and scale reviewed.
- [ ] Generic skeleton hierarchy and bind pose validated.
- [ ] Skin weights reviewed at shoulders, hips, neck, jaw, and all leg joints.
- [ ] All required clips imported and previewed.
- [ ] No foot sliding beyond approved gameplay tolerance.
- [ ] Charge and attack read clearly from gameplay camera distance.
- [ ] No graphic/gory defeat animation.
- [ ] LODs and material variants imported.
- [ ] Android profiling completed on target hardware.
- [ ] Unity prefab saved and audit report reviewed.

## 7. Project-wide art constraints

- No religious buildings, worship-place silhouettes, religious symbols, or shrine-like props.
- Creature motion is allowed; the surrounding environment remains static except water.
- Keep the creature original. Do not reproduce identifiable designs, animations, or assets from existing games.

**Honest status:** This blueprint does not create a skeleton, mesh, animation, prefab, scene, or APK. Mark each checklist item only after the corresponding asset exists and has been inspected.
