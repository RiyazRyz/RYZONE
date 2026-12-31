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
