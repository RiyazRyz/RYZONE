from pathlib import Path
import json
import subprocess
import sys
import tempfile

SCRIPT = Path(__file__).with_name("prepare_level1_artist_delivery.py")
IDS = (
    "thornmaw-boar", "mirefang-crocodile", "canopy-prowler",
    "venomcrest-serpent", "stonehide-bear", "webveil-spider",
    "emberclaw-scorpion", "mistfang-wolf", "cliffstorm-eagle",
    "rootbreaker-ram", "deepwater-guardian", "nightglass-panther",
    "ironback-monitor", "rock-titan", "golden-egg",
)


def run(root, *extra):
    return subprocess.run(
        [sys.executable, str(SCRIPT), "--delivery-root", str(root), *extra],
        text=True, capture_output=True, check=False,
    )


with tempfile.TemporaryDirectory() as temp:
    root = Path(temp)
    result = run(root)
    assert result.returncode == 1
    assert "checked: 15" in result.stdout
    assert "Structurally complete handoffs: 0/15" in result.stdout
    assert all(f"BLOCKED: {asset_id}" in result.stdout for asset_id in IDS)
    print("PASS: empty intake correctly blocks all 15 packages.")

with tempfile.TemporaryDirectory() as temp:
    root = Path(temp)
    folder = root / "thornmaw-boar"
    (folder / "Licences").mkdir(parents=True)
    for name in ("source.blend", "model.fbx", "creature.prefab", "hide.mat",
                 "albedo.png", "TB_Idle.anim", "creature.controller"):
        (folder / name).write_bytes(b"real-looking fixture bytes")
    (folder / "Licences/asset-provenance.json").write_text(
        json.dumps({"fixture": True}), encoding="utf-8"
    )
    result = run(root)
    assert "PREFLIGHT COMPLETE — HUMAN REVIEW REQUIRED: thornmaw-boar" in result.stdout
    assert result.returncode == 1  # other 14 packages remain blocked
    print("PASS: one complete-shaped handoff does not release the other 14 packages.")

with tempfile.TemporaryDirectory() as temp:
    root = Path(temp)
    folder = root / "thornmaw-boar"
    folder.mkdir(parents=True)
    (folder / "Thornmaw_AuthoringStarter.blend").write_bytes(b"starter")
    result = run(root)
    assert "missing non-empty deliverable category: editable_source" in result.stdout
    print("PASS: starter-labelled files cannot satisfy editable production source.")

with tempfile.TemporaryDirectory() as temp:
    root = Path(temp)
    folder = root / "golden-egg"
    (folder / "Licences").mkdir(parents=True)
    for name in ("source.blend", "egg.fbx", "egg.prefab", "egg.mat",
                 "albedo.png", "GE_Reveal.anim", "egg.controller"):
        (folder / name).write_bytes(b"fixture")
    (folder / "Licences/asset-provenance.json").write_text("{}", encoding="utf-8")
    result = run(root)
    assert "missing non-empty deliverable category: vfx_prefab" in result.stdout
    print("PASS: Golden Egg requires a separate reveal VFX prefab.")

with tempfile.TemporaryDirectory() as temp:
    root = Path(temp)
    report = root / "reports/intake.json"
    result = run(root, "--write-report", str(report))
    assert report.is_file()
    payload = json.loads(report.read_text(encoding="utf-8"))
    assert payload["packages_checked"] == 15
    assert payload["packages_structurally_complete"] == 0
    print("PASS: optional machine-readable report contains all 15 packages.")

print("LIMIT: synthetic fixtures test preflight logic only; no real asset or licence is approved.")
