from collections import deque
from pathlib import Path
from PIL import Image

root = Path(__file__).resolve().parents[2]
source = root / "assets" / "Ryzone home page logo apk.png"
res = Path("android/app/src/main/res")

if not source.is_file():
    raise SystemExit(f"Launcher logo not found: {source}")

original = Image.open(source).convert("RGBA")
w, h = original.size
pixels = original.load()

# Make only the white canvas outside the rounded-square artwork transparent.
# Flood-fill from the image edges so silver lettering and pearl highlights remain intact.
seen = bytearray(w * h)
queue = deque()
for x in range(w):
    queue.append((x, 0))
    queue.append((x, h - 1))
for y in range(h):
    queue.append((0, y))
    queue.append((w - 1, y))

while queue:
    x, y = queue.popleft()
    idx = y * w + x
    if seen[idx]:
        continue
    seen[idx] = 1
    r, g, b, a = pixels[x, y]
    if r > 242 and g > 242 and b > 242 and max(r, g, b) - min(r, g, b) < 12:
        pixels[x, y] = (0, 0, 0, 0)
        if x > 0: queue.append((x - 1, y))
        if x + 1 < w: queue.append((x + 1, y))
        if y > 0: queue.append((x, y - 1))
        if y + 1 < h: queue.append((x, y + 1))

# Preserve the uploaded logo exactly; no added pearl, glow, shadow, or 3D effects.
# Keep a modest mask-safe margin so Android launcher shapes do not clip the pearl.
canvas = Image.new("RGBA", (512, 512), (0, 0, 0, 0))
art = original.resize((460, 460), Image.Resampling.LANCZOS)
canvas.alpha_composite(art, (26, 26))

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
print(f"Generated RYZONE launcher icons from {source.name} ({w}x{h}) without adding effects.")
