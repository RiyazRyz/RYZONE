#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

/// <summary>
/// Read-only preflight for the authored Level 1 Unity scene.
/// It inspects the open scene and project assets; it does not create, move,
/// rename, repair, or modify scene objects or assets.
/// </summary>
public sealed class MysteryWorldsLevel1SceneReadinessAudit : EditorWindow
{
    [Serializable]
    private sealed class AuditReport
    {
        public string auditName = "MYSTERY WORLDS Level 1 Scene Readiness";
        public string status;
        public string scenePath;
        public bool sceneSaved;
        public string renderPipeline;
        public int terrainCount;
        public int cameraCount;
        public int directionalLightCount;
        public int playerControllerCount;
        public int characterControllerCount;
        public int animatorCount;
        public int mobileControlsCount;
        public int creatureControllerCount;
        public int rootObjectCount;
        public List<string> findings = new List<string>();
        public List<string> blockers = new List<string>();
        public string productionApproval = "NOT_GRANTED";
    }

    private AuditReport lastReport;

    [MenuItem("MYSTERY WORLDS/Validation/Level 1 Scene Readiness Audit")]
    private static void Open()
    {
        GetWindow<MysteryWorldsLevel1SceneReadinessAudit>("Level 1 Scene Audit");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Level 1 Scene Readiness", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Read-only inspection of the currently open scene. This audit does not generate a forest, player, camera, terrain, lighting, or placeholder assets.",
            MessageType.Info);

        if (GUILayout.Button("Run Read-only Scene Audit"))
        {
            lastReport = BuildReport();
            Repaint();
        }

        if (lastReport == null) return;

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Status: " + lastReport.status, EditorStyles.boldLabel);
        EditorGUILayout.LabelField("Scene: " + (string.IsNullOrEmpty(lastReport.scenePath) ? "(unsaved)" : lastReport.scenePath));
        EditorGUILayout.LabelField("Terrain: " + lastReport.terrainCount +
            " | Cameras: " + lastReport.cameraCount +
            " | Directional lights: " + lastReport.directionalLightCount);
        EditorGUILayout.LabelField("Player controllers: " + lastReport.playerControllerCount +
            " | Character controllers: " + lastReport.characterControllerCount);
        EditorGUILayout.LabelField("Animators: " + lastReport.animatorCount +
            " | Mobile controls: " + lastReport.mobileControlsCount);
        EditorGUILayout.LabelField("Creature controllers: " + lastReport.creatureControllerCount);

        if (lastReport.blockers.Count > 0)
        {
            EditorGUILayout.LabelField("Blockers", EditorStyles.boldLabel);
            foreach (string item in lastReport.blockers)
                EditorGUILayout.HelpBox(item, MessageType.Warning);
        }

        if (lastReport.findings.Count > 0)
        {
            EditorGUILayout.LabelField("Findings", EditorStyles.boldLabel);
            foreach (string item in lastReport.findings)
                EditorGUILayout.LabelField("• " + item, EditorStyles.wordWrappedLabel);
        }

        if (GUILayout.Button("Save JSON Report"))
        {
            string directory = "Assets/MysteryWorlds/Reports";
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, "Level1_Scene_Readiness_Audit.json");
            File.WriteAllText(path, JsonUtility.ToJson(lastReport, true));
            AssetDatabase.Refresh();
            EditorUtility.RevealInFinder(path);
        }
    }

    private static AuditReport BuildReport()
    {
        var report = new AuditReport();
        Scene scene = SceneManager.GetActiveScene();
        report.scenePath = scene.path;
        report.sceneSaved = !string.IsNullOrEmpty(scene.path);
        report.rootObjectCount = scene.IsValid() ? scene.rootCount : 0;

        RenderPipelineAsset pipeline = GraphicsSettings.currentRenderPipeline;
        report.renderPipeline = pipeline != null ? pipeline.GetType().Name : "Built-in Render Pipeline";
        report.findings.Add("Render pipeline: " + report.renderPipeline);

        if (!scene.IsValid())
            report.blockers.Add("No valid active scene is open.");
        if (!report.sceneSaved)
            report.blockers.Add("The active scene is not saved to a project asset.");

        if (scene.IsValid())
        {
            GameObject[] roots = scene.GetRootGameObjects();
            foreach (GameObject root in roots)
            {
                Terrain[] terrains = root.GetComponentsInChildren<Terrain>(true);
                Camera[] cameras = root.GetComponentsInChildren<Camera>(true);
                Light[] lights = root.GetComponentsInChildren<Light>(true);
                Animator[] animators = root.GetComponentsInChildren<Animator>(true);
                MonoBehaviour[] behaviours = root.GetComponentsInChildren<MonoBehaviour>(true);

                report.terrainCount += terrains.Length;
                report.cameraCount += cameras.Length;
                report.animatorCount += animators.Length;

                foreach (Light light in lights)
                    if (light != null && light.type == LightType.Directional)
                        report.directionalLightCount++;

                foreach (MonoBehaviour behaviour in behaviours)
                {
                    if (behaviour == null) continue;
                    string typeName = behaviour.GetType().Name;
                    if (typeName == "MysteryWorldsThirdPersonController")
                        report.playerControllerCount++;
                    if (typeName == "MysteryWorldsMobileTouchControls")
                        report.mobileControlsCount++;
                    if (typeName.IndexOf("Creature", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        typeName.IndexOf("Enemy", StringComparison.OrdinalIgnoreCase) >= 0)
                        report.creatureControllerCount++;
                }

                report.characterControllerCount +=
                    root.GetComponentsInChildren<CharacterController>(true).Length;
            }
        }

        if (report.terrainCount == 0)
            report.blockers.Add("No Terrain component exists in the active scene.");
        if (report.cameraCount == 0)
            report.blockers.Add("No Camera exists in the active scene.");
        if (report.directionalLightCount == 0)
            report.blockers.Add("No Directional Light exists in the active scene.");
        if (report.playerControllerCount == 0)
            report.blockers.Add("No MYSTERY WORLDS third-person player controller is present.");
        if (report.characterControllerCount == 0)
            report.blockers.Add("No CharacterController is present.");
        if (report.animatorCount == 0)
            report.blockers.Add("No Animator is present; an authored animated player/creature is not yet integrated.");
        if (report.mobileControlsCount == 0)
            report.findings.Add("No mobile touch-controls component is present in the active scene.");
        if (report.creatureControllerCount == 0)
            report.findings.Add("No component with Creature or Enemy in its type name was detected; inspect creature AI integration separately.");

        string[] playerPrefabs = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" });
        int candidateCount = 0;
        foreach (string guid in playerPrefabs)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            if (assetPath.IndexOf("player", StringComparison.OrdinalIgnoreCase) >= 0)
                candidateCount++;
        }
        report.findings.Add("Prefab paths containing 'player': " + candidateCount +
            " (name-based candidates only; not proof of a valid rig or production quality).");

        report.status = report.blockers.Count == 0 ? "SCENE_PREFLIGHT_REVIEW_REQUIRED" : "BLOCKED";
        report.findings.Add("This is a presence audit only; it does not validate visual quality, animation correctness, gameplay, performance, or device compatibility.");
        report.findings.Add("Production approval: NOT_GRANTED.");
        return report;
    }
}
#endif
