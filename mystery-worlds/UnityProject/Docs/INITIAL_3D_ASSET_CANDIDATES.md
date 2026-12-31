# Initial 3D Asset Candidates — MYSTERY WORLDS

This is a review shortlist, not a statement that assets have been downloaded, imported, or approved for release. Keep the original creator's licence and source information with every asset.

## Character test candidate: Realistic Wizard by hrudmy

Source: https://hrudmy.itch.io/wizard-rigged-3d-character

The creator's page states that the pack may be used and modified in personal and commercial projects, but the raw files may not be resold or redistributed as an asset pack. Credit is appreciated but not required.

The page lists:
- FBX, GLB, and Blender formats.
- Humanoid skeleton with 61 bones.
- 12 in-place animation clips, including idle, walk, run, and jump.
- Base-colour, normal, and ORM PBR maps.
- Two mesh detail levels, approximately 131k and 104k triangles.

Important limitations:
- The creator says the FBX was checked by re-importing it into Blender, not by testing it in Unity.
- The creator describes it as a PC-oriented model and advises testing on target phones.
- Its triangle count is high for a mobile character; use it only as an import/visual test candidate until a mobile LOD or optimized version is reviewed.
- It is a fantasy wizard NPC candidate, not the final player-character design.

Decision: suitable for a controlled Unity import test after the file is obtained and its included licence/readme is checked. Not approved as the final mobile hero asset.

## Environment source: Poly Haven

Source: https://polyhaven.com/

Poly Haven states that its 3D models, textures, and HDRIs are released under CC0 and may be used commercially without attribution. Retain source URLs and the downloaded asset's own metadata in the project register.

Potential use:
- Natural rocks, ground surfaces, bark, and foliage for the green forest environment.
- HDRI or environment lighting references for art development.

Mobile caveat:
- Scanned source assets can be very high detail. Do not import high-resolution originals directly into every gameplay scene. Create or select mobile LODs, compress textures, and profile overdraw, shadows, and memory on physical Android devices.

Decision: approved source library for selecting individual assets, subject to checking each asset page and optimizing each chosen asset.

## Integration status

- No third-party binary asset has been committed by this shortlist.
- No Unity import has been run.
- No character animation has been tested in the game scene.
- No Android performance result exists yet.

Next acceptance step: obtain the chosen original files, preserve their licence/readme, import into the matching art folders, then run the Unity visual audit and test the character in a real gameplay scene.

## Additional Unity Asset Store candidates reviewed

These are acquisition candidates only. They have not been downloaded or imported, and their current price/availability must be checked in the Unity Asset Store before choosing them.

### Realistic forest vegetation: Realistic Forest Asset Pack
Source: https://assetstore.unity.com/packages/3d/vegetation/realistic-forest-asset-pack-282815

The listing describes poplar, spruce, fir, and pine trees with LOD Groups, billboard LODs, wind animation, and roughly 400–3,800 triangles depending on the tree. The listing describes compatibility with Unity render pipelines, but the custom foliage shader must be tested in this project's URP version.

Decision: strong visual candidate for a mobile forest after URP shader validation and device profiling.

### Realistic human cast: Realistic Modern Character Pack
Source: https://assetstore.unity.com/packages/3d/characters/realistic-modern-character-pack-329789

The listing describes 11 rigged humanoid characters, 2K PBR textures, URP support, and approximately 14,000–20,000 triangles per character. It lists no LODs and only two demo animations.

Decision: visual-quality candidate for player/NPC testing, but add animation coverage and LODs before crowd use. Confirm price and licence in the store before acquisition.

### Character locomotion: Basic Character Animations — Free
Source: https://assetstore.unity.com/packages/3d/animations/basic-character-animations-free-409552

The listing describes a Humanoid character and retargetable idle, walk, run, crouch, swim, climb, and jump clips, with URP compatibility and a Unity Asset Store Standard EULA.

Decision: useful animation integration candidate. Inspect the included character's visual quality before using it as the final hero model; animation usefulness does not mean the character meets the realistic art target.

