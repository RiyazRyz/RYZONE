#if UNITY_EDITOR
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Structural preflight for the currently open MYSTERY WORLDS scene.
/// This checks scene wiring only; it cannot certify visual quality or gameplay.
/// </summary>
public sealed class MysteryWorldsLevel1ScenePreflightAudit : EditorWindow
{
    private Vector2 scroll;
    private string report = "Open the intended Level 1 scene, then run the preflight audit.";

    [MenuItem("MYSTERY WORLDS/Validation/Level 1 Scene Preflight")]
    private static void Open()
    {
        GetWindow<MysteryWorldsLevel1ScenePreflightAudit>("Level 1 Preflight");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Level 1 Scene Structural Preflight", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Run this after opening the intended Level 1 scene. The audit reports missing structural pieces; it does not create assets or certify HD visuals, gameplay, or Android performance.",
            MessageType.Info);

        if (GUILayout.Button("Run Scene Preflight", GUILayout.Height(30)))
            report = BuildReport();

        scroll = EditorGUILayout.BeginScrollView(scroll);
        EditorGUILayout.TextArea(report, GUILayout.ExpandHeight(true));
        EditorGUILayout.EndScrollView();

        if (GUILayout.Button("Copy Report"))
            EditorGUIUtility.systemCopyBuffer = report;
    }

    private static string BuildReport()
    {
        StringBuilder sb = new StringBuilder(2048);
        Scene scene = SceneManager.GetActiveScene();
        MonoBehaviour[] behaviours = Object.FindObjectsByType<MonoBehaviour>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);
        CharacterController[] characterControllers = Object.FindObjectsByType<CharacterController>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);
        Animator[] animators = Object.FindObjectsByType<Animator>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);
        MeshRenderer[] meshRenderers = Object.FindObjectsByType<MeshRenderer>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);
        Light[] lights = Object.FindObjectsByType<Light>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);

        int playerControllers = CountType(behaviours, "MysteryWorldsThirdPersonController");
        int cameras = CountType(behaviours, "MysteryWorldsThirdPersonCamera");
        int mobileHud = CountType(behaviours, "MysteryWorldsMobileTouchControls");
        int levelDirectors = CountType(behaviours, "MysteryWorldsLevel1Director");
        int encounterBridges = CountType(behaviours, "MysteryWorldsCreatureEncounterBridge");
        int creatureBrains = CountType(behaviours, "MysteryWorldsCreatureBrain");
        int saveSystems = CountType(behaviours, "MysteryWorldsLevel1SaveSystem");
        int spectatorCameras = CountType(behaviours, "MysteryWorldsSpectatorCamera");
        int worldMotion = CountType(behaviours, "MysteryWorldsWorldMotion");

        sb.AppendLine("MYSTERY WORLDS — LEVEL 1 SCENE PREFLIGHT");
        sb.AppendLine("Scene: " + (string.IsNullOrEmpty(scene.path) ? "(unsaved / no scene asset path)" : scene.path));
        sb.AppendLine("Scene loaded: " + scene.isLoaded);
        sb.AppendLine();
        sb.AppendLine("STRUCTURAL CHECKS");
        AddCheck(sb, scene.IsValid() && scene.isLoaded, "A valid loaded scene is open.");
        AddCheck(sb, playerControllers == 1, "Exactly one third-person player controller is present. Found: " + playerControllers);
        AddCheck(sb, characterControllers.Length >= 1, "At least one CharacterController is present. Found: " + characterControllers.Length);
        AddCheck(sb, animators.Length >= 1, "At least one Animator is present. Found: " + animators.Length);
        AddCheck(sb, cameras == 1 && Camera.main != null, "One third-person camera component and a Main Camera are present. Camera components: " + cameras);
        AddCheck(sb, mobileHud >= 1, "Mobile touch HUD is present. Found: " + mobileHud);
        AddCheck(sb, levelDirectors == 1, "Exactly one Level 1 progression director is present. Found: " + levelDirectors);
        AddCheck(sb, encounterBridges == 14, "Exactly 14 creature encounter bridges are present. Found: " + encounterBridges);
        AddCheck(sb, creatureBrains >= 14, "At least 14 creature AI brains are present. Found: " + creatureBrains);
        AddCheck(sb, saveSystems == 1, "Exactly one local Level 1 save system is present. Found: " + saveSystems);
        AddCheck(sb, spectatorCameras == 1, "Exactly one spectator camera component is present. Found: " + spectatorCameras);
        AddCheck(sb, Terrain.activeTerrains.Length >= 1, "At least one active Terrain is present. Found: " + Terrain.activeTerrains.Length);
        AddCheck(sb, meshRenderers.Length >= 1, "Scene has MeshRenderer content. Found: " + meshRenderers.Length);
        AddCheck(sb, lights.Length >= 1, "Scene has at least one Light. Found: " + lights.Length);
        AddCheck(sb, worldMotion >= 1, "Water/world motion component is present. Found: " + worldMotion);

        sb.AppendLine();
        sb.AppendLine("NON-RELIGIOUS ART NAME SCAN");
        int flaggedNames = ScanForbiddenArtNames(sb, scene);
        AddCheck(sb, flaggedNames == 0,
            flaggedNames == 0
                ? "No prohibited worship-place terms were found in scene object names."
                : "Review the " + flaggedNames + " flagged scene object name(s) listed above.");
        sb.AppendLine("Name scan only: it cannot recognise visual silhouettes or geometry. Inspect every structure, roofline, distant landmark, prop, texture, and background from the gameplay camera.");

        sb.AppendLine();
        sb.AppendLine("MANUAL REVIEW STILL REQUIRED");
        sb.AppendLine("- Confirm the 14 bridges are assigned to the correct unique step IDs in order; this audit only counts components.");
        sb.AppendLine("- Confirm all 14 creature prefabs have original approved models, rigs, animations, colliders, materials, and distinct encounter arenas.");
        sb.AppendLine("- Confirm the player Animator uses Speed, IsGrounded, and Jump, and that real clips are assigned.");
        sb.AppendLine("- Confirm the camera target, player references, mobile UI callbacks, save-system references, spectator references, and spawn/checkpoint points.");
        sb.AppendLine("- Confirm Step 15 Golden Egg is locked until all 14 encounters are completed.");
        sb.AppendLine("- Confirm only the player/creature actors and water animate; static scenery remains still.");
        sb.AppendLine("- Run Unity Play Mode tests, then build and profile on the target Android phone.");
        sb.AppendLine();
        sb.AppendLine("LIMITATION");
        sb.AppendLine("This is a structural checklist, not a compile test, gameplay test, visual realism assessment, licence review, or Android performance certification.");
        return sb.ToString();
    }

    private static int ScanForbiddenArtNames(StringBuilder sb, Scene scene)
    {
        string[] forbiddenTerms =
        {
            "temple", "mosque", "church", "shrine", "chapel", "altar",
            "gopuram", "minaret", "steeple", "spire", "sanctum",
            "pagoda", "prayer", "worship", "religious dome"
        };

        int flagged = 0;
        GameObject[] roots = scene.GetRootGameObjects();
        foreach (GameObject root in roots)
        {
            Transform[] transforms = root.GetComponentsInChildren<Transform>(true);
            foreach (Transform item in transforms)
            {
                if (item == null) continue;
                string objectName = item.name ?? string.Empty;
                string lowerName = objectName.ToLowerInvariant();
                foreach (string term in forbiddenTerms)
                {
                    if (lowerName.IndexOf(term, System.StringComparison.Ordinal) < 0)
                        continue;

                    flagged++;
                    sb.AppendLine("[REVIEW NAME] " + GetHierarchyPath(item) +
                        " — contains prohibited term: " + term);
                    break;
                }
            }
        }
        return flagged;
    }

    private static string GetHierarchyPath(Transform item)
    {
        string path = item.name;
        Transform parent = item.parent;
        while (parent != null)
        {
            path = parent.name + "/" + path;
            parent = parent.parent;
        }
        return path;
    }

    private static int CountType(MonoBehaviour[] behaviours, string typeName)
    {
        int count = 0;
        foreach (MonoBehaviour behaviour in behaviours)
            if (behaviour != null && behaviour.GetType().Name == typeName)
                count++;
        return count;
    }

    private static void AddCheck(StringBuilder sb, bool passed, string description)
    {
        sb.AppendLine((passed ? "[FOUND] " : "[MISSING / REVIEW] ") + description);
    }
}
#endif
