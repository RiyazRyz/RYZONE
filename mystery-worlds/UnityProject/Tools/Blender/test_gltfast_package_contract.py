#!/usr/bin/env python3
"""Verify the Unity project pins an Editor-capable glTF import package."""
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
MANIFEST = ROOT / "Packages/manifest.json"
VERSION_FILE = ROOT / "ProjectSettings/ProjectVersion.txt"
IMPORT_DOC = ROOT / "Docs/HD_ASSET_IMPORT_PIPELINE.md"


def main():
    manifest = json.loads(MANIFEST.read_text(encoding="utf-8"))
    dependencies = manifest.get("dependencies", {})
    assert dependencies.get("com.unity.cloud.gltfast") == "6.19.0", (
        "Unity glTFast must be pinned to 6.19.0"
    )

    version_text = VERSION_FILE.read_text(encoding="utf-8")
    prefix = "m_EditorVersion: "
    version_line = next((line for line in version_text.splitlines() if line.startswith(prefix)), None)
    assert version_line, "Unity Editor version is missing"
    version = version_line[len(prefix):].split("f", 1)[0]
    parts = tuple(int(part) for part in version.split("."))
    assert parts >= (6000, 0, 0), f"glTFast 6.19.0 requires Unity 6.0 LTS or newer; found {version}"

    docs = IMPORT_DOC.read_text(encoding="utf-8")
    for token in (
        "com.unity.cloud.gltfast",
        "6.19.0",
        "BlockoutImports",
        "Editor import",
        "have not yet been run",
    ):
        assert token in docs, f"Import pipeline documentation missing: {token}"

    print("PASS: Unity glTFast 6.19.0 dependency and Unity 6 compatibility declaration are present.")
    print("LIMIT: package download/resolution, Unity Editor import, and visual review are not run by this test.")


if __name__ == "__main__":
    main()
