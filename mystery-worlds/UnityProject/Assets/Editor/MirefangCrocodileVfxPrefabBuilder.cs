#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Builds a first-pass, procedural particle VFX setup on an imported Mirefang prefab.
/// Only the named MW_Mirefang_VFX child objects and the combo's serialized VFX references
/// are managed. Existing unrelated prefab content is preserved.
/// This is a stylized placeholder VFX pass, not final authored water simulation or shaders.
/// </summary>
public static class MirefangCrocodileVfxPrefabBuilder
{
    private const string PrefabPath =
        "Assets/MysteryWorlds/Art/Characters/MirefangCrocodile/Prefabs/PF_MirefangCrocodile.prefab";

    private const string RootName = "MW_Mirefang_VFX";

    [MenuItem("MYSTERY WORLDS/Creatures/Build Mirefang First-Pass VFX")]
    public static void Build()
    {
        if (!AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath))
        {
            Debug.LogWarning("MIREfang VFX BUILDER: prefab not found. Import the real Mirefang model and create " +
                PrefabPath + " first. No files or assets were changed.");
            return;
        }

        GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
        try
        {
            Component combo = root.GetComponentInChildren(
                System.Type.GetType("MysteryWorldsMirefangTailCombo, Assembly-CSharp"), true);
            if (combo == null)
            {
                Debug.LogError("MIREfang VFX BUILDER: MysteryWorldsMirefangTailCombo is missing. Prefab was not saved.");
                return;
            }

            Transform vfxRoot = root.transform.Find(RootName);
            if (vfxRoot == null)
            {
                var holder = new GameObject(RootName);
                holder.transform.SetParent(root.transform, false);
                vfxRoot = holder.transform;
            }

            SerializedObject serialized = new SerializedObject(combo);
            SerializedProperty tailProperty = serialized.FindProperty("tailJoint");
            Transform tailAnchor = tailProperty != null
                ? tailProperty.objectReferenceValue as Transform
                : null;
            if (tailAnchor == null)
                Debug.LogWarning("MIREfang VFX: tailJoint is not assigned. Tail effects will use the VFX root as a temporary anchor.");

            Transform tailFxAnchor = tailAnchor != null ? tailAnchor : vfxRoot;
            var managed = new Dictionary<string, ParticleSystem>();
            managed["chargeGlowVfx"] = BuildEffect(tailFxAnchor, "MF_VFX_ChargeGlow",
                new Vector3(0f, 0.12f, 0f), new Color(0.08f, 0.85f, 0.72f, 0.9f), 28, 0.65f, 0.8f, 0.55f, 0.12f, 0.34f, 0.45f);
            managed["rippleRingVfx"] = BuildEffect(vfxRoot, "MF_VFX_RippleRing",
                new Vector3(0f, 0.12f, 0f), new Color(0.10f, 0.78f, 0.78f, 0.78f), 34, 0.85f, 0.5f, 0.75f, 0.16f, 0.42f, 1.4f);
            managed["leftCurrentVfx"] = BuildEffect(tailFxAnchor, "MF_VFX_LeftCurrent",
                new Vector3(-0.35f, 0.08f, 0f), new Color(0.10f, 0.72f, 0.80f, 0.85f), 22, 0.55f, 0.35f, 0.45f, 0.12f, 0.28f, 0.7f);
            managed["rightCurrentVfx"] = BuildEffect(tailFxAnchor, "MF_VFX_RightCurrent",
                new Vector3(0.35f, 0.08f, 0f), new Color(0.10f, 0.72f, 0.80f, 0.85f), 22, 0.55f, 0.35f, 0.45f, 0.12f, 0.28f, 0.7f);
            managed["marshbreakerPulseVfx"] = BuildEffect(vfxRoot, "MF_VFX_MarshbreakerPulse",
                new Vector3(0f, 0.1f, 0f), new Color(0.12f, 0.88f, 0.72f, 0.85f), 48, 0.95f, 0.65f, 0.8f, 0.18f, 0.48f, 1.8f);

            // A disabled warning emitter is activated by the combo during charge.
            GameObject warning = vfxRoot.Find("MF_VFX_ChargeWarning")
                ? vfxRoot.Find("MF_VFX_ChargeWarning").gameObject
                : new GameObject("MF_VFX_ChargeWarning");
            if (warning.transform.parent != vfxRoot)
                warning.transform.SetParent(vfxRoot, false);
            warning.transform.localPosition = Vector3.zero;
            ParticleSystem warningPs = warning.GetComponent<ParticleSystem>();
            if (warningPs == null) warningPs = warning.AddComponent<ParticleSystem>();
            Configure(warningPs, new Color(0.10f, 0.85f, 0.75f, 0.45f),
                0, 1f, 0.8f, 0.35f, 0.02f, 0.02f, 1.8f, true);
            warning.SetActive(false);

            Material rippleMaterial = EnsureRippleMaterial();
            foreach (var pair in managed)
            {
                SerializedProperty property = serialized.FindProperty(pair.Key);
                if (property != null) property.objectReferenceValue = pair.Value;
                if (rippleMaterial != null)
                {
                    ParticleSystemRenderer psRenderer = pair.Value.GetComponent<ParticleSystemRenderer>();
                    if (psRenderer != null) psRenderer.sharedMaterial = rippleMaterial;
                }
            }
            ParticleSystemRenderer warningRenderer = warningPs.GetComponent<ParticleSystemRenderer>();
            if (warningRenderer != null && rippleMaterial != null)
                warningRenderer.sharedMaterial = rippleMaterial;
            SerializedProperty warningProperty = serialized.FindProperty("chargeWarningVisual");
            if (warningProperty != null) warningProperty.objectReferenceValue = warning;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("MIREfang first-pass VFX built and assigned. Review scale, placement, particle material, " +
                "and timing in Unity; this is a procedural placeholder pass, not final water rendering.");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static ParticleSystem BuildEffect(Transform parent, string objectName, Vector3 localPosition,
        Color color, int count, float lifetime, float speed, float size, float sizeEnd, float radius, float duration)
    {
        Transform existing = parent.Find(objectName);
        GameObject go = existing != null ? existing.gameObject : FindManagedEffect(parent.root, objectName);
        if (go == null) go = new GameObject(objectName);
        if (go.transform.parent != parent) go.transform.SetParent(parent, false);
        go.transform.localPosition = localPosition;
        go.transform.localRotation = Quaternion.identity;
        ParticleSystem ps = go.GetComponent<ParticleSystem>();
        if (ps == null) ps = go.AddComponent<ParticleSystem>();
        Configure(ps, color, count, lifetime, speed, size, sizeEnd, radius, duration, false);
        return ps;
    }

    private static Material EnsureRippleMaterial()
    {
        const string materialPath =
            "Assets/MysteryWorlds/Art/Characters/MirefangCrocodile/Materials/M_Mirefang_Ripple.mat";
        const string shaderPath =
            "Assets/MysteryWorlds/Shaders/MirefangProceduralRipple.shader";
        Shader shader = AssetDatabase.LoadAssetAtPath<Shader>(shaderPath);
        if (shader == null)
        {
            Debug.LogWarning("MIREfang ripple shader not found. Particle effects will keep their current materials.");
            return null;
        }

        Material material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (material == null)
        {
            string folder = System.IO.Path.GetDirectoryName(materialPath);
            if (!AssetDatabase.IsValidFolder(folder))
                EnsureFolder(folder);
            material = new Material(shader) { name = "M_Mirefang_Ripple" };
            AssetDatabase.CreateAsset(material, materialPath);
        }
        else if (material.shader != shader)
        {
            material.shader = shader;
            EditorUtility.SetDirty(material);
        }

        material.SetColor("_BaseColor", new Color(0.08f, 0.72f, 0.68f, 0.72f));
        material.SetFloat("_RingFrequency", 8f);
        material.SetFloat("_RingWidth", 0.08f);
        material.SetFloat("_RippleSpeed", 1.1f);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void EnsureFolder(string folderPath)
    {
        string[] parts = folderPath.Split('/');
        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
                AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }

    private static GameObject FindManagedEffect(Transform prefabRoot, string objectName)
    {
        if (prefabRoot == null) return null;
        ParticleSystem[] effects = prefabRoot.GetComponentsInChildren<ParticleSystem>(true);
        foreach (ParticleSystem effect in effects)
            if (effect != null && effect.gameObject.name == objectName)
                return effect.gameObject;
        return null;
    }

    private static void Configure(ParticleSystem ps, Color color, int count,
        float lifetime, float speed, float size, float sizeEnd, float radius,
        float duration, bool looping)
    {
        var main = ps.main;
        main.duration = duration;
        main.loop = looping;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.startLifetime = lifetime;
        main.startSpeed = speed;
        main.startSize = size;
        main.startColor = new ParticleSystem.MinMaxGradient(color);
        main.maxParticles = Mathf.Max(64, count * 3);
        main.stopAction = ParticleSystemStopAction.None;

        var emission = ps.emission;
        emission.enabled = true;
        emission.rateOverTime = looping ? 8f : 0f;
        emission.SetBursts(looping || count == 0
            ? new ParticleSystem.Burst[0]
            : new[] { new ParticleSystem.Burst(0f, (short)count) });

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = radius;
        shape.arc = 360f;
        shape.rotation = new Vector3(90f, 0f, 0f);

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        var curve = new AnimationCurve(
            new Keyframe(0f, 0.55f),
            new Keyframe(0.25f, 1f),
            new Keyframe(1f, Mathf.Max(0.02f, sizeEnd)));
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, curve);

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(color, 0f), new GradientColorKey(color * 0.65f, 1f) },
            new[] { new GradientAlphaKey(color.a, 0f), new GradientAlphaKey(0f, 1f) });
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradient);

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.alignment = ParticleSystemRenderSpace.View;
        renderer.sortingOrder = 2;
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }
}
#endif
