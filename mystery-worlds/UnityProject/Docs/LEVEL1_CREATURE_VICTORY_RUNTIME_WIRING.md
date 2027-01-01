# Level 1 Creature Victory Runtime Wiring

This integration connects a creature's validated combat victory to three independent outcomes:
1. Stop the creature AI and disable its attack contact trigger.
2. Play the creature's optional victory VFX.
3. Ask the Level 1 encounter bridge to validate and record the creature ID in the required order.

## Components

Add these components to each creature prefab root:
- `MysteryWorldsCreatureCombatant`
- `MysteryWorldsCreatureAiController`
- `MysteryWorldsCreatureVfxPlayer` (optional until real profile/pool assets exist)
- `MysteryWorldsLevel1CreatureVictoryRuntime`

Assign the AI and VFX references if present. Assign the scene's `MysteryWorldsLevel1EncounterBridge` to the runtime component. The combatant's Creature ID must exactly match the progression roster ID.

## Event flow

`MysteryWorldsCreatureCombatant.ApplyPowerHit` emits `VictoryAccepted` once, only after accepted power damage reduces health to zero. The runtime then stops AI, requests victory VFX, and calls `NotifyCombatVictory`. The bridge remains the authority for ordered progression acceptance. A VFX failure cannot grant or deny a victory.

## Scene and prefab safety

- Do not connect progression to animation events, VFX events, or arbitrary UI buttons.
- Do not despawn the creature immediately if its victory presentation needs time to play.
- Use the real rigged creature prefab and authored colliders; this script creates no placeholder model.
- Configure a NavMeshAgent on a baked NavMesh before enabling the AI.
- Keep attack trigger colliders disabled except during the AI-authored attack window.
- Keep the Golden Egg reward separate; this component only handles creature victories.

## Verification checklist

In Unity Editor:
1. Confirm the prefab has the exact creature ID and all references are assigned.
2. Start the encounter through the Level 1 bridge.
3. Apply valid fantasy-power hits until health reaches zero.
4. Confirm AI stops and the attack trigger is disabled.
5. Confirm victory VFX plays when a real VFX pool/profile is assigned.
6. Confirm exactly one progression step is accepted.
7. Try a duplicate victory and a wrong-order creature; progression must reject both.
8. Repeat for all 14 creature IDs, then confirm Step 15 unlocks only after all 14 accepted victories.

This change is source-code integration only. It has not been compiled or run in Unity, and it does not create creature models, animation clips, VFX prefabs, scenes, or an Android APK.
