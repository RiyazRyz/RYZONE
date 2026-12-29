using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>
/// Prepares a selected imported FBX for Unity Humanoid retargeting and
/// creates a prefab with an Animator. A real humanoid mesh and bone skeleton
/// must be supplied by a model artist; this tool cannot invent a production rig.
/// </summary>
public static class RiyzoneHumanoidRigSetup
{
    private const string OutputFolder = "Assets/MysteryWorlds/Characters";
    private const string ControllerPath = "Assets/MysteryWorlds/Animations/RIYZONE/RIYZONE.controller";

    [MenuItem("Tools/MYSTERY WORLDS/Prepare Selected RIYZONE FBX as Humanoid")]
    public static void PrepareSelectedFbx()
    {
        string assetPath = AssetDatabase.GetAssetPath(Selection.activeObject);
        if (string.IsNullOrEmpty(assetPath) || !assetPath.ToLowerInvariant().EndsWith(".fbx"))
        {
            EditorUtility.DisplayDialog("RIYZONE Humanoid Setup",
                "Select the original RIYZONE .fbx model asset in the Project window first.", "OK");
            return;
        }

        ModelImporter importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
        if (importer == null)
        {
            EditorUtility.DisplayDialog("RIYZONE Humanoid Setup",
                "The selected asset is not a supported FBX model.", "OK");
            return;
        }

        importer.animationType = ModelImporterAnimationType.Human;
        importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        importer.importAnimation = true;
        importer.SaveAndReimport();

        GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
        if (model == null)
        {
            Debug.LogError("RIYZONE setup: FBX reimport did not produce a model asset.");
            return;
        }

        GameObject instance = PrefabUtility.InstantiatePrefab(model) as GameObject;
        if (instance == null) instance = Object.Instantiate(model);
        instance.name = "RIYZONE_Humanoid";

        Animator animator = instance.GetComponent<Animator>();
        if (animator == null)
            animator = instance.AddComponent<Animator>();

        RuntimeAnimatorController controller =
            AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ControllerPath);
        if (controller != null)
            animator.runtimeAnimatorController = controller;

        if (!AssetDatabase.IsValidFolder("Assets/MysteryWorlds"))
            AssetDatabase.CreateFolder("Assets", "MysteryWorlds");
        if (!AssetDatabase.IsValidFolder(OutputFolder))
            AssetDatabase.CreateFolder("Assets/MysteryWorlds", "Characters");

        string prefabPath = OutputFolder + "/RIYZONE_Humanoid.prefab";
        PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);

        Avatar avatar = animator.avatar;
        if (avatar == null || !avatar.isValid || !avatar.isHuman)
        {
            Debug.LogWarning("RIYZONE FBX imported, but Unity did not validate a Humanoid Avatar. Open the model's Rig tab > Configure and fix the required bone mapping.");
            EditorUtility.DisplayDialog("RIYZONE Humanoid Setup",
                "Prefab saved, but Unity did not validate a Humanoid Avatar. Open the FBX Rig tab, choose Humanoid, click Configure, and correct the bone mapping.", "OK");
        }
        else
        {
            Debug.Log("RIYZONE Humanoid Avatar validated. Prefab saved to " + prefabPath);
            EditorUtility.DisplayDialog("RIYZONE Humanoid Setup",
                "Humanoid Avatar validated and prefab saved. Check materials, proportions, rig pose and animation retargeting in Unity before use.", "OK");
        }

        Object.DestroyImmediate(instance);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
    }

    [MenuItem("Tools/MYSTERY WORLDS/Prepare Selected RIYZONE FBX as Humanoid", true)]
    private static bool ValidateSelection()
    {
        string path = AssetDatabase.GetAssetPath(Selection.activeObject);
        return !string.IsNullOrEmpty(path) && path.ToLowerInvariant().EndsWith(".fbx");
    }
}
