# Mirefang Crocodile — Rig, Skinning & Tail Deformation Specification

**Status:** Rigging specification only. No rigged production mesh, skin weights, animation clips, or Unity prefab is included.

## 1. Rig goals

Mirefang is a heavy, low-slung swamp guardian. Its silhouette should feel weighty and grounded. The tail is its signature power-delivery mechanism and must read clearly without exaggerated cartoon motion.

The rig must support:
- Idle breathing and subtle head movement.
- Slow heavy walk and short controlled turn.
- Alert head raise and body brace.
- Tail charge, left/right sweep, and downward pulse.
- Recovery and non-graphic defeat/retreat animation.

## 2. Recommended bone hierarchy

Use a single root and keep all deform bones under a consistent armature hierarchy:

```text
MF_Root
└── MF_Hips
    ├── MF_Spine_01
    │   └── MF_Spine_02
    │       └── MF_Neck
    │           └── MF_Head
    │               ├── MF_Jaw
    │               ├── MF_Eye_L
    │               └── MF_Eye_R
    ├── MF_Tail_01
    │   └── MF_Tail_02
    │       └── MF_Tail_03
    │           └── MF_Tail_04
    │               └── MF_Tail_Paddle
    ├── MF_FrontLeg_L
    │   └── MF_FrontFoot_L
    ├── MF_FrontLeg_R
    │   └── MF_FrontFoot_R
    ├── MF_BackLeg_L
    │   └── MF_BackFoot_L
    └── MF_BackLeg_R
        └── MF_BackFoot_R
```

Optional non-deforming control bones may be added for animator convenience. Keep export deform bones clearly named and avoid duplicate names.

## 3. Skinning rules

- Use smooth, gradual weight transitions across spine and tail segments.
- Keep eye, teeth, crown fins, and rigid armor plates rigidly attached to their intended parent bones unless the art design explicitly requires flex.
- Do not allow tail paddle vertices to inherit substantial weight from the hips.
- Keep jaw weights separate from the skull; avoid eye or tooth deformation.
- Check shoulder and hip folds at extreme walk poses.
- Normalize weights and remove unintended influences.
- Prefer a maximum of four bone influences per vertex for mobile runtime.
- Test with exaggerated poses before authoring final animation.

## 4. Tail deformation acceptance

The tail must bend in a continuous arc, not hinge at one point. Test:
1. Neutral pose.
2. Maximum left sweep.
3. Maximum right sweep.
4. Raised charge pose.
5. Downward pulse pose.
6. Recovery pose.

At each pose, inspect for pinching, collapsing volume, detached armor, broken teal channel alignment, and paddle twisting. Keep the motion readable and avoid clipping through the body or ground.

## 5. Animation clip contract

Use these exact clip names for the first integration pass:

| Clip | Suggested duration | Purpose |
|---|---:|---|
| `MF_Idle` | 4–6 s loop | Breathing and subtle head motion |
| `MF_Walk` | 1.4–2.0 s loop | Heavy quadruped locomotion |
| `MF_Turn_L` | 0.8–1.2 s | Controlled left turn |
| `MF_Turn_R` | 0.8–1.2 s | Controlled right turn |
| `MF_Alert` | 1.0–1.5 s | Head raise and body brace |
| `MF_Tail_Charge` | 0.8–1.1 s | Tail gathers power |
| `MF_Tail_Sweep_L` | 0.6–0.9 s | Left sweep |
| `MF_Tail_Sweep_R` | 0.6–0.9 s | Right sweep |
| `MF_Marshbreaker_Pulse` | 0.8–1.2 s | Downward pulse |
| `MF_Recovery` | 1.0–1.5 s | Return to neutral |
| `MF_Retreat` | 1.5–2.5 s | Non-graphic retreat |

Durations are authoring targets, not implemented clips. Gameplay hit timing must be synchronized with the runtime combo events and tested in Unity.

## 6. Unity import and mobile checks

- Export a clean armature and skinned mesh with consistent forward/up axes.
- Apply object transforms before export.
- Verify root motion policy; gameplay movement should remain controlled by the game controller unless root motion is deliberately selected.
- Import animation clips with consistent frame rate and loop settings.
- Use a mobile-appropriate bone count and avoid unnecessary deform bones.
- Test the full tail combo on the target Android device after Unity integration.

## Completion gate

Do not mark Mirefang rigging complete until the production mesh is bound, weights are reviewed, all required clips exist, Unity imports them without warnings, and the prefab passes deformation tests. This specification is not evidence of a completed rig.
