#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Creates a first Unity prefab from an artist-imported Thornmaw Boar model.
/// Requires a real imported model. It never creates primitive placeholder art
/// and never overwrites an existing prefab.
/// </summary>
public static class ThornmawBoarPrefabBuilder
{
    private const string Root =
        "Assets/MysteryWorlds/Art/Characters/ThornmawBoar";
    private const string PrefabFolder = Root + "/Prefabs";
    private const string MaterialPath = Root + "/Materials/M_ThornmawBoar_URP.mat";
    private const string PrefabPath = PrefabFolder + "/PF_ThornmawBoar.prefab";

    [MenuItem("MYSTERY WORLDS/Creatures/Create Thornmaw Boar Prefab From Imported Model")]
    public static void Build()
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) != null)
        {
            Debug.LogWarning("Prefab already exists; refusing to overwrite: " + PrefabPath);
            return;
        }

        string[] modelGuids = AssetDatabase.FindAssets("ThornmawBoar t:Model", new[] { Root });
        var modelPaths = modelGuids
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(path => path.EndsWith(".fbx", System.StringComparison.OrdinalIgnoreCase) ||
                           path.EndsWith(".glb", System.StringComparison.OrdinalIgnoreCase))
            .ToArray();

        if (modelPaths.Length != 1)
        {
            Debug.LogWarning("Prefab not created. Expected exactly one imported model matching " +
                             "ThornmawBoar under " + Root + "; found " + modelPaths.Length +
                             ". Import and name the artist-approved model ThornmawBoar first.");
            return;
        }

        GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPaths[0]);
        if (model == null)
        {
            Debug.LogError("Imported model could not be loaded: " + modelPaths[0]);
            return;
        }

        bool hasSkinnedMesh = model.GetComponentsInChildren<SkinnedMeshRenderer>(true)
            .Any(renderer => renderer.sharedMesh != null);
        bool hasMesh = hasSkinnedMesh ||
                       model.GetComponentsInChildren<MeshFilter>(true)
                           .Any(filter => filter.sharedMesh != null);

        if (!hasMesh)
        {
            Debug.LogWarning("Prefab not created: imported model contains no usable mesh geometry.");
            return;
        }

        var instance = PrefabUtility.InstantiatePrefab(model) as GameObject;
        if (instance == null)
        {
            Debug.LogError("Could not instantiate imported model for prefab creation.");
            return;
        }

        instance.name = "PF_ThornmawBoar";
        Animator animator = instance.GetComponentInChildren<Animator>(true);
        if (animator == null)
        {
            animator = instance.AddComponent<Animator>();
            Debug.LogWarning("Added an Animator component without a controller. " +
                             "Assign and validate the quadruped controller after rig review.");
        }

        Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        if (material != null)
        {
            foreach (Renderer renderer in instance.GetComponentsInChildren<Renderer>(true))
            {
                var slots = renderer.sharedMaterials;
                bool changed = false;
                for (int i = 0; i < slots.Length; i++)
                {
                    if (slots[i] == null)
                    {
                        slots[i] = material;
                        changed = true;
                    }
                }
                if (changed) renderer.sharedMaterials = slots;
            }
        }
        else
        {
            Debug.LogWarning("URP material not found. Existing model materials were preserved.");
        }

        if (!AssetDatabase.IsValidFolder(PrefabFolder))
        {
            if (!AssetDatabase.IsValidFolder(Root))
                AssetDatabase.CreateFolder("Assets/MysteryWorlds/Art/Characters", "ThornmawBoar");
            AssetDatabase.CreateFolder(Root, "Prefabs");
        }

        GameObject saved = PrefabUtility.SaveAsPrefabAsset(instance, PrefabPath);
        Object.DestroyImmediate(instance);

        if (saved == null)
        {
            Debug.LogError("Prefab save failed: " + PrefabPath);
            return;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Created first Thornmaw Boar prefab from imported model: " + PrefabPath +
                  ". Rig, controller, colliders, bounds, materials, and in-game appearance " +
                  "still require manual review.");
    }
}
#endif
