"""Static contract tests for safe Level 1 Blender batch staging exports.

These tests do not execute Blender or create/approve production assets.
"""
import ast
from pathlib import Path
import re
import unittest

SCRIPT_DIR = Path(__file__).resolve().parent
BATCH_PATH = SCRIPT_DIR / "Level1_Blockout_Batch_Exporter.py"
EXPORT_PATTERN = re.compile(r"^\s*EXPORT_PATH\s*=.*$", re.MULTILINE)
LEGACY_PATTERN = re.compile(
    r"""^\s*out_path\s*=\s*out_dir\s*\+\s*['"]([^'"]+)['"]\s*$""",
    re.MULTILINE,
)


class BatchExporterContractTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.batch_source = BATCH_PATH.read_text(encoding="utf-8")
        cls.batch_tree = ast.parse(cls.batch_source, filename=str(BATCH_PATH))
        assignment = next(
            node for node in cls.batch_tree.body
            if isinstance(node, ast.Assign)
            and any(isinstance(target, ast.Name) and target.id == "GENERATORS" for target in node.targets)
        )
        cls.generators = ast.literal_eval(assignment.value)

    def test_exact_fifteen_unique_generator_entries(self):
        self.assertEqual(len(self.generators), 15)
        creatures = [item[0] for item in self.generators]
        filenames = [item[1] for item in self.generators]
        self.assertEqual(len(creatures), len(set(creatures)))
        self.assertEqual(len(filenames), len(set(filenames)))
        self.assertEqual(creatures[-1], "GoldenEgg")
        self.assertEqual(filenames[-1], "GoldenEgg_Blockout_Generator.py")

    def test_every_generator_has_exactly_one_supported_redirect(self):
        for creature, filename in self.generators:
            with self.subTest(creature=creature):
                path = SCRIPT_DIR / filename
                self.assertTrue(path.is_file(), f"missing generator: {filename}")
                source = path.read_text(encoding="utf-8")
                redirected, count = EXPORT_PATTERN.subn(
                    "EXPORT_PATH = '/staging/" + creature + "_Blockout.glb'",
                    source, count=1,
                )
                if count == 0:
                    redirected, count = LEGACY_PATTERN.subn(
                        "out_path = '/staging/" + creature + "_Blockout.glb'",
                        source, count=1,
                    )
                self.assertEqual(count, 1, "expected exactly one supported output-path declaration")
                self.assertIn(creature + "_Blockout.glb", redirected)
                self.assertNotIn("out_path = out_dir +", redirected)

    def test_executor_receives_generator_file_context(self):
        self.assertIn('"__name__": "__mw_blockout_generator__"', self.batch_source)
        self.assertIn('"__file__": str(source_path)', self.batch_source)
        self.assertIn('exec(compile(source, str(source_path), "exec"), namespace, namespace)', self.batch_source)

    def test_staging_output_is_separate_from_production_and_validated(self):
        self.assertIn('"BlockoutImports"', self.batch_source)
        self.assertIn("validate_glb(pending_output_path)", self.batch_source)
        self.assertIn("NOT PRODUCTION ASSETS", self.batch_source)
        self.assertIn("never writes into the production Characters", self.batch_source)

    def test_only_fresh_validated_pending_export_replaces_staging_file(self):
        self.assertIn("tempfile.NamedTemporaryFile", self.batch_source)
        self.assertIn("pending_output_path.is_file()", self.batch_source)
        self.assertIn("validate_glb(pending_output_path)", self.batch_source)
        self.assertIn("os.replace(str(pending_output_path), str(output_path))", self.batch_source)
        self.assertIn("pending_output_path.unlink(missing_ok=True)", self.batch_source)


if __name__ == "__main__":
    unittest.main(verbosity=2)