### Deliberately not selected as final realistic foliage
The free WoodLand low-poly environment and free forest sample packs are mobile-friendly, but their low-poly/stylized art direction does not meet the requested realistic visual target. They may be useful for greybox tests only and should not be presented as final graphics.

## Player and camera integration tool

A Unity Editor tool has been added at:
`Assets/Editor/MysteryWorldsPlayerSceneIntegrationTool.cs`

It requires a real assigned player prefab and an already-authored Terrain scene. It adds a CharacterController if missing, connects the existing third-person movement script, creates a Main Camera with the existing follow-camera script, and saves the open scene.

The tool has not been run in Unity. The player prefab, rig, Animator parameters, capsule dimensions, camera collision, touch controls, and Android performance still require hands-on validation.

## Mobile touch HUD integration

Runtime scripts:
- `Assets/Scripts/Runtime/MysteryWorldsMobileTouchControls.cs`
- `Assets/Scripts/Runtime/MysteryWorldsTouchControlSurface.cs`

The Player + Camera Integration editor tool now attaches the touch HUD component to the assigned player prefab instance. At runtime it creates a landscape overlay with:
- Left virtual joystick for movement.
- Right-side drag zone for camera orbit.
- Hold-to-run button.
- Jump button.

The HUD uses Unity EventSystem pointer interfaces and the Input System UI module. The UI module API and pointer event interfaces are documented by Unity: https://docs.unity.cn/Packages/com.unity.inputsystem@1.6/api/UnityEngine.InputSystem.UI.InputSystemUIInputModule.html and https://docs.unity.cn/6000.0/Documentation/Manual/SupportedEvents.html

Validation still required in Unity Play Mode and on an Android phone: multi-touch behaviour, safe-area layout, button reachability, joystick response, camera sensitivity, and input-module compatibility. The HUD has not been run or device-tested in this repository environment.


## Mandatory asset acceptance gate

A candidate link is not an acquired asset and is not proof of a compatible licence. Before an asset is approved for the game:

1. Open the creator's exact asset page and retain dated evidence of the licence terms shown at acquisition.
2. Inspect the downloaded archive for its own licence, attribution instructions, readme, source files, and version. If the page and archive disagree, stop and resolve the conflict with the creator/store.
3. Record the original source URL, creator, licence name, acquisition date, permitted commercial use, attribution requirement, redistribution restriction, and any purchase receipt/reference in Docs/ASSET_REGISTER.json.
4. Never commit purchased or restricted source assets to this public repository unless the licence explicitly permits that distribution. Keep private licensed assets outside Git and document their local import path.
5. Import into a separate test project/branch first. Check rig/avatar, mesh, material maps, shader compatibility, animation retargeting, LODs, colliders, and Android memory/performance.
6. Approve an asset for production only after visual review and physical-device profiling. A file existing in the project or passing an automated audit is not proof of realistic quality.

No candidate listed above has passed this gate yet. Do not download, purchase, redistribute, or describe any candidate as integrated until the specific asset is approved and its licence has been checked.


## Additional asset research — 2026-12-31

These entries were checked against current public listing information on this date. They remain candidates only: nothing has been purchased, downloaded, imported, or approved for the game.

### Human character candidate: Realistic Modern Character Pack
Source: https://assetstore.unity.com/packages/3d/characters/realistic-modern-character-pack-329789

The current listing describes 11 rigged Humanoid characters, URP compatibility, 2K PBR maps (Albedo, AO, Normal), and roughly 14,672–20,241 triangles per character. It lists two demo animations and no LODs; the listing's tested editor version is Unity 2022.3.62f3.

Assessment: useful candidate for a realistic human visual/rig test, but not a complete player solution. Add/retarget the full locomotion set, create LODs, check current Unity 6.3 compatibility, and profile on Android before production approval.

### Forest candidate: Realistic Forest Asset Pack
Source: https://assetstore.unity.com/packages/3d/vegetation/realistic-forest-asset-pack-282815

The current listing describes four tree families, two mesh LODs plus billboard LODs, wind animation, and approximately 400–3,800 triangles depending on tree type. It lists URP compatibility, but uses a custom foliage shader.

