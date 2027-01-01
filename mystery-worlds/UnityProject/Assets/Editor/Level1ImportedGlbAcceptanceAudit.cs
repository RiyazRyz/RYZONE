#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Read-only structural audit for assets imported into the Level 1 GLB staging folder.
/// It does not modify imported assets or certify visual quality, rigging, or runtime use.
/// </summary>
public static class Level1ImportedGlbAcceptanceAudit
{
    private const string ImportRoot = "Assets/MysteryWorlds/Art/BlockoutImports";

    [MenuItem("MYSTERY WORLDS/Level 1/Audit Imported GLB Assets")]
    public static void RunAudit()
    {
        string[] guids = AssetDatabase.FindAssets("t:GameObject", new[] { ImportRoot });
        Array.Sort(guids, StringComparer.OrdinalIgnoreCase);

        var rows = new List<string>
        {
            "asset_path,status,mesh_count,renderer_count,missing_material_slots,notes"
        };
        int passed = 0;
        int warnings = 0;
        int failed = 0;

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject root = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (root == null)
                continue;

            int meshCount = 0;
            int rendererCount = 0;
            int missingMaterials = 0;
            var notes = new List<string>();
            Vector3 scale = root.transform.localScale;
            if (!IsFinite(scale.x) || !IsFinite(scale.y) || !IsFinite(scale.z) ||
                Mathf.Abs(scale.x) < 0.0001f || Mathf.Abs(scale.y) < 0.0001f ||
                Mathf.Abs(scale.z) < 0.0001f)
                notes.Add("root scale is non-finite or near zero");

            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            rendererCount = renderers.Length;
            foreach (Renderer renderer in renderers)
            {
                Mesh mesh = null;
                MeshFilter filter = renderer.GetComponent<MeshFilter>();
                SkinnedMeshRenderer skinned = renderer as SkinnedMeshRenderer;
                if (skinned != null)
                    mesh = skinned.sharedMesh;
                else if (filter != null)
                    mesh = filter.sharedMesh;

                if (mesh == null)
                {
                    notes.Add("renderer has no readable mesh reference");
                }
                else
                {
                    meshCount++;
                    if (mesh.vertexCount <= 0)
                        notes.Add("mesh has no vertices");
                    Bounds meshBounds = mesh.bounds;
                    if (!IsFinite(meshBounds.center) || !IsFinite(meshBounds.size) ||
                        meshBounds.size.sqrMagnitude <= 0.00000001f)
                        notes.Add("mesh bounds are empty or non-finite");
                }

                Bounds worldBounds = renderer.bounds;
                if (!IsFinite(worldBounds.center) || !IsFinite(worldBounds.size))
                    notes.Add("renderer world bounds are non-finite");

                Material[] materials = renderer.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                    if (materials[i] == null)
                        missingMaterials++;
            }

            if (rendererCount == 0 || meshCount == 0)
                notes.Add("no mesh renderer with a mesh was found");
            if (missingMaterials > 0)
                notes.Add("one or more material slots are empty");

            string status = notes.Count == 0 ? "PASS" :
                (meshCount == 0 || rendererCount == 0 ? "FAIL" : "WARN");
            if (status == "PASS") passed++;
            else if (status == "WARN") warnings++;
            else failed++;

            rows.Add(Csv(path) + "," + status + "," +
                meshCount.ToString(CultureInfo.InvariantCulture) + "," +
                rendererCount.ToString(CultureInfo.InvariantCulture) + "," +
                missingMaterials.ToString(CultureInfo.InvariantCulture) + "," +
                Csv(string.Join("; ", notes)));
            Debug.Log("[Level 1 GLB Audit] " + status + " " + path +
                " | meshes=" + meshCount + " | renderers=" + rendererCount +
                " | empty material slots=" + missingMaterials +
                (notes.Count == 0 ? "" : " | " + string.Join("; ", notes)));
        }

        string summary = "Imported GameObject assets: " + guids.Length +
            " | PASS: " + passed + " | WARN: " + warnings + " | FAIL: " + failed;
        Debug.Log("[Level 1 GLB Audit] " + summary +
            ". Structural checks only; visual quality, rigging, animation, licence and Android performance need separate review.");

        string output = EditorUtility.SaveFilePanel(
            "Save Level 1 GLB import audit report",
            Application.dataPath,
            "Level1_Imported_GLB_Audit.csv",
            "csv");
        if (!string.IsNullOrEmpty(output))
        {
            File.WriteAllLines(output, rows.ToArray());
            Debug.Log("[Level 1 GLB Audit] CSV report saved: " + output);
        }

        EditorUtility.DisplayDialog(
            "Level 1 GLB Import Audit",
            summary + "\n\nThis is a read-only structural check, not production approval. See Console for details.",
            "OK");
    }

    private static bool IsFinite(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value);
    }

    private static bool IsFinite(Vector3 value)
    {
        return IsFinite(value.x) && IsFinite(value.y) && IsFinite(value.z);
    }

    private static string Csv(string value)
    {
        return "\"" + (value ?? string.Empty).Replace("\"", "\"\"") + "\"";
    }
}
#endif
