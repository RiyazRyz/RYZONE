from pathlib import Path
import sys

root = Path(__file__).resolve().parents[2]
audit = root / "Assets/Editor/Level1ImportedGlbAcceptanceAudit.cs"
if not audit.is_file():
    print("FAIL: Unity imported-GLB acceptance audit is missing")
    sys.exit(1)

source = audit.read_text(encoding="utf-8")
required = (
    'Assets/MysteryWorlds/Art/BlockoutImports',
    'MYSTERY WORLDS/Level 1/Audit Imported GLB Assets',
    'AssetDatabase.FindAssets("t:GameObject"',
    'AssetDatabase.LoadAssetAtPath<GameObject>',
    'GetComponentsInChildren<Renderer>(true)',
    'SkinnedMeshRenderer',
    'MeshFilter',
    'mesh.vertexCount',
    'mesh.bounds',
    'renderer.bounds',
    'renderer.sharedMaterials',
    'EditorUtility.SaveFilePanel',
    'File.WriteAllLines',
    'private static bool IsFinite(float value)',
    'private static string Csv(string value)',
)
missing = [token for token in required if token not in source]
if missing:
    print("FAIL: missing audit contract tokens:", ", ".join(missing))
    sys.exit(1)

if 'AssetDatabase.ImportAsset' in source or 'AssetDatabase.CreateAsset' in source:
    print("FAIL: audit must remain read-only and must not import/create assets")
    sys.exit(1)

print(f"OK: Unity imported-GLB audit contains {len(required)} structural/read-only contract checks.")
print("LIMIT: static source contract only; Unity Editor execution and imported asset inspection are not tested.")
