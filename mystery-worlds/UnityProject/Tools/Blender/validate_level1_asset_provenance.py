"""Strict provenance/licence intake audit for all Level 1 art packages.

A manifest is evidence to review, not legal advice or automatic licence approval.
Every referenced file is SHA-256 checked and must remain inside its asset folder.
"""
from pathlib import Path
import argparse
import hashlib
import json
import re
import sys

CREATURES = (
    ("thornmaw-boar", "ThornmawBoar"),
    ("mirefang-crocodile", "MirefangCrocodile"),
    ("canopy-prowler", "CanopyProwler"),
    ("venomcrest-serpent", "VenomcrestSerpent"),
    ("stonehide-bear", "StonehideBear"),
    ("webveil-spider", "WebveilSpider"),
    ("emberclaw-scorpion", "EmberclawScorpion"),
    ("mistfang-wolf", "MistfangWolf"),
    ("cliffstorm-eagle", "CliffstormEagle"),
    ("rootbreaker-ram", "RootbreakerRam"),
    ("deepwater-guardian", "DeepwaterGuardian"),
    ("nightglass-panther", "NightglassPanther"),
    ("ironback-monitor", "IronbackMonitor"),
    ("rock-titan", "RockTitan"),
)
MANIFEST_RELATIVE = Path("Licences") / "asset-provenance.json"
SHA256_RE = re.compile(r"^[0-9a-f]{64}$")


def sha256(path):
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def validate_manifest(asset_id, asset_root):
    manifest_path = asset_root / MANIFEST_RELATIVE
    errors = []
    if not manifest_path.is_file():
        return [f"missing provenance manifest: {manifest_path.as_posix()}"]

    try:
        data = json.loads(manifest_path.read_text(encoding="utf-8"))
    except (OSError, UnicodeError, json.JSONDecodeError) as exc:
        return [f"cannot read valid JSON manifest: {exc}"]

    if not isinstance(data, dict):
        return ["manifest root must be a JSON object"]

    for key in ("asset_id", "creator", "source_project"):
        if not isinstance(data.get(key), str) or not data[key].strip():
            errors.append(f"missing required non-empty field: {key}")
    if data.get("asset_id") != asset_id:
        errors.append(f"asset_id must exactly equal {asset_id!r}")

    licence = data.get("license")
    if not isinstance(licence, dict):
        errors.append("license must be an object")
        licence = {}
    if not isinstance(licence.get("name"), str) or not licence["name"].strip():
        errors.append("license.name must state the exact licence or original-work basis")
    for key in ("commercial_use", "redistribution_in_game", "modification_allowed",
                "mobile_distribution", "attribution_required"):
        if not isinstance(licence.get(key), bool):
            errors.append(f"license.{key} must be true or false")
        elif key in ("commercial_use", "redistribution_in_game", "modification_allowed",
                      "mobile_distribution") and not licence[key]:
            errors.append(f"license.{key} must be true for the planned game use")
    if licence.get("attribution_required") is True:
        if not isinstance(licence.get("attribution_text"), str) or not licence["attribution_text"].strip():
            errors.append("license.attribution_text is required when attribution_required is true")

    files = data.get("source_files")
    if not isinstance(files, list) or not files:
        errors.append("source_files must contain at least one source file with SHA-256")
        files = []
    for index, item in enumerate(files):
        label = f"source_files[{index}]"
        if not isinstance(item, dict):
            errors.append(f"{label} must be an object")
            continue
        rel = item.get("path")
        digest = item.get("sha256")
        if not isinstance(rel, str) or not rel.strip():
            errors.append(f"{label}.path must be a non-empty relative path")
            continue
        relative = Path(rel)
        if relative.is_absolute() or ".." in relative.parts:
            errors.append(f"{label}.path must not be absolute or traverse outside the asset folder")
            continue
        target = (asset_root / relative).resolve()
        try:
            target.relative_to(asset_root.resolve())
        except ValueError:
            errors.append(f"{label}.path resolves outside the asset folder")
            continue
        if not target.is_file():
            errors.append(f"{label} file is missing: {rel}")
            continue
        if not isinstance(digest, str) or not SHA256_RE.fullmatch(digest):
            errors.append(f"{label}.sha256 must be a 64-character lowercase SHA-256")
        elif sha256(target) != digest:
            errors.append(f"{label} SHA-256 mismatch: {rel}")

    evidence = data.get("provenance_evidence")
    if not isinstance(evidence, list) or not evidence:
        errors.append("provenance_evidence must reference creator/licence/ownership evidence")
    else:
        for index, item in enumerate(evidence):
            label = f"provenance_evidence[{index}]"
            if not isinstance(item, dict):
                errors.append(f"{label} must be an object")
                continue
            rel = item.get("path")
            digest = item.get("sha256")
            if not isinstance(rel, str) or not rel.strip():
                errors.append(f"{label}.path must be a non-empty relative path")
                continue
            relative = Path(rel)
            if relative.is_absolute() or ".." in relative.parts:
                errors.append(f"{label}.path must not be absolute or traverse outside the asset folder")
                continue
            target = (asset_root / relative).resolve()
            try:
                target.relative_to(asset_root.resolve())
            except ValueError:
                errors.append(f"{label}.path resolves outside the asset folder")
                continue
            if not target.is_file():
                errors.append(f"{label} evidence file is missing: {rel}")
                continue
            if not isinstance(digest, str) or not SHA256_RE.fullmatch(digest):
                errors.append(f"{label}.sha256 must be a 64-character lowercase SHA-256")
            elif sha256(target) != digest:
                errors.append(f"{label} evidence SHA-256 mismatch: {rel}")

    return errors


def audit(unity_root):
    art_root = unity_root / "Assets" / "MysteryWorlds" / "Art"
    packages = [(asset_id, art_root / "Characters" / folder)
                for asset_id, folder in CREATURES]
    packages.append(("golden-egg", art_root / "Rewards" / "GoldenEgg"))
    failures = []
    for asset_id, folder in packages:
        issues = validate_manifest(asset_id, folder)
        if issues:
            failures.append((asset_id, issues))
    return packages, failures


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--unity-root", type=Path,
                        default=Path(__file__).resolve().parents[2],
                        help="Unity project root (contains Assets/)")
    args = parser.parse_args()
    packages, failures = audit(args.unity_root.resolve())
    print(f"Level 1 provenance packages checked: {len(packages)}")
    for asset_id, issues in failures:
        print(f"BLOCKED: {asset_id}")
        for issue in issues:
            print(f"  - {issue}")
    passed = len(packages) - len(failures)
    print(f"Manifests passing structural/hash checks: {passed}/{len(packages)}")
    print("NOTE: This verifies declared fields and file hashes only; a human must review ownership, licence terms, attribution, and permitted distribution.")
    if failures:
        print("FAIL: Level 1 art provenance intake is incomplete.")
        return 1
    print("PASS: all Level 1 provenance manifests are structurally complete; legal review is still required.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
