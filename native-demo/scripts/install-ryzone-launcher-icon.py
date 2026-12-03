from pathlib import Path
import numpy as np
from PIL import Image

root = Path(__file__).resolve().parents[2]
source = root / "assets" / "Apk Ryzone logo.jpg"
res = Path("android/app/src/main/res")

if not source.is_file():
    raise SystemExit(f"Launcher logo not found: {source}")

# Center the uploaded RYZONE folder artwork and remove the outer white canvas.
original = Image.open(source).convert("RGB")
pixels = np.asarray(original)
mask = np.min(pixels, axis=2) < 242
ys, xs = np.where(mask)
if len(xs) == 0:
    raise SystemExit("Launcher logo artwork could not be detected.")

left, right = int(xs.min()), int(xs.max()) + 1
top, bottom = int(ys.min()), int(ys.max()) + 1
art = original.crop((left, top, right, bottom))

# Black square background; keep the full logo centered with adaptive-icon safe padding.
side = max(art.width, art.height)
square = Image.new("RGB", (side, side), (0, 0, 0))
square.paste(art, ((side - art.width) // 2, (side - art.height) // 2))
square = square.resize((512, 512), Image.Resampling.LANCZOS).convert("RGBA")

for density, size in {"mdpi": 48, "hdpi": 72, "xhdpi": 96, "xxhdpi": 144, "xxxhdpi": 192}.items():
    folder = res / f"mipmap-{density}"
    folder.mkdir(parents=True, exist_ok=True)
    resized = square.resize((size, size), Image.Resampling.LANCZOS)
    resized.save(folder / "ic_launcher.png", optimize=True)
    resized.save(folder / "ic_launcher_round.png", optimize=True)
    resized.save(folder / "ic_launcher_foreground.png", optimize=True)

adaptive = res / "mipmap-anydpi-v26"
adaptive.mkdir(parents=True, exist_ok=True)
xml = (
    '<adaptive-icon xmlns:android="http://schemas.android.com/apk/res/android">'
    '<background android:drawable="@color/ryzone_launcher_background"/>'
    '<foreground android:drawable="@mipmap/ic_launcher_foreground"/>'
    '</adaptive-icon>'
)
(adaptive / "ic_launcher.xml").write_text(xml)
(adaptive / "ic_launcher_round.xml").write_text(xml)

values = res / "values"
values.mkdir(parents=True, exist_ok=True)
(values / "ryzone_launcher_colors.xml").write_text(
    '<resources><color name="ryzone_launcher_background">#000000</color></resources>'
)

print(f"Generated centered RYZONE launcher icons from {source.name} ({original.width}x{original.height}).")
