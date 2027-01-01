#!/usr/bin/env python3
"""Source-contract tests for humanoid vs generic character model import defaults."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
PROCESSOR = ROOT / "Assets/Editor/MysteryWorldsMobileAssetImportProcessor.cs"


def has_segment(path: str, segment: str) -> bool:
    parts = path.replace("\\", "/").split("/")
    return any(part.casefold() == segment.casefold() for part in parts)


def is_humanoid(path: str) -> bool:
    return has_segment(path, "Player") or has_segment(path, "Hero")


def test_path_classification():
    assert is_humanoid("Assets/MysteryWorlds/Art/Characters/Player/Source/Hero.fbx")
    assert is_humanoid("Assets/MysteryWorlds/Art/Characters/HERO/Source/Hero.fbx")
    assert not is_humanoid("Assets/MysteryWorlds/Art/Characters/Creatures/ThornmawBoar/Boar.fbx")
    assert not is_humanoid("Assets/MysteryWorlds/Art/Characters/Creatures/VenomcrestSerpent/Serpent.fbx")
    assert not is_humanoid("Assets/MysteryWorlds/Art/Characters/NPC/Guide.fbx")
    assert not is_humanoid("Assets/MysteryWorlds/Art/Characters/PlayerLike/Creature.fbx")


def test_unity_importer_source_contract():
    source = PROCESSOR.read_text(encoding="utf-8")
    required = (
        'private const string CharacterRoot = "Assets/MysteryWorlds/Art/Characters/";',
        "IsHumanoidCharacterPath(assetPath)",
        "ModelImporterAnimationType.Human",
        "ModelImporterAnimationType.Generic",
        "ModelImporterAvatarSetup.CreateFromThisModel",
        "ModelImporterAvatarSetup.NoAvatar",
        'HasPathSegment(path, "Player") || HasPathSegment(path, "Hero")',
        "StringComparison.OrdinalIgnoreCase",
        "public override uint GetVersion() => 3;",
    )
    missing = [token for token in required if token not in source]
    assert not missing, f"Importer source contract missing: {missing}"


if __name__ == "__main__":
    test_path_classification()
    test_unity_importer_source_contract()
    print("PASS: humanoid paths are explicit; creature/NPC paths remain Generic.")
    print("LIMIT: source-contract test only; Unity ModelImporter execution is not run here.")
