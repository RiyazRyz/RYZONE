"""Static contract tests for Thornmaw studio review camera directions.

The model's documented forward axis is +X. These tests check source intent only;
they do not run Blender or certify rendered images.
"""
from pathlib import Path
import ast

ROOT = Path(__file__).resolve().parent
SOURCE = ROOT / "ThornmawBoar_StudioReview_Render.py"
source = SOURCE.read_text(encoding="utf-8")
ast.parse(source, filename=str(SOURCE))

required = [
    "Thornmaw faces +X: front must look from +X; side profile from -Y.",
    '"front_3quarter": (center.x + radius, center.y - radius',
    '"side": (center.x, center.y - radius',
    '"front": (center.x + radius, center.y,',
    'scene.render.filepath = str(output / ("Thornmaw_" + name + ".png"))',
    "REVIEW_ONLY:",
]
missing = [token for token in required if token not in source]
if missing:
    raise SystemExit("FAIL: studio review camera contract missing: " + ", ".join(missing))

print("OK: Thornmaw front, side, and three-quarter camera directions match the +X-forward model convention.")
print("LIMIT: static source contract only; Blender rendering and visual review have not run.")
