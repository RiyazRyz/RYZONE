using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Builds a separate Level 1 Mars-inspired greybox test scene.
/// Does not replace the existing forest test scene.
/// </summary>
public static class SilentLandingSceneBuilder
{
    private const string SceneFolder = "Assets/Scenes";
    private const string ScenePath = SceneFolder + "/Level01_SilentLanding_Test.unity";

    [MenuItem("Tools/MYSTERY WORLDS/Build Level 1 - The Silent Landing")]
    public static void BuildScene()
    {
        if (!AssetDatabase.IsValidFolder(SceneFolder))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Material soil = Mat("Basalt Soil", new Color(0.30f, 0.16f, 0.12f));
        Material darkRock = Mat("Dark Basalt", new Color(0.12f, 0.105f, 0.10f));
        Material rustRock = Mat("Oxidised Ridge", new Color(0.39f, 0.19f, 0.13f));
        Material metal = Mat("Expedition Metal", new Color(0.30f, 0.36f, 0.38f));
        Material amber = Emissive("Beacon Amber", new Color(1f, 0.34f, 0.08f));
        Material cyan = Emissive("Signal Cyan", new Color(0.08f, 0.65f, 0.95f));
        Material white = Mat("Shelter Ceramic", new Color(0.58f, 0.57f, 0.52f));
        Material black = Mat("Shelter Glass", new Color(0.035f, 0.045f, 0.05f));

        Make("Red Basalt Plain", PrimitiveType.Plane, new Vector3(0f, 0f, 0f),
            new Vector3(16f, 1f, 16f), soil);

        // Natural-looking greybox ridges and canyon walls.
        for (int i = 0; i < 18; i++)
        {
            float side = i % 2 == 0 ? -1f : 1f;
            float z = -48f + (i / 2) * 11f;
            float x = side * (37f + (i % 3) * 4f);
            GameObject ridge = Make("Eroded Basalt Ridge", PrimitiveType.Sphere,
                new Vector3(x, 5f + (i % 4) * 2.2f, z),
                new Vector3(17f, 9f + (i % 3) * 2f, 13f), i % 3 == 0 ? darkRock : rustRock);
            ridge.transform.rotation = Quaternion.Euler(0f, (i * 19f) % 70f, (i % 2 == 0 ? 8f : -8f));
        }

        // Scattered rocks frame the route without blocking the main path.
        System.Random random = new System.Random(4107);
        for (int i = 0; i < 95; i++)
        {
            float x = (float)random.NextDouble() * 105f - 52.5f;
            float z = (float)random.NextDouble() * 105f - 52.5f;
            if (Mathf.Abs(x) < 7f && z < 28f) continue;
            float size = 0.35f + (float)random.NextDouble() * 1.4f;
            GameObject rock = Make("Scattered Basalt", PrimitiveType.Sphere,
                new Vector3(x, size * 0.32f, z),
                new Vector3(size * 1.4f, size * 0.65f, size), i % 2 == 0 ? darkRock : rustRock);
            rock.transform.rotation = Quaternion.Euler(i * 7f, i * 23f, i * 11f);
        }

        // Original expedition lander blockout.
        GameObject lander = new GameObject("Expedition Lander Greybox");
        MakeChild(lander.transform, "Lander Hull", PrimitiveType.Cube,
            new Vector3(0f, 2.2f, -40f), new Vector3(5.5f, 2.2f, 6f), metal);
        MakeChild(lander.transform, "Lander Cabin", PrimitiveType.Cube,
            new Vector3(0f, 3.8f, -40f), new Vector3(2.8f, 1.5f, 2.5f), white);
        for (int i = 0; i < 4; i++)
            MakeChild(lander.transform, "Landing Leg", PrimitiveType.Cylinder,
                new Vector3(i % 2 == 0 ? -2.2f : 2.2f, 0.8f, -40f + (i < 2 ? -2.3f : 2.3f)),
                new Vector3(0.18f, 1.1f, 0.18f), metal);

        GameObject player = Make("RYZONE_Player_Level01_Blockout", PrimitiveType.Capsule,
            new Vector3(0f, 1.1f, -31f), new Vector3(0.8f, 1.1f, 0.8f),
            Mat("Player Blockout", new Color(0.12f, 0.38f, 0.62f)));
        Collider oldCollider = player.GetComponent<Collider>();
        if (oldCollider != null) Object.DestroyImmediate(oldCollider);
        CharacterController character = player.AddComponent<CharacterController>();
        character.height = 2f;
        character.radius = 0.38f;
        // The capsule mesh is centred on the player root; keep the collision capsule centred too.
        character.center = Vector3.zero;
        player.AddComponent<RiyzoneController>();

        // Survey markers: three distinct geological formations.
        Transform[] survey = new Transform[3];
        Vector3[] surveyPositions = { new Vector3(-8f, 1f, -18f), new Vector3(9f, 1f, -4f), new Vector3(-10f, 1f, 12f) };
        for (int i = 0; i < survey.Length; i++)
        {
            survey[i] = Make("Geological Survey Marker " + (i + 1), PrimitiveType.Cylinder,
                surveyPositions[i], new Vector3(1.1f, 0.8f, 1.1f), i == 1 ? rustRock : darkRock).transform;
            MakeChild(survey[i], "Survey Marker Signal " + (i + 1), PrimitiveType.Sphere,
                surveyPositions[i] + Vector3.up * 1.15f, new Vector3(0.25f, 0.25f, 0.25f), cyan);
        }

        // Damaged field beacon and three nearby repair components.
        GameObject beacon = Make("Damaged Field Beacon", PrimitiveType.Cylinder,
            new Vector3(0f, 1.7f, 4f), new Vector3(1.2f, 1.7f, 1.2f), metal);
        MakeChild(beacon.transform, "Beacon Signal Lamp", PrimitiveType.Sphere,
            new Vector3(0f, 1.9f, 0f), new Vector3(0.45f, 0.45f, 0.45f), amber);
        Transform[] components = new Transform[3];
        Vector3[] componentPositions = { new Vector3(-3f, 0.45f, 2f), new Vector3(3f, 0.45f, 5f), new Vector3(-2f, 0.45f, 8f) };
        for (int i = 0; i < components.Length; i++)
            components[i] = Make("Beacon Replacement Component " + (i + 1), PrimitiveType.Cube,
                componentPositions[i], new Vector3(0.75f, 0.55f, 0.75f), amber).transform;
        beacon.SetActive(false);

        // Signal geometry: three panels to inspect and align in sequence.
        Transform[] reflectors = new Transform[3];
        for (int i = 0; i < reflectors.Length; i++)
        {
            Vector3 p = new Vector3(-8f + i * 8f, 2.2f, 24f);
            reflectors[i] = Make("Signal Reflector Panel " + (i + 1), PrimitiveType.Cube,
                p, new Vector3(2.2f, 4.4f, 0.28f), metal).transform;
            reflectors[i].rotation = Quaternion.Euler(0f, -22f + i * 22f, 0f);
            MakeChild(reflectors[i], "Reflector Status Light " + (i + 1), PrimitiveType.Sphere,
                p + Vector3.up * 2.6f, new Vector3(0.28f, 0.28f, 0.28f), cyan);
        }

        // Abandoned research shelter.
        GameObject shelter = new GameObject("Abandoned Research Shelter");
        MakeChild(shelter.transform, "Shelter Main Module", PrimitiveType.Cube,
            new Vector3(34f, 2.5f, 34f), new Vector3(12f, 5f, 9f), white);
        MakeChild(shelter.transform, "Shelter Observation Window", PrimitiveType.Cube,
            new Vector3(34f, 3f, 29.35f), new Vector3(5f, 2.3f, 0.12f), black);
        MakeChild(shelter.transform, "Shelter Roof Antenna", PrimitiveType.Cylinder,
            new Vector3(34f, 6.4f, 34f), new Vector3(0.12f, 1.8f, 0.12f), metal);

        Transform[] evidence = new Transform[3];
        evidence[0] = Make("Damaged Expedition Log", PrimitiveType.Cube,
            new Vector3(29f, 0.65f, 31f), new Vector3(1.1f, 0.16f, 0.8f), amber).transform;
        evidence[1] = Make("Physical Signal Fragment", PrimitiveType.Sphere,
            new Vector3(36f, 1f, 35f), new Vector3(0.55f, 0.55f, 0.55f), cyan).transform;
        evidence[2] = Make("Shelter Power Readout", PrimitiveType.Cube,
            new Vector3(39f, 1.5f, 32f), new Vector3(0.18f, 1.1f, 0.8f), metal).transform;

        Transform routeMarker = Make("Sealed Route Marker - Golden Egg Symbol", PrimitiveType.Cylinder,
            new Vector3(34f, 1.5f, 43f), new Vector3(1.2f, 1.5f, 1.2f), amber).transform;
        routeMarker.gameObject.SetActive(false);

        SilentLandingMissionController mission = player.AddComponent<SilentLandingMissionController>();
        mission.Configure(survey, components, beacon.transform, reflectors, evidence, routeMarker);

        GameObject hud = new GameObject("Mobile Controls");
        hud.AddComponent<MobileControlUI>();

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 62f;
        cameraObject.AddComponent<AudioListener>();
        cameraObject.transform.position = new Vector3(0f, 4.5f, -37f);
        RiyzoneCameraFollow follow = cameraObject.AddComponent<RiyzoneCameraFollow>();
        follow.SetTarget(player.transform);

        GameObject sun = new GameObject("Low Angle Planet Sun");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.25f;
        sun.transform.rotation = Quaternion.Euler(18f, -28f, 0f);
        RenderSettings.ambientLight = new Color(0.29f, 0.23f, 0.21f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.43f, 0.25f, 0.20f);
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.0045f;
        RenderSettings.skybox = null;
        Camera.main.backgroundColor = new Color(0.58f, 0.35f, 0.28f);
        Camera.main.clearFlags = CameraClearFlags.SolidColor;

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeGameObject = player;
        Debug.Log("Level 1 greybox created at " + ScenePath + ". Replace blockout geometry with approved production assets before release.");
    }

    private static GameObject Make(string name, PrimitiveType type, Vector3 position, Vector3 scale, Material material)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.position = position;
        go.transform.localScale = scale;
        Renderer renderer = go.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = material;
        return go;
    }

    private static GameObject MakeChild(Transform parent, string name, PrimitiveType type,
        Vector3 worldPosition, Vector3 scale, Material material)
    {
        GameObject go = Make(name, type, worldPosition, scale, material);
        go.transform.SetParent(parent, true);
        Collider collider = go.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
        return go;
    }

    private static Material Mat(string name, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.name = name;
        material.color = color;
        return material;
    }

    private static Material Emissive(string name, Color color)
    {
        Material material = Mat(name, color);
        if (material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 1.8f);
        }
        return material;
    }
}
