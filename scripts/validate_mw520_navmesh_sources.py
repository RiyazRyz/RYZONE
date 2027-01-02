#!/usr/bin/env python3
"""Static contract checks for the V5.20 Unity NavMesh source.

This is deliberately NOT a Unity compiler or runtime test.
"""
from pathlib import Path
import re
import sys

ROOT = Path(__file__).resolve().parents[1]
BAKER = ROOT / "mystery-worlds/UnityStarter/Assets/Editor/MW520NavMeshBaker.cs"
LOADER = ROOT / "mystery-worlds/UnityStarter/Assets/Scripts/MW520NavMeshRuntimeLoader.cs"
GUIDE = ROOT / "mystery-worlds/UnityStarter/MW520_NAVMESH_BAKE_GUIDE.md"
ENVIRONMENT = ROOT / "scripts/MYSTERY_WORLDS_Environment_V5_20.py"

errors = []

def require(condition, message):
    if not condition:
        errors.append(message)

for path in (BAKER, LOADER, GUIDE, ENVIRONMENT):
    require(path.is_file(), f"Missing required file: {path.relative_to(ROOT)}")

if not errors:
    baker = BAKER.read_text(encoding="utf-8")
    loader = LOADER.read_text(encoding="utf-8")
    guide = GUIDE.read_text(encoding="utf-8")
    environment = ENVIRONMENT.read_text(encoding="utf-8")

    # Basic source integrity checks (comments and string literals excluded for braces).
    def balanced_braces(source, label):
        # Small lexer: ignore braces inside comments and quoted strings/chars.
        depth = 0
        i = 0
        state = "code"
        while i < len(source):
            ch = source[i]
            nxt = source[i + 1] if i + 1 < len(source) else ""
            if state == "code":
                if ch == "/" and nxt == "/":
                    state = "line_comment"; i += 2; continue
                if ch == "/" and nxt == "*":
                    state = "block_comment"; i += 2; continue
                if ch == '"':
                    state = "string"; i += 1; continue
                if ch == "'":
                    state = "char"; i += 1; continue
                if ch == "{":
                    depth += 1
                elif ch == "}":
                    depth -= 1
                    if depth < 0:
                        errors.append(f"{label}: closing brace without opening brace")
                        return
            elif state == "line_comment":
                if ch == "\\n":
                    state = "code"
            elif state == "block_comment":
                if ch == "*" and nxt == "/":
                    state = "code"; i += 2; continue
            elif state in ("string", "char"):
                quote = '"' if state == "string" else "'"
                if ch == "\\\\":
                    i += 2; continue
                if ch == quote:
                    state = "code"
            i += 1
        require(state != "block_comment", f"{label}: unterminated block comment")
        require(state not in ("string", "char"), f"{label}: unterminated quoted literal")
        require(depth == 0, f"{label}: unbalanced braces ({depth})")

    balanced_braces(baker, "NavMesh baker")
    balanced_braces(loader, "Runtime loader")

    require("#if UNITY_EDITOR" in baker and "#endif" in baker,
            "Editor-only baker must be guarded by UNITY_EDITOR")
    require("NavMeshBuilder.BuildNavMeshData" in baker,
            "Baker must call Unity NavMeshBuilder.BuildNavMeshData")
    require("AssetDatabase.GenerateUniqueAssetPath(OutputAsset)" in baker,
            "Baker must choose a non-destructive unique NavMesh asset path")
    require("AssetDatabase.CreateAsset(data, outputAssetPath)" in baker,
            "Baker must persist generated NavMeshData at the unique asset path")
    require("AssetDatabase.DeleteAsset(OutputAsset)" not in baker,
            "Baker must not delete a previously generated NavMesh asset")
    require("loader.Data = data" in baker,
            "Baker must assign the generated data to the runtime loader")
    require('"MW520_NavMesh_Runtime"' in baker,
            "Baker must create/find the documented runtime loader object")
    for excluded in ("canopy", "grassclump", "forestbush", "navigation_reference", "forestlake"):
        require(excluded in baker, f"Baker missing geometry exclusion: {excluded}")

    require("NavMesh.AddNavMeshData(navMeshData)" in loader,
            "Runtime loader must register its NavMeshData")
    require("instance.Remove()" in loader,
            "Runtime loader must unregister NavMeshData")
    require("if (isActiveAndEnabled && Application.isPlaying)" in loader,
            "Runtime loader must handle data assigned after OnEnable in Play Mode")
    require("if (!instance.valid)" in loader,
            "Runtime loader must guard duplicate registration/removal")

    require("Unity Editor compilation: **not run**" in guide,
            "Guide must disclose Unity compilation is unverified")
    require('CONFIG = {' in environment and '"terrain_size": 100.0' in environment,
            "Environment generator must retain the configured Level 1 terrain scale")
    require("def create_terrain()" in environment and "def generate_trees()" in environment,
            "Environment generator must include terrain and tree generation")
    require("def generate_rocks()" in environment and "def generate_bushes_and_grass()" in environment,
            "Environment generator must include rocks, bushes and grass")
    require('"texture_baking": "NOT_IMPLEMENTED"' in environment,
            "Environment report must not claim texture baking is implemented")
    require('REPORT["production_ready"] = False' in environment,
            "Environment generator must not self-certify as production-ready")
    require("complete importable Unity project" in guide,
            "Guide must disclose missing Unity project metadata")

if errors:
    print("MW520 NAVMESH STATIC CHECK: FAIL")
    for error in errors:
        print(" -", error)
    sys.exit(1)

print("MW520 NAVMESH STATIC CHECK: PASS")
print("Validated source contracts, file presence, braces, geometry exclusions, loader lifecycle and honest verification notes.")
print("LIMITATION: This is static source validation only; Unity compilation, scene bake and runtime traversal remain untested.")
