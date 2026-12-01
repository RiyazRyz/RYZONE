from pathlib import Path
from PIL import Image, ImageDraw, ImageFilter

root = Path(__file__).resolve().parents[2]
source = root / "assets" / "RYZONE apk logo.jpg"
res = Path("android/app/src/main/res")

if not source.is_file():
    raise SystemExit(f"Launcher logo not found: {source}")

original = Image.open(source).convert("RGBA")
# Remove the white outside-corner pixels from the supplied rounded-square image.
pixels = original.load()
for y in range(original.height):
    for x in range(original.width):
        red, green, blue, alpha = pixels[x, y]
        if red > 242 and green > 242 and blue > 242:
            pixels[x, y] = (0, 0, 0, 0)

# Keep the main RYZONE artwork inside Android's adaptive-icon safe area.
canvas = Image.new("RGBA", (512, 512), (0, 0, 0, 0))
main_art = original.resize((320, 320), Image.Resampling.LANCZOS)
canvas.alpha_composite(main_art, ((512 - 320) // 2, (512 - 320) // 2))

# Enlarge the original upper-right gold pearl as a separate, clearly visible detail.
# Crop only the large pearl, apply a soft circular mask, then place it within
# the adaptive-icon safe area so Android's launcher mask does not cut it off.
pearl = original.crop((460, 0, 512, 52)).resize((112, 112), Image.Resampling.LANCZOS)
mask = Image.new("L", (112, 112), 0)
draw = ImageDraw.Draw(mask)
draw.ellipse((3, 3, 109, 109), fill=255)
mask = mask.filter(ImageFilter.GaussianBlur(1.2))
pearl.putalpha(mask)
canvas.alpha_composite(pearl, (354, 24))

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
print("Generated RYZONE launcher icon with enlarged upper-right gold pearl.")
