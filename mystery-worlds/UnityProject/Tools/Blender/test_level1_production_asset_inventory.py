"""Synthetic tests for the Level 1 production asset inventory."""
import ast
import importlib.util
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch

SCRIPT = Path(__file__).with_name("Level1_Production_Asset_Inventory.py")
SPEC = importlib.util.spec_from_file_location("level1_production_asset_inventory", SCRIPT)
INVENTORY = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(INVENTORY)


class ProductionAssetInventoryTests(unittest.TestCase):
    def test_level_one_creature_order_and_ids_are_stable(self):
        expected = [
            ("Thornmaw Boar", "thornmaw-boar", "ThornmawBoar"),
            ("Mirefang Crocodile", "mirefang-crocodile", "MirefangCrocodile"),
            ("Canopy Prowler", "canopy-prowler", "CanopyProwler"),
            ("Venomcrest Serpent", "venomcrest-serpent", "VenomcrestSerpent"),
            ("Stonehide Bear", "stonehide-bear", "StonehideBear"),
            ("Webveil Spider", "webveil-spider", "WebveilSpider"),
            ("Emberclaw Scorpion", "emberclaw-scorpion", "EmberclawScorpion"),
            ("Mistfang Wolf", "mistfang-wolf", "MistfangWolf"),
            ("Cliffstorm Eagle", "cliffstorm-eagle", "CliffstormEagle"),
            ("Rootbreaker Ram", "rootbreaker-ram", "RootbreakerRam"),
            ("Deepwater Guardian", "deepwater-guardian", "DeepwaterGuardian"),
            ("Nightglass Panther", "nightglass-panther", "NightglassPanther"),
            ("Ironback Monitor", "ironback-monitor", "IronbackMonitor"),
            ("Rock Titan", "rock-titan", "RockTitan"),
        ]
        self.assertEqual(list(INVENTORY.CREATURES), expected)
        ids = [row[1] for row in INVENTORY.CREATURES]
        self.assertEqual(len(ids), len(set(ids)))
        self.assertEqual(len(ids), 14)

    def test_golden_egg_is_step_fifteen_and_not_a_creature(self):
        with tempfile.TemporaryDirectory() as folder:
            root = Path(folder)
            with patch.object(INVENTORY, "CHARACTER_ROOT", root / "Characters"), patch.object(INVENTORY, "EGG_ROOT", root / "Rewards" / "GoldenEgg"), patch.object(INVENTORY, "STAGING_ROOT", root / "BlockoutImports"), patch.object(INVENTORY, "SCRIPT_DIR", root / "Blender"):
                rows = INVENTORY.inventory()
        self.assertEqual(len(rows), 15)
        self.assertEqual([row["step"] for row in rows], list(range(1, 16)))
        self.assertEqual(rows[-1]["asset_id"], "golden-egg")
        self.assertEqual(rows[-1]["step"], 15)
        self.assertNotIn("golden-egg", [row[1] for row in INVENTORY.CREATURES])

    def test_reports_missing_production_categories_and_present_staging_glb(self):
        with tempfile.TemporaryDirectory() as folder:
            root = Path(folder)
            character_root = root / "Characters"
            egg_root = root / "Rewards" / "GoldenEgg"
            staging_root = root / "BlockoutImports"
            scripts_root = root / "Blender"
            for path in (character_root, egg_root, staging_root, scripts_root):
                path.mkdir(parents=True, exist_ok=True)
            first_folder = character_root / "ThornmawBoar"
            first_folder.mkdir()
            (first_folder / "Boar.glb").write_bytes(b"model-candidate")
            (first_folder / "Boar_Source.blend").write_bytes(b"blender-scene")
            (staging_root / "ThornmawBoar_Blockout.glb").write_bytes(b"staging")
            (scripts_root / "ThornmawBoar_Blockout_Generator.py").write_text("# generator", encoding="utf-8")

            with patch.object(INVENTORY, "CHARACTER_ROOT", character_root), \
                 patch.object(INVENTORY, "EGG_ROOT", egg_root), \
                 patch.object(INVENTORY, "STAGING_ROOT", staging_root), \
                 patch.object(INVENTORY, "SCRIPT_DIR", scripts_root):
                rows = INVENTORY.inventory()

            self.assertEqual(len(rows), 15)
            boar = rows[0]
            self.assertTrue(boar["generator_source_present"])
            self.assertTrue(boar["staging_glb_present"])
            self.assertEqual(boar["production_categories"]["model_source"]["count"], 1)
            self.assertEqual(boar["production_categories"]["authoring_scene"]["count"], 1)
            self.assertIn("prefab", boar["missing_categories"])
            self.assertIn("material", boar["missing_categories"])
            self.assertIn("texture", boar["missing_categories"])
            self.assertEqual(rows[-1]["asset_id"], "golden-egg")
            self.assertIn("exact_reward_prefab", rows[-1]["missing_categories"])

    def test_staging_only_glb_never_counts_as_production_model(self):
        with tempfile.TemporaryDirectory() as folder:
            root = Path(folder)
            character_root = root / "Characters"
            egg_root = root / "Rewards" / "GoldenEgg"
            staging_root = root / "BlockoutImports"
            scripts_root = root / "Blender"
            for path in (character_root, egg_root, staging_root, scripts_root):
                path.mkdir(parents=True, exist_ok=True)
            (staging_root / "ThornmawBoar_Blockout.glb").write_bytes(b"staging-only")
            with patch.object(INVENTORY, "CHARACTER_ROOT", character_root), patch.object(INVENTORY, "EGG_ROOT", egg_root), patch.object(INVENTORY, "STAGING_ROOT", staging_root), patch.object(INVENTORY, "SCRIPT_DIR", scripts_root):
                rows = INVENTORY.inventory()

            boar = rows[0]
            self.assertTrue(boar["staging_glb_present"])
            self.assertEqual(boar["production_categories"]["model_source"]["count"], 0)
            self.assertIn("model_source", boar["missing_categories"])
            self.assertTrue(boar["status"].startswith("BLOCKED_MISSING_"))

    def test_all_level_one_generators_export_only_their_named_glb(self):
        names = [folder for _, _, folder in INVENTORY.CREATURES] + ["GoldenEgg"]
        for folder_name in names:
            with self.subTest(generator=folder_name):
                path = SCRIPT.parent / (folder_name + INVENTORY.GENERATOR_SUFFIX)
                self.assertTrue(path.is_file(), f"missing generator source: {path.name}")
                source = path.read_text(encoding="utf-8")
                tree = ast.parse(source, filename=str(path))
                calls = [
                    node for node in ast.walk(tree)
                    if isinstance(node, ast.Call)
                    and isinstance(node.func, ast.Attribute)
                    and node.func.attr == "gltf"
                    and isinstance(node.func.value, ast.Attribute)
                    and node.func.value.attr == "export_scene"
                ]
                self.assertEqual(len(calls), 1, "expected exactly one GLB export call")
                call = calls[0]
                keywords = {item.arg: item.value for item in call.keywords}
                self.assertEqual(ast.literal_eval(keywords["export_format"]), "GLB")
                self.assertIs(keywords["use_selection"].value, True)
                filepath = keywords["filepath"]
                self.assertIsInstance(filepath, ast.Name)
                expected_name = folder_name + "_Blockout.glb"
                declarations = [
                    node.value for node in ast.walk(tree)
                    if isinstance(node, ast.Assign)
                    and any(isinstance(target, ast.Name) and target.id == filepath.id for target in node.targets)
                ]
                # Export paths may be literal strings or pathlib expressions.
                # Validate the expected filename in the assigned expression source.
                declared_nodes = list(declarations)
                # Follow simple aliases such as out_path = EXPORT_PATH.
                for _ in range(4):
                    aliases = {
                        node.id for value in declared_nodes
                        if isinstance(value, ast.Name)
                        for node in [value]
                    }
                    if not aliases:
                        break
                    extra = [
                        node.value for node in ast.walk(tree)
                        if isinstance(node, ast.Assign)
                        and any(isinstance(target, ast.Name) and target.id in aliases for target in node.targets)
                    ]
                    if not extra:
                        break
                    declared_nodes.extend(extra)
                declared_text = "\n".join(ast.unparse(value) for value in declared_nodes)
                self.assertIn(expected_name, declared_text)

    def test_writes_csv_and_json_without_claiming_approval(self):
        rows = [{
            "step": 1, "asset": "Example", "asset_id": "example",
            "status": "BLOCKED", "missing_categories": ["prefab"],
            "generator_source_present": False, "staging_glb_present": False,
            "staging_glb_bytes": 0, "staging_glb_sha256": "",
            "production_folder": "fixture",
            "production_categories": {},
        }]
        with tempfile.TemporaryDirectory() as folder:
            csv_path, json_path = INVENTORY.write_reports(rows, Path(folder))
            self.assertTrue(csv_path.is_file())
            self.assertTrue(json_path.is_file())
            payload = json_path.read_text(encoding="utf-8")
            self.assertIn("not production approval", payload)
            self.assertIn("physical-device QA", payload)


if __name__ == "__main__":
    unittest.main(verbosity=2)
