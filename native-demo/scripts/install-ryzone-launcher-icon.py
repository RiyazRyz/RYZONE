from pathlib import Path
from PIL import Image, ImageDraw, ImageOps

root = Path(__file__).resolve().parents[2]
source = root / "assets" / "assetsryzonewordmark.webp.png"
res = Path("android/app/src/main/res")

if not source.is_file():
    raise SystemExit(f"Launcher logo not found: {source}")

# Crop the white canvas around the uploaded RYZONE folder artwork.
original = Image.open(source).convert("RGB")
gray = ImageOps.grayscale(original)
mask = gray.point(lambda value: 255 if value < 242 else 0)
bounds = mask.getbbox()
if bounds is None:
    raise SystemExit("Launcher logo artwork could not be detected.")
art = original.crop(bounds)

# Place the artwork inside a clearly visible white circular badge.
canvas_size = 512
icon = Image.new("RGBA", (canvas_size, canvas_size), (0, 0, 0, 0))
draw = ImageDraw.Draw(icon)
draw.ellipse((8, 8, canvas_size - 8, canvas_size - 8), fill=(255, 255, 255, 255))

max_art = int(canvas_size * 0.72)
art.thumbnail((max_art, max_art), Image.Resampling.LANCZOS)
art = art.convert("RGBA")
icon.alpha_composite(art, ((canvas_size - art.width) // 2, (canvas_size - art.height) // 2))

for density, size in {"mdpi": 48, "hdpi": 72, "xhdpi": 96, "xxhdpi": 144, "xxxhdpi": 192}.items():
    folder = res / f"mipmap-{density}"
    folder.mkdir(parents=True, exist_ok=True)
    resized = icon.resize((size, size), Image.Resampling.LANCZOS)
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
    '<resources><color name="ryzone_launcher_background">#FFFFFF</color></resources>'
)

print(f"Generated centered RYZONE icon with a white circular badge from {source.name}.")
