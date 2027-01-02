"""Safety tests for the read-only Thornmaw overlap classifier.

Loads only overlap_count from the Blender script's AST, so these tests run
under system Python without importing Blender or opening/modifying a .blend.
"""
import ast
import pathlib
import unittest

SCRIPT = pathlib.Path(__file__).resolve().parents[1] / "scripts" / "thornmaw_bristle_surface_proposal.py"


def load_overlap_count():
    tree = ast.parse(SCRIPT.read_text(encoding="utf-8"), filename=str(SCRIPT))
    node = next(
        item for item in tree.body
        if isinstance(item, ast.FunctionDef) and item.name == "overlap_count"
    )
    isolated = ast.Module(body=[node], type_ignores=[])
    namespace = {}
    exec(compile(isolated, str(SCRIPT), "exec"), namespace)
    return namespace["overlap_count"]


class FakeTree:
    def __init__(self, result=None, error=None):
        self.result = result
        self.error = error

    def overlap(self, other):
        if self.error:
            raise self.error
        return self.result


class OverlapSafetyTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.overlap_count = staticmethod(load_overlap_count())

    def test_missing_tree_is_unknown_not_zero(self):
        self.assertIsNone(self.overlap_count({"tree": None}, {"tree": FakeTree([])}))

    def test_query_exception_is_unknown_not_zero(self):
        a = {"tree": FakeTree(error=RuntimeError("BVH query failed"))}
        b = {"tree": FakeTree([])}
        self.assertIsNone(self.overlap_count(a, b))

    def test_verified_no_overlap_returns_zero(self):
        a = {"tree": FakeTree([])}
        b = {"tree": FakeTree([])}
        self.assertEqual(self.overlap_count(a, b), 0)

    def test_verified_overlap_count_is_preserved(self):
        a = {"tree": FakeTree([("face-a", "face-b"), ("face-c", "face-d")])}
        b = {"tree": FakeTree([])}
        self.assertEqual(self.overlap_count(a, b), 2)


if __name__ == "__main__":
    unittest.main(verbosity=2)
