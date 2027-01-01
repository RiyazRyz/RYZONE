# MYSTERY WORLDS — Level 1 Model Scale Acceptance

**Status:** Scale policy defined; individual model dimensions remain unapproved until real exports are inspected.

## Purpose

All 14 creature blockouts and the Golden Egg must use a consistent real-world unit convention and must enter Unity at an intentional, reviewable size. A syntactically valid GLB is not evidence that a creature is the correct size.

## Unit convention

- Author and export geometry using metres as the intended scene unit.
- Record the measured exported dimensions in metres: width (X), height (Y), and depth (Z), after the GLB has been exported.
- Keep the export root transform intentional and document any non-identity root scale.
- Do not compensate for incorrect dimensions by silently applying arbitrary per-creature scale in Unity.
- Compare the imported Unity bounds with the source GLB bounds after import; investigate any unexplained conversion or axis change.

## Per-asset approval record

For each asset, record:
1. Exact asset ID and source generator.
2. Exported GLB filename and SHA-256.
3. Measured X/Y/Z bounds in metres.
4. Root-node translation, rotation, and scale.
5. Intended gameplay height or size reference, supplied by the art lead.
6. Unity imported bounds and importer scale settings.
7. Reviewer, review date, and accepted/rejected decision.

## Acceptance checks

- All measured dimensions must be finite and greater than zero.
- The mesh must have non-empty geometry and valid position accessors.
- No unexplained extreme scale difference may exist between source GLB and Unity import.
- Root transform must be reviewed; do not assume that geometry dimensions alone prove correct scale.
- Creature-to-creature size relationships must be reviewed against gameplay and silhouette references, not a single universal height.
- The Golden Egg is a reward prop and must have its own approved size reference; it must not be treated as a creature.
- Any missing measurement or unapproved gameplay reference remains **PENDING**, not PASS.

## Current limitation

No actual Blender-generated GLB exports have been verified in this repository state. Therefore no individual creature or Golden Egg scale is approved by this document. Do not invent target heights or automatically normalize all 15 assets to one size. The first real export batch must be measured and reviewed before per-asset target values are entered.
