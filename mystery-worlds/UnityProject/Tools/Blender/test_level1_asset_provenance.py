from pathlib import Path
import hashlib
import json
import subprocess
import sys
import tempfile

SCRIPT = Path(__file__).with_name("validate_level1_asset_provenance.py")


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def write_valid_package(root, asset_id="thornmaw-boar"):
    folder = root / "Assets/MysteryWorlds/Art/Characters/ThornmawBoar"
    (folder / "Licences").mkdir(parents=True)
    source = folder / "ThornmawBoar.blend"
    source.write_bytes(b"test source bytes")
    evidence = folder / "Licences/creator-declaration.txt"
    evidence.write_text("Original work by test creator; permitted game use.", encoding="utf-8")
    manifest = {
        "asset_id": asset_id,
        "creator": "Test Creator",
        "source_project": "Original Blender project",
        "license": {
            "name": "Original work - creator permission declaration",
            "commercial_use": True,
            "redistribution_in_game": True,
            "modification_allowed": True,
            "mobile_distribution": True,
            "attribution_required": False,
            "attribution_text": ""
        },
        "source_files": [{"path": "ThornmawBoar.blend", "sha256": digest(source)}],
        "provenance_evidence": [{
            "path": "Licences/creator-declaration.txt",
            "sha256": digest(evidence)
        }]
    }
    (folder / "Licences/asset-provenance.json").write_text(
        json.dumps(manifest), encoding="utf-8"
    )
    return folder


def run(unity_root):
    return subprocess.run(
        [sys.executable, str(SCRIPT), "--unity-root", str(unity_root)],
        text=True, capture_output=True, check=False
    )


with tempfile.TemporaryDirectory() as temp:
    root = Path(temp)
    write_valid_package(root)
    result = run(root)
    assert result.returncode == 1, result.stdout + result.stderr
    assert "BLOCKED: mirefang-crocodile" in result.stdout
    assert "BLOCKED: golden-egg" in result.stdout
    print("PASS: all 15 packages are required; a single valid package cannot pass the release audit.")

with tempfile.TemporaryDirectory() as temp:
    root = Path(temp)
    folder = write_valid_package(root)
    result = run(root)
    assert "BLOCKED: thornmaw-boar" not in result.stdout, result.stdout
    manifest_path = folder / "Licences/asset-provenance.json"
    data = json.loads(manifest_path.read_text(encoding="utf-8"))
    data["source_files"][0]["path"] = "../outside.blend"
    manifest_path.write_text(json.dumps(data), encoding="utf-8")
    result = run(root)
    assert "must not be absolute or traverse outside" in result.stdout, result.stdout
    print("PASS: valid manifest accepted structurally; path traversal rejected.")

with tempfile.TemporaryDirectory() as temp:
    root = Path(temp)
    folder = write_valid_package(root)
    source = folder / "ThornmawBoar.blend"
    source.write_bytes(b"changed source bytes")
    result = run(root)
    assert "SHA-256 mismatch" in result.stdout, result.stdout
    print("PASS: changed source bytes are detected by SHA-256.")


with tempfile.TemporaryDirectory() as temp:
    root = Path(temp)
    folder = write_valid_package(root)
    manifest_path = folder / "Licences/asset-provenance.json"
    data = json.loads(manifest_path.read_text(encoding="utf-8"))
    data["license"]["mobile_distribution"] = False
    manifest_path.write_text(json.dumps(data), encoding="utf-8")
    result = run(root)
    assert "license.mobile_distribution must be true" in result.stdout, result.stdout
    print("PASS: mobile distribution rights must be explicitly granted.")

print("LIMIT: fixture tests validate audit logic only; no actual Level 1 licence or ownership evidence is asserted.")
