# MYSTERY WORLDS — Level 1 Fantasy Battle Powers

Status: additive local Unity prototype source. This is not a compiled or device-tested battle.

## Player Avatar powers
1. **Energy Shield** — temporarily blocks power impacts routed through FantasyBattleVitals.
2. **Lightning Dash** — moves the player's CharacterController a short distance forward.
3. **Healing Aura** — restores health to assigned teammates within the configured radius.

## Thornmaw powers
1. **Thorn Shield** — temporarily blocks power impacts routed through FantasyBattleVitals.
2. **Earth Roar** — temporarily reduces the opposing unit's exposed speed multiplier when it is within range.
3. **Fury Aura** — temporarily raises Thornmaw's exposed speed multiplier.

## Cinematic feedback layer

- New optional script: `Assets/Scripts/Camera/Level1CinematicBattleFeedback.cs`.
- Attach it to the same GameObject as the matching `Level1FantasyBattlePowers` component, or assign the power source manually.
- Optional Inspector arrays map by index: 0 Energy Shield, 1 Lightning Dash, 2 Healing Aura, 3 Thorn Shield, 4 Earth Roar, 5 Fury Aura.
- Assign original ParticleSystem prefabs and AudioClips to create power-specific visual/audio feedback. Empty slots are supported.
- Assign the gameplay camera to Camera To Shake if Camera.main is not the intended camera. The local camera shake is deliberately short and bounded for mobile comfort/performance.
- This is a hook layer only: it does not create final Hollywood-quality character models, animation clips, lighting, environments, particles, or sound assets automatically.

## Source

- Assets/Scripts/Gameplay/Level1FantasyBattlePowers.cs
- Assets/Scripts/Camera/Level1CinematicBattleFeedback.cs

Attach Level1FantasyBattlePowers and FantasyBattleVitals to the relevant player/creature roots. Set Power Owner to Player Avatar or Thornmaw. Assign the opposing unit and the player's teammate vitals references in the Inspector. Wire Unity UI Button OnClick events directly to the parameterless UseEnergyShield, UseLightningDash, UseHealingAura, UseThornShield, UseEarthRoar, or UseFuryAura methods on the matching unit. Subscribe to PowerActivated, PowerRejected, HealthChanged, ShieldChanged, and SpeedMultiplierChanged for UI/animation/VFX feedback.

## Integration limits

- This is local prototype logic only. It does not implement online authority, matchmaking, save data, anti-cheat, final visual effects, authored audio, animation clips, or a complete battle AI.
- RiyzoneController now reads the player's FantasyBattleVitals.SpeedMultiplier, so Earth Roar/Fury Aura can affect player movement when the corresponding effect is applied. Thornmaw AI/movement must also read its own SpeedMultiplier for Fury Aura to visibly affect creature movement.
- ApplyPowerImpact is a local health hook; no complete attack/collision system is connected.
- Unity import, compilation, scene wiring, UI button wiring, authored VFX/audio assignment, and Android gameplay testing remain required.
- The source is additive and does not replace existing player, creature, or power-store scripts.
