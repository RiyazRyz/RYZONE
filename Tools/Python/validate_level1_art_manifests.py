#!/usr/bin/env python3
"""Validate Level 1 artist-delivery manifests and file integrity.

This checks manifest structure, safe relative paths, file presence, and SHA-256.
It does NOT establish authorship, licence validity, visual quality, or Unity approval.
"""
from __future__ import annotations

import argparse
import hashlib
import json
import re
import sys
from pathlib import Path

ASSET_IDS = [
    "thornmaw-boar", "mirefang-crocodile", "canopy-prowler",
    "venomcrest-serpent", "stonehide-bear", "webveil-spider",
    "emberclaw-scorpion", "mistfang-wolf", "cliffstorm-eagle",
    "rootbreaker-ram", "deepwater-guardian", "nightglass-panther",
    "ironback-monitor", "rock-titan", "golden-egg",
]
REQUIRED = {
    "asset_id", "asset_name", "delivery_version", "creator_or_rights_holder",
    "creation_method", "source_or_contract_reference", "license_name_and_version",
    "commercial_use_allowed", "modification_allowed",
    "redistribution_inside_game_allowed", "mobile_distribution_allowed",
    "attribution_required", "attribution_text", "restrictions", "files",
    "evidence_files", "submitted_by", "submission_date_utc",
}
BOOL_FIELDS = (
    "commercial_use_allowed", "modification_allowed",
    "redistribution_inside_game_allowed", "mobile_distribution_allowed",
)
HEX_SHA256 = re.compile(r"^[0-9a-fA-F]{64}$")


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def safe_file(root: Path, relative: str, label: str, errors: list[str]) -> Path | None:
    if not isinstance(relative, str) or not relative.strip():
        errors.append(f"{label}: path must be a non-empty string")
        return None
    candidate = (root / relative).resolve()
    try:
        candidate.relative_to(root.resolve())
    except ValueError:
        errors.append(f"{label}: path escapes the asset folder: {relative}")
        return None
    if not candidate.is_file():
        errors.append(f"{label}: file is missing: {relative}")
        return None
    return candidate


def validate_asset(asset_dir: Path, expected_id: str) -> list[str]:
    errors: list[str] = []
    manifest_path = asset_dir / "manifest.json"
    if not manifest_path.is_file():
        return [f"{expected_id}: manifest.json missing"]
    try:
        data = json.loads(manifest_path.read_text(encoding="utf-8"))
    except (OSError, json.JSONDecodeError) as exc:
        return [f"{expected_id}: cannot read manifest.json: {exc}"]
    if not isinstance(data, dict):
        return [f"{expected_id}: manifest root must be a JSON object"]

    missing = sorted(REQUIRED - data.keys())
    if missing:
        errors.append(f"{expected_id}: missing fields: {', '.join(missing)}")
    if data.get("asset_id") != expected_id:
        errors.append(f"{expected_id}: asset_id does not match folder")
    if data.get("creation_method") not in {
        "original", "commissioned", "third_party_licensed"
    }:
        errors.append(f"{expected_id}: invalid creation_method")
    for field in (
        "asset_name", "delivery_version", "creator_or_rights_holder",
        "source_or_contract_reference", "license_name_and_version",
        "submitted_by", "submission_date_utc",
    ):
        if not isinstance(data.get(field), str) or not data[field].strip():
            errors.append(f"{expected_id}: {field} must be a verified non-empty string")
    date_value = data.get("submission_date_utc", "")
    if isinstance(date_value, str) and date_value.strip():
        try:
            from datetime import datetime
            datetime.fromisoformat(date_value.replace("Z", "+00:00"))
        except ValueError:
            errors.append(f"{expected_id}: submission_date_utc must be ISO-8601")
    for field in BOOL_FIELDS:
        if not isinstance(data.get(field), bool):
            errors.append(f"{expected_id}: {field} must be true or false")
    if not isinstance(data.get("files"), list) or not data.get("files"):
        errors.append(f"{expected_id}: files must be a non-empty array")
    else:
        for index, item in enumerate(data["files"]):
            label = f"{expected_id}: files[{index}]"
            if not isinstance(item, dict):
                errors.append(f"{label} must be an object")
                continue
            file_path = safe_file(asset_dir, item.get("path"), label, errors)
            recorded = item.get("sha256", "")
            if not isinstance(item.get("role"), str) or not item["role"].strip():
                errors.append(f"{label}: role must be a non-empty string")
            if not isinstance(recorded, str) or not HEX_SHA256.fullmatch(recorded):
                errors.append(f"{label}: sha256 must contain 64 hexadecimal characters")
            elif file_path and sha256(file_path).lower() != recorded.lower():
                errors.append(f"{label}: SHA-256 mismatch")
    evidence = data.get("evidence_files")
    if not isinstance(evidence, list) or not evidence:
        errors.append(f"{expected_id}: evidence_files must list actual rights/provenance evidence")
    else:
        for index, entry in enumerate(evidence):
            label = f"{expected_id}: evidence_files[{index}]"
            if not isinstance(entry, dict):
                errors.append(f"{label} must be an object containing path and sha256")
                continue
            evidence_path = safe_file(asset_dir, entry.get("path"), label, errors)
            recorded = entry.get("sha256", "")
            if not isinstance(recorded, str) or not HEX_SHA256.fullmatch(recorded):
                errors.append(
                    f"{label}: sha256 must contain 64 hexadecimal characters"
                )
            elif evidence_path and sha256(evidence_path).lower() != recorded.lower():
                errors.append(f"{label}: SHA-256 mismatch")

    if not isinstance(data.get("attribution_required"), bool):
        errors.append(f"{expected_id}: attribution_required must be true or false")
    if not isinstance(data.get("attribution_text"), str):
        errors.append(f"{expected_id}: attribution_text must be a string")
    if not isinstance(data.get("restrictions"), list) or not all(
        isinstance(item, str) for item in data.get("restrictions", [])
    ):
        errors.append(f"{expected_id}: restrictions must be an array of strings")

    # Evidence integrity is checked here; legal sufficiency still requires human review.
    # A valid checksum proves file integrity, not that the evidence grants the declared rights.
    return errors


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("delivery_root", type=Path, help="Folder containing the 15 asset-ID folders")
    args = parser.parse_args()
    root = args.delivery_root.resolve()
    if not root.is_dir():
        print(f"ERROR: delivery root is not a directory: {root}")
        return 2

    errors: list[str] = []
    checked = 0
    for asset_id in ASSET_IDS:
        asset_dir = root / asset_id
        if not asset_dir.is_dir():
            errors.append(f"{asset_id}: asset folder missing")
            continue
        checked += 1
        errors.extend(validate_asset(asset_dir, asset_id))

    print(f"Asset folders checked: {checked}/{len(ASSET_IDS)}")
    print(f"Validation errors: {len(errors)}")
    for error in errors:
        print(f"ERROR: {error}")
    if errors:
        print("RESULT: FAIL — delivery is incomplete or needs correction.")
        return 1
    print("RESULT: STRUCTURE_AND_INTEGRITY_PASS — rights, art quality, Unity, and device approval remain separate reviews.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
