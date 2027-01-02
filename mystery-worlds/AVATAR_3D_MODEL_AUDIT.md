# MYSTERY WORLDS — Male/Female Avatar 3D Model Audit

**Audit scope:** GitHub repository default branch `main`, Unity starter project under `mystery-worlds/UnityStarter/Assets`.

## Result

The repository tree contains avatar selection and Unity integration scripts, but the audit found **no imported character model assets** with the extensions `.fbx`, `.obj`, `.blend`, `.glb`, or `.gltf`. It also found no character prefab assets (`.prefab`) in the Unity starter Assets tree.

Therefore, neither a production Male character nor a production Female character is currently available to connect or validate. No placeholder has been promoted as a finished character.

## Existing integration code

- `Assets/Scripts/UI/ProfileAvatarStudioUI.cs` — local Male/Female selection UI.
- `Assets/Scripts/Avatar/AvatarLevelSpawnBinder.cs` — loads an approved avatar prefab by asset ID into a level mount.
- `Assets/Editor/RiyzoneCharacterValidator.cs` — checks Animator, Humanoid Avatar, skinned mesh and required bones.
- `Assets/Editor/RiyzoneHumanoidRigSetup.cs` — prepares a supplied FBX for Unity Humanoid import and prefab creation.

These scripts do not contain or generate production character geometry.

## Required inputs to finish this step

Provide two original, licensed-for-this-project character assets:

1. Male humanoid character model.
2. Female humanoid character model.

Each asset should include a skinned mesh, a usable humanoid skeleton, UVs, materials/textures, and a neutral reference pose. Confirm that the source files may be used and modified in MYSTERY WORLDS. Do not use another person's likeness or a copyrighted game character.

## Unity acceptance checks

For each supplied model:

1. Import as Humanoid and configure the Avatar mapping.
2. Run **Tools → MYSTERY WORLDS → Validate Selected RIYZONE Character**.
3. Confirm the required bones and SkinnedMeshRenderer references.
4. Check scale, materials, clipping, and animation retargeting in Unity.
5. Create and register the approved prefab in `AvatarLevelSpawnBinder`.
6. Test both avatar selections in a device build.

## Current status

- Repository model-asset audit: **complete**.
- Male production model: **missing / blocked on source asset**.
- Female production model: **missing / blocked on source asset**.
- Unity validation and Android testing: **not run**.

No scene, prefab, existing model, or gameplay file was modified by this audit.
