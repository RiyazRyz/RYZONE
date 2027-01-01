# MYSTERY WORLDS — Unity Source Compatibility Notes

Branch: mw-level1-ai-20261231

## Duplicate player-life type resolved in source

The project contains two player-life implementations with different responsibilities:
- `Assets/Scripts/Characters/MysteryWorldsPlayerLives.cs` — compact three-life state and dodge invulnerability used by the newer `MysteryWorlds.Characters.MysteryWorldsHeroCharacterMotor` movement foundation.
- `Assets/Scripts/Runtime/MysteryWorldsPlayerLives.cs` — older respawn/spectator integration that depends on `MysteryWorldsCombatant` and `MysteryWorldsThirdPersonController`.

Both files previously declared the same class name in the global namespace, which would cause a C# duplicate-type compile error when compiled together.

The runtime/respawn implementation is now declared as:
`MysteryWorlds.Runtime.MysteryWorldsPlayerLives`

The Characters implementation retains its existing global class name to avoid changing the newer Hero motor's existing type reference. No files were deleted and no gameplay implementation was removed.

## Scene wiring note

When adding the legacy respawn component to a scene, use the namespaced type `MysteryWorlds.Runtime.MysteryWorldsPlayerLives`. For the Hero Character Motor life/dodge integration, use the existing Characters-folder component `MysteryWorldsPlayerLives` (global namespace).

Do not attach both life systems to one Avatar unless a deliberate adapter coordinates them; otherwise they could both consume lives for the same accepted hit.

## Validation limitation

This resolves the specific duplicate fully-qualified type name at source level. Unity 6.3.0f1 import/compile has not been run in this session. Continue with Unity compilation and inspect all other console errors before claiming the project compiles.
