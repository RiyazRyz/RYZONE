from pathlib import Path
from PIL import Image

root = Path(__file__).resolve().parents[2]
source = root / "assets" / "RYZONE apk logo.jpg"
res = Path("android/app/src/main/res")

if not source.is_file():
    raise SystemExit(f"Launcher logo not found: {source}")

original = Image.open(source).convert("RGB")
# Remove the white outside corners from the supplied rounded-square artwork.
rgba = original.convert("RGBA")
pixels = rgba.load()
for y in range(rgba.height):
    for x in range(rgba.width):
        red, green, blue, _ = pixels[x, y]
        if red > 242 and green > 242 and blue > 242:
            pixels[x, y] = (0, 0, 0, 0)

# Keep the complete logo visible within Android's adaptive-icon safe area.
canvas = Image.new("RGBA", (512, 512), (0, 0, 0, 0))
art = rgba.resize((440, 440), Image.Resampling.LANCZOS)
canvas.alpha_composite(art, ((512 - 440) // 2, (512 - 440) // 2))

for density, size in {"mdpi":48, "hdpi":72, "xhdpi":96, "xxhdpi":144, "xxxhdpi":192}.items():
    folder = res / f"mipmap-{density}"
    folder.mkdir(parents=True, exist_ok=True)
    canvas.resize((size, size), Image.Resampling.LANCZOS).save(folder / "ic_launcher.png", optimize=True)
    canvas.resize((size, size), Image.Resampling.LANCZOS).save(folder / "ic_launcher_round.png", optimize=True)
    canvas.resize((size, size), Image.Resampling.LANCZOS).save(folder / "ic_launcher_foreground.png", optimize=True)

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
print("Generated RYZONE launcher icon from assets/RYZONE apk logo.jpg")