Assessment: promising foliage candidate. Import into an isolated test project first; verify shader behaviour in this project's Unity 6 URP version, mobile overdraw, wind cost, shadow cost, and device performance.

### Forest candidate: Essential Nature Pack
Source: https://assetstore.unity.com/packages/3d/environments/essential-nature-pack-381800

The current listing describes realistic trees, shrubs, weeds, rocks, and terrain textures. Tree LODs are included (two levels); listed texture sizes are 1024 and 2048. It lists URP compatibility and Unity 2022.3.62f3.

Assessment: possible lower-complexity environment starter. Verify Unity 6.3 import, foliage quality, LOD transitions, shader compatibility, and Android performance before approval.

### Free material/environment source: Poly Haven
Source: https://polyhaven.com/license

Poly Haven's current licence page states that its assets are CC0 and can be used commercially without required attribution. Preserve source URLs and asset metadata anyway. Each selected scan still needs mobile texture/mesh optimization and an import test.

### Explicitly rejected for this project's current URP baseline
The current Realistic Builder listing reports no URP compatibility and lists Unity 6000.6.11f1. Do not select it for the present Unity 6000.3.0f1 URP project without a separately validated conversion path.

### Acquisition gate remains unchanged
No asset is approved just because a listing describes it as realistic or mobile-ready. Before purchase/download, check the exact current licence, package contents, Unity 6.3 import compatibility, character rig/animations or environment LODs, and Android device performance. Do not commit restricted purchased source files to this public repository. No assets have been acquired as part of this research.


## Source verification follow-up — 2026-12-31

Public listing pages and the Poly Haven licence page were checked again for this review. This is research evidence only; it is not acquisition or Unity compatibility certification.

### Current review outcomes

| Candidate/source | What the public page currently states | Decision |
|---|---|---|
| Realistic Forest Asset Pack | Unity Asset Store lists Single Entity under the Standard Unity Asset Store EULA, $20 USD before applicable taxes; 4 tree families, mesh LODs and billboards; URP compatibility is listed, with custom wind/translucency shaders. | Keep as first forest import-test candidate. Its listing's original Unity version is 2021.3.36f1, so Unity 6.3 shader/material testing is mandatory. |
| Realistic Modern Character Pack | Unity Asset Store lists Single Entity, $29.99 USD before applicable taxes; 11 Humanoid characters, 2K Albedo/AO/Normal maps, 2 demo animations, no LODs; tested listing version is Unity 2022.3.62f3 and URP is listed. | Keep as optional human visual/rig test only. Not suitable as final hero without custom animation coverage, LOD work, and Unity 6.3/device validation. |
| Essential Nature Pack | Unity Asset Store listing describes trees, shrubs, weeds, rocks and terrain textures; two tree LOD levels; 1024/2048 textures; URP listed; tested listing version 2022.3.62f3. | Secondary forest candidate. Compare actual art quality and import cost against the first forest candidate before selecting one. |
| Poly Haven | Official licence page states assets are CC0 and can be used commercially without attribution. | Approved source library at source level. Each selected asset still needs its own page/metadata captured, optimization, and Unity/device review. |

### Source links checked
- Realistic Forest Asset Pack: https://assetstore.unity.com/packages/3d/vegetation/realistic-forest-asset-pack-282815
- Realistic Modern Character Pack: https://assetstore.unity.com/packages/3d/characters/realistic-modern-character-pack-329789
- Essential Nature Pack: https://assetstore.unity.com/packages/3d/environments/essential-nature-pack-381800
- Poly Haven licence: https://polyhaven.com/license

### Important restrictions and next step
- Store listing compatibility refers to the versions shown on each listing; it does not prove compatibility with this project's Unity 6.3.0f1 / URP 17.3.0 baseline.
- Asset Store Single Entity is not a blanket permission to publish the raw source package in this public GitHub repository. Keep restricted source packages private and retain the applicable EULA/receipt.
- No candidate was purchased, downloaded, imported, or approved in this review. No production asset register entry should be marked acquired or approved yet.
- Next safe technical step: compare the actual acquired package contents in an isolated Unity import test only after the owner explicitly chooses and obtains an asset. Until then, continue using the documented candidate status.
