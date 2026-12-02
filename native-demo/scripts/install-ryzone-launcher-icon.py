from pathlib import Path
from PIL import Image, ImageDraw, ImageFilter

root = Path(__file__).resolve().parents[2]
source = root / "assets" / "RYZON Apk logo.png"
res = Path("android/app/src/main/res")

if not source.is_file():
    raise SystemExit(f"Launcher logo not found: {source}")

original = Image.open(source).convert("RGBA")
w, h = original.size

# Remove only the white outside-corner background from the rounded-square artwork.
pixels = original.load()
for y in range(h):
    for x in range(w):
        red, green, blue, alpha = pixels[x, y]
        if red > 246 and green > 246 and blue > 246:
            pixels[x, y] = (0, 0, 0, 0)

canvas = Image.new("RGBA", (512, 512), (0, 0, 0, 0))
main_art = original.resize((320, 320), Image.Resampling.LANCZOS)
canvas.alpha_composite(main_art, (96, 96))

# Extract and enlarge the large gold pearl from the top-right corner.
unit = min(w, h)
pearl_crop = int(unit * 0.115)
pearl_box = (
    max(0, w - pearl_crop),
    0,
    w,
    min(h, pearl_crop)
)
pearl = original.crop(pearl_box).resize((112, 112), Image.Resampling.LANCZOS)
mask = Image.new("L", (112, 112), 0)
ImageDraw.Draw(mask).ellipse((2, 2, 110, 110), fill=255)
pearl.putalpha(mask.filter(ImageFilter.GaussianBlur(1.0)))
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
print("Generated RYZONE launcher icon from the latest uploaded PNG, including the enlarged gold pearl.")
