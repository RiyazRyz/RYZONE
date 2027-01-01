from pathlib import Path
import json
import subprocess
import sys
import tempfile

SCRIPT = Path(__file__).with_name("prepare_thornmaw_delivery.py")


def run(root, *args):
    return subprocess.run([sys.executable, str(SCRIPT), "--delivery-root", str(root), *args],
                          text=True, capture_output=True, check=False)


with tempfile.TemporaryDirectory() as temp:
    root = Path(temp)
    (root / "source").mkdir()
    (root / "unity").mkdir()
    (root / "textures").mkdir()
    (root / "source" / "authoring.blend").write_bytes(b"editable source")
    (root / "unity" / "creature.fbx").write_bytes(b"model export")
    (root / "textures" / "basecolor.png").write_bytes(b"texture bytes")
    (root / "ThornmawBoar_SculptStarter.blend").write_bytes(b"staging must be ignored")
    result = run(root)
    assert result.returncode == 0, result.stdout + result.stderr
    assert "editable_source: 1" in result.stdout
    assert "unity_model_export: 1" in result.stdout
    assert "texture: 1" in result.stdout
    assert "staging_reference_or_blockout: 1" in result.stdout
    assert "ThornmawBoar_SculptStarter.blend" in result.stdout
    assert "not counted as production deliverables" in result.stdout
    assert not (root / "manifest.json").exists()
    print("PASS: read-only inventory hashes real handoff files and excludes staging starter names.")

with tempfile.TemporaryDirectory() as temp:
    root = Path(temp)
    (root / "source").mkdir()
    (root / "source" / "authoring.blend").write_bytes(b"real source")
    result = run(root, "--write-template")
    assert result.returncode == 0, result.stdout + result.stderr
    manifest_path = root / "manifest.json"
    original = manifest_path.read_bytes()
    data = json.loads(original)
    assert data["asset_id"] == "thornmaw-boar"
    assert data["provenance_evidence"] == []
    assert data["license"]["commercial_use"] is False
    assert data["source_files"][0]["path"] == "source/authoring.blend"
    again = run(root, "--write-template")
    assert again.returncode == 3, again.stdout + again.stderr
    assert manifest_path.read_bytes() == original
    print("PASS: template is deliberately non-approvable and existing manifest is never overwritten.")

print("LIMIT: fixture tests validate inventory/template safety only; no real artist delivery or rights are asserted.")
