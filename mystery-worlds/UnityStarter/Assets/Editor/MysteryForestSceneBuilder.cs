using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Creates a lightweight, original forest greybox for the first MYSTERY WORLDS play test.
/// Run from Tools > MYSTERY WORLDS > Build Forest Test Scene.
/// All geometry is placeholder geometry and can later be replaced with finished art.
/// </summary>
public static class MysteryForestSceneBuilder
{
    private const string SceneFolder = "Assets/Scenes";
    private const string ScenePath = SceneFolder + "/MysteryForest_Test.unity";

    [MenuItem("Tools/MYSTERY WORLDS/Build Forest Test Scene")]
    public static void BuildScene()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Material ground = MakeMaterial("Forest Ground", new Color(0.20f, 0.34f, 0.17f));
        Material trunk = MakeMaterial("Tree Bark", new Color(0.24f, 0.15f, 0.09f));
        Material leaves = MakeMaterial("Forest Canopy", new Color(0.10f, 0.30f, 0.13f));
        Material rock = MakeMaterial("Grey Rock", new Color(0.34f, 0.37f, 0.38f));
        Material water = MakeMaterial("Water Placeholder", new Color(0.10f, 0.48f, 0.68f, 0.72f));

        CreatePrimitive("Forest Floor", PrimitiveType.Plane, new Vector3(0f, 0f, 0f),
            new Vector3(12f, 1f, 12f), ground);

        // A broad, readable path through the first test area.
        CreatePrimitive("Forest Path", PrimitiveType.Cube, new Vector3(0f, 0.025f, 3f),
            new Vector3(3.2f, 0.05f, 15f), MakeMaterial("Path Earth", new Color(0.34f, 0.27f, 0.17f)));

        for (int z = -8; z <= 10; z += 3)
        {
            for (int x = -10; x <= 10; x += 4)
            {
                if (Mathf.Abs(x) < 3 && z > -7) continue;
                CreateTree(new Vector3(x, 0f, z), trunk, leaves, 0.85f + Mathf.Abs((x + z) % 3) * 0.12f);
            }
        }

        CreateGroundDetails();

        // Rocks and a small waterfall landmark.
        CreatePrimitive("Water Pool", PrimitiveType.Cylinder, new Vector3(7f, 0.08f, 7f),
            new Vector3(4.2f, 0.12f, 3.2f), water);
        CreatePrimitive("Waterfall Cliff", PrimitiveType.Cube, new Vector3(7f, 2.1f, 10f),
            new Vector3(5f, 4.2f, 1.2f), rock);
        CreatePrimitive("Waterfall Flow", PrimitiveType.Cube, new Vector3(7f, 1.25f, 9.25f),
            new Vector3(1.7f, 2.5f, 0.12f), water);
        for (int i = 0; i < 9; i++)
        {
            Vector3 p = new Vector3(5.4f + (i % 3) * 1.5f, 0.35f, 5.8f + (i / 3) * 1.0f);
            CreatePrimitive("Cliff Rock " + (i + 1), PrimitiveType.Sphere, p,
                new Vector3(1.1f, 0.7f, 0.9f), rock);
        }

        // Placeholder player: replace the capsule with the approved RIYZONE model later.
        GameObject player = CreatePrimitive("RIYZONE_Player_Placeholder", PrimitiveType.Capsule,
            new Vector3(0f, 1.1f, -5f), new Vector3(0.8f, 1.1f, 0.8f),
            MakeMaterial("Player Placeholder", new Color(0.12f, 0.42f, 0.82f)));
        CharacterController characterController = player.AddComponent<CharacterController>();
        characterController.height = 2f;
        characterController.radius = 0.38f;
        characterController.center = new Vector3(0f, 1f, 0f);
        player.AddComponent<RiyzoneController>();

        // Runtime touch HUD for Android builds. The HUD creates its own Canvas
        // and EventSystem when the scene starts on a device.
        GameObject mobileHud = new GameObject("Mobile Controls");
        mobileHud.AddComponent<MobileControlUI>();

        GameObject atmosphere = new GameObject("Forest Atmosphere");
        atmosphere.AddComponent<ForestAtmosphereEffect>();

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 60f;
        cameraObject.transform.position = new Vector3(0f, 4.2f, -10f);
        cameraObject.transform.LookAt(player.transform.position + Vector3.up * 1.2f);
        cameraObject.AddComponent<AudioListener>();
        RiyzoneCameraFollow follow = cameraObject.AddComponent<RiyzoneCameraFollow>();
        follow.SetTarget(player.transform);

        GameObject sun = new GameObject("Forest Sun");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

        RenderSettings.ambientLight = new Color(0.48f, 0.52f, 0.46f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.62f, 0.70f, 0.62f);
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.012f;

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeGameObject = player;
        Debug.Log("MYSTERY WORLDS forest greybox created at " + ScenePath +
                  ". Placeholder geometry only; test and replace art in Unity.");
    }

    private static void CreateTree(Vector3 position, Material bark, Material canopy, float scale)
    {
        GameObject tree = new GameObject("Forest Tree");
        tree.transform.position = position;
        GameObject stem = CreatePrimitive("Trunk", PrimitiveType.Cylinder,
            position + Vector3.up * (1.5f * scale),
            new Vector3(0.42f, 1.5f, 0.42f) * scale, bark);
        stem.transform.SetParent(tree.transform, true);
        GameObject crown = CreatePrimitive("Canopy", PrimitiveType.Sphere,
            position + Vector3.up * (3.4f * scale),
            new Vector3(2.5f, 2.8f, 2.5f) * scale, canopy);
        crown.transform.SetParent(tree.transform, true);
    }

    private static GameObject CreatePrimitive(string objectName, PrimitiveType type,
        Vector3 position, Vector3 scale, Material material)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = objectName;
        go.transform.position = position;
        go.transform.localScale = scale;
        Renderer renderer = go.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = material;
        return go;
    }

    private static Material MakeMaterial(string materialName, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.name = materialName;
        material.color = color;
        return material;
    }
}