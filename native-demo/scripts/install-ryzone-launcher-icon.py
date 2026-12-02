from pathlib import Path
from PIL import Image

root = Path(__file__).resolve().parents[2]
source = root / "assets" / "RYZON Apk logo.png"
res = Path("android/app/src/main/res")

if not source.is_file():
    raise SystemExit(f"Launcher logo not found: {source}")

original = Image.open(source).convert("RGBA")
pixels = original.load()
for y in range(original.height):
    for x in range(original.width):
        red, green, blue, alpha = pixels[x, y]
        if red > 246 and green > 246 and blue > 246:
            pixels[x, y] = (0, 0, 0, 0)

# Use the uploaded artwork as-is: no extra pearl, glow, shadow, or 3D overlay.
# A little safe margin keeps the original pearl and logo inside launcher masks.
canvas = Image.new("RGBA", (512, 512), (0, 0, 0, 0))
art = original.resize((360, 360), Image.Resampling.LANCZOS)
canvas.alpha_composite(art, (76, 76))

for density, size in {"mdpi":48, "hdpi":72, "xhdpi":96, "xxhdpi":144, "xxxhdpi":192}.items():
    folder = res / f"mipmap-{density}"
    folder.mkdir(parents=True, exist_ok=True)
    resized = canvas.resize((size, size), Image.Resampling.LANCZOS)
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
print("Generated clean RYZONE launcher icon from uploaded artwork without extra graphic overlays.")
