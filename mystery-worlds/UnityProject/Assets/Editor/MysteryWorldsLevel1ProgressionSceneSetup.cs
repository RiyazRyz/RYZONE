#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// Idempotent helper for the currently open scene. It creates only the Level 1
/// progression manager and bridge; it does not create placeholder creatures or scenes.
/// </summary>
public static class MysteryWorldsLevel1ProgressionSceneSetup
{
    [MenuItem("Tools/MYSTERY WORLDS/Setup Level 1 Progression Manager")]
    public static void Setup()
    {
        MysteryWorldsLevel1Progression existing =
            Object.FindFirstObjectByType<MysteryWorldsLevel1Progression>(FindObjectsInactive.Include);

        if (existing != null)
        {
            if (existing.GetComponent<MysteryWorldsLevel1EncounterBridge>() == null)
            {
                Undo.AddComponent<MysteryWorldsLevel1EncounterBridge>(existing.gameObject);
                EditorUtility.SetDirty(existing.gameObject);
            }

            Selection.activeGameObject = existing.gameObject;
            EditorUtility.DisplayDialog("MYSTERY WORLDS",
                "Existing Level 1 progression manager found. Missing encounter bridge was added if needed. No duplicate manager was created.",
                "OK");
            return;
        }

        GameObject manager = new GameObject("MW_Level1_ProgressionManager");
        Undo.RegisterCreatedObjectUndo(manager, "Create Level 1 Progression Manager");
        manager.AddComponent<MysteryWorldsLevel1Progression>();
        manager.AddComponent<MysteryWorldsLevel1EncounterBridge>();
        Selection.activeGameObject = manager;
        EditorSceneManagerMarkDirty(manager);

        EditorUtility.DisplayDialog("MYSTERY WORLDS",
            "Level 1 progression manager and encounter bridge created in the currently open scene. Save the scene, then connect the encounter spawner and trusted combat victory event.",
            "OK");
    }

    private static void EditorSceneManagerMarkDirty(GameObject target)
    {
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(target.scene);
    }
}
#endif
