#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>Creates original, distinct AI tuning assets for the 14 ordered Level 1 creatures.</summary>
public static class MysteryWorldsLevel1CreatureAiProfileBuilder
{
    private const string OutputFolder = "Assets/MysteryWorlds/Data/CreatureAIProfiles";

    private sealed class Spec
    {
        public string id;
        public float speed, acceleration, turn, stop, detect, attack, window, cooldown, returnDistance;
        public Spec(string id, float speed, float acceleration, float turn, float stop,
            float detect, float attack, float window, float cooldown, float returnDistance)
        {
            this.id = id; this.speed = speed; this.acceleration = acceleration; this.turn = turn;
            this.stop = stop; this.detect = detect; this.attack = attack; this.window = window;
            this.cooldown = cooldown; this.returnDistance = returnDistance;
        }
    }

    [MenuItem("MYSTERY WORLDS/Level 1/Build 14 Creature AI Profiles")]
    public static void BuildProfiles()
    {
        EnsureFolder("Assets/MysteryWorlds");
        EnsureFolder("Assets/MysteryWorlds/Data");
        EnsureFolder(OutputFolder);

        Spec[] specs =
        {
            new Spec("thornmaw-boar", 4.8f, 11f, 300f, 1.1f, 17f, 2.3f, 0.55f, 2.0f, 1.4f),
            new Spec("mirefang-crocodile", 3.1f, 6f, 180f, 1.8f, 13f, 2.8f, 0.95f, 2.8f, 1.8f),
            new Spec("canopy-prowler", 5.2f, 13f, 360f, 0.9f, 19f, 2.0f, 0.45f, 2.1f, 1.2f),
            new Spec("venomcrest-serpent", 3.8f, 9f, 260f, 0.8f, 15f, 2.1f, 0.65f, 2.5f, 1.3f),
            new Spec("stonehide-bear", 2.7f, 5f, 150f, 2.0f, 12f, 3.0f, 1.0f, 3.1f, 2.0f),
            new Spec("webveil-spider", 4.1f, 10f, 320f, 0.7f, 16f, 1.9f, 0.5f, 2.3f, 1.1f),
            new Spec("emberclaw-scorpion", 3.6f, 8f, 240f, 1.0f, 14f, 2.2f, 0.7f, 2.6f, 1.4f),
            new Spec("mistfang-wolf", 4.9f, 12f, 340f, 1.0f, 18f, 2.2f, 0.5f, 2.0f, 1.3f),
            new Spec("cliffstorm-eagle", 5.0f, 10f, 280f, 1.4f, 20f, 2.7f, 0.6f, 2.7f, 1.5f),
            new Spec("rootbreaker-ram", 4.3f, 9f, 220f, 1.5f, 16f, 2.6f, 0.75f, 2.8f, 1.6f),
            new Spec("deepwater-guardian", 2.9f, 5f, 140f, 2.2f, 13f, 3.2f, 1.05f, 3.2f, 2.1f),
            new Spec("nightglass-panther", 5.3f, 13f, 380f, 0.9f, 19f, 2.0f, 0.45f, 2.2f, 1.2f),
            new Spec("ironback-monitor", 3.4f, 7f, 200f, 1.7f, 14f, 2.5f, 0.85f, 2.9f, 1.7f),
            new Spec("rock-titan", 2.4f, 4f, 120f, 2.5f, 12f, 3.4f, 1.1f, 3.4f, 2.2f)
        };

        int created = 0, existing = 0;
        foreach (Spec spec in specs)
        {
            string assetPath = OutputFolder + "/AI_" + ToPascal(spec.id) + ".asset";
            MysteryWorldsCreatureAiProfile profile =
                AssetDatabase.LoadAssetAtPath<MysteryWorldsCreatureAiProfile>(assetPath);
            if (profile != null) { existing++; continue; }

            profile = ScriptableObject.CreateInstance<MysteryWorldsCreatureAiProfile>();
            profile.creatureId = spec.id;
            profile.moveSpeed = spec.speed;
            profile.acceleration = spec.acceleration;
            profile.angularSpeed = spec.turn;
            profile.stoppingDistance = spec.stop;
            profile.detectionRange = spec.detect;
            profile.attackRange = spec.attack;
            profile.attackWindowSeconds = spec.window;
            profile.attackCooldownSeconds = spec.cooldown;
            profile.returnDistance = spec.returnDistance;
            AssetDatabase.CreateAsset(profile, assetPath);
            created++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("MYSTERY WORLDS: AI profile build finished. Created=" + created +
            ", already present (preserved)=" + existing + ", required=14. Run the audit menu next.");
    }

    [MenuItem("MYSTERY WORLDS/Level 1/Audit 14 Creature AI Profiles")]
    public static void AuditProfiles()
    {
        string[] ids =
        {
            "thornmaw-boar", "mirefang-crocodile", "canopy-prowler", "venomcrest-serpent",
            "stonehide-bear", "webveil-spider", "emberclaw-scorpion", "mistfang-wolf",
            "cliffstorm-eagle", "rootbreaker-ram", "deepwater-guardian", "nightglass-panther",
            "ironback-monitor", "rock-titan"
        };
        HashSet<string> seen = new HashSet<string>();
        List<string> failures = new List<string>();
        foreach (string id in ids)
        {
            string path = OutputFolder + "/AI_" + ToPascal(id) + ".asset";
            MysteryWorldsCreatureAiProfile profile =
                AssetDatabase.LoadAssetAtPath<MysteryWorldsCreatureAiProfile>(path);
            if (profile == null) { failures.Add("Missing asset: " + id); continue; }
            if (!profile.IsValidFor(id)) failures.Add("ID mismatch: " + id);
            if (!seen.Add(profile.creatureId)) failures.Add("Duplicate ID: " + profile.creatureId);
            if (profile.moveSpeed <= 0f || profile.detectionRange < 0.5f ||
                profile.attackRange < 0.5f || profile.attackWindowSeconds <= 0f ||
                profile.attackCooldownSeconds <= 0f)
                failures.Add("Invalid tuning values: " + id);
        }

        if (failures.Count == 0)
            Debug.Log("MYSTERY WORLDS: PASS — all 14 unique creature AI profile assets exist and have valid IDs/tuning.");
        else
            Debug.LogError("MYSTERY WORLDS: AI PROFILE AUDIT FAILED\n" + string.Join("\n", failures));
    }

    private static string ToPascal(string kebab)
    {
        string[] parts = kebab.Split('-');
        for (int i = 0; i < parts.Length; i++)
            parts[i] = char.ToUpperInvariant(parts[i][0]) + parts[i].Substring(1);
        return string.Join(string.Empty, parts);
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path).Replace("\\", "/");
        string folder = System.IO.Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent))
            EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, folder);
    }
}
#endif