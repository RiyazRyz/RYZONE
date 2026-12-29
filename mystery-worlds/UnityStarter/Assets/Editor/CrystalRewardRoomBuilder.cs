using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Builds a small hidden reward chamber after the rune puzzle.
/// All geometry is greybox placeholder art; rewards are collectible crystal shards,
/// not real-world money or paid currency.
/// </summary>
public static class CrystalRewardRoomBuilder
{
    private const string SceneFolder = "Assets/Scenes";
    private const string ScenePath = SceneFolder + "/CrystalRewardRoom_Test.unity";

    [MenuItem("Tools/MYSTERY WORLDS/Build Crystal Reward Room")]
    public static void BuildScene()
    {
        if (!AssetDatabase.IsValidFolder(SceneFolder))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Material floor = MakeMaterial("Reward Room Floor", new Color(0.13f, 0.17f, 0.22f));
        Material stone = MakeMaterial("Reward Room Stone", new Color(0.24f, 0.29f, 0.34f));
        Material gold = MakeGlowMaterial("Ancient Reward Gold", new Color(1f, 0.62f, 0.12f));
        Material crystal = MakeGlowMaterial("Reward Crystal Blue", new Color(0.12f, 0.72f, 1f));
        Material dark = MakeMaterial("Reward Room Shadow", new Color(0.035f, 0.055f, 0.08f));

        CreatePrimitive("Reward Chamber Floor", PrimitiveType.Cube, new Vector3(0f, -0.35f, 5f),
            new Vector3(18f, 0.7f, 18f), floor);
        CreatePrimitive("Reward Chamber Back Wall", PrimitiveType.Cube, new Vector3(0f, 3f, 14f),
            new Vector3(18f, 6f, 1f), stone);
        CreatePrimitive("Reward Chamber Left Wall", PrimitiveType.Cube, new Vector3(-9f, 3f, 5f),
            new Vector3(1f, 6f, 18f), stone);
        CreatePrimitive("Reward Chamber Right Wall", PrimitiveType.Cube, new Vector3(9f, 3f, 5f),
            new Vector3(1f, 6f, 18f), stone);
        CreatePrimitive("Reward Chamber Ceiling", PrimitiveType.Cube, new Vector3(0f, 6.2f, 5f),
            new Vector3(18f, 0.6f, 18f), dark);

        // Raised central dais and a non-monetary ancient relic.
        CreatePrimitive("Reward Dais Steps", PrimitiveType.Cylinder, new Vector3(0f, 0.12f, 9f),
            new Vector3(6f, 0.25f, 6f), stone);
        CreatePrimitive("Reward Dais", PrimitiveType.Cylinder, new Vector3(0f, 0.42f, 9f),
            new Vector3(4.2f, 0.38f, 4.2f), gold);
        GameObject relic = CreatePrimitive("Ancient Crystal Relic", PrimitiveType.Sphere,
            new Vector3(0f, 1.75f, 9f), new Vector3(0.9f, 1.6f, 0.9f), crystal);
        relic.name = "Ancient Crystal Relic - Placeholder Collectible";
        AncientCrystalRelicCollectible collectible = relic.AddComponent<AncientCrystalRelicCollectible>();
        SetObjectReference(collectible, "relicVisual", relic);
        CreatePointLight("Relic Glow", relic.transform.position, new Color(0.12f, 0.62f, 1f), 3.5f, 9f);

        // Decorative crystal clusters around the room perimeter.
        for (int i = 0; i < 10; i++)
        {
            float angle = i * Mathf.PI * 2f / 10f;
            Vector3 position = new Vector3(Mathf.Sin(angle) * 6.6f, 0.95f, 5f + Mathf.Cos(angle) * 6.6f);
            GameObject shard = CreatePrimitive("Reward Room Crystal", PrimitiveType.Sphere,
                position, new Vector3(0.38f, 1.1f + (i % 3) * 0.2f, 0.38f), i % 2 == 0 ? crystal : gold);
            shard.transform.rotation = Quaternion.Euler(0f, 0f, (i % 2 == 0 ? -14f : 14f));
            RemoveCollider(shard);
            CreatePointLight("Small Crystal Light", position, i % 2 == 0
                ? new Color(0.08f, 0.5f, 1f) : new Color(1f, 0.48f, 0.1f), 1.4f, 3.5f);
        }

        // Four quiet wall alcoves give the chamber a mysterious, ceremonial feel.
        for (int i = 0; i < 4; i++)
        {
            float x = i < 2 ? -7.9f : 7.9f;
            float z = i % 2 == 0 ? 2.5f : 10.5f;
            CreatePrimitive("Wall Relic Niche", PrimitiveType.Cube, new Vector3(x, 1.8f, z),
                new Vector3(0.35f, 2.2f, 2.4f), dark);
        }

        GameObject player = CreatePrimitive("RewardRoom_Test_Player", PrimitiveType.Capsule,
            new Vector3(0f, 1.1f, -2f), new Vector3(0.8f, 1.1f, 0.8f),
            MakeMaterial("Reward Room Test Player Blue", new Color(0.12f, 0.42f, 0.82f)));
        player.AddComponent<CharacterController>();
        SetObjectReference(collectible, "player", player.transform);

        GameObject portalRoot = new GameObject("Crystal Room Exit Portal");
        portalRoot.transform.position = new Vector3(0f, 1.7f, -3.2f);
        BoxCollider portalTrigger = portalRoot.AddComponent<BoxCollider>();
        portalTrigger.isTrigger = true;
        portalTrigger.size = new Vector3(3.2f, 3.4f, 1.2f);

        GameObject portalVisual = new GameObject("Portal Visual - Locked Until Relic");
        portalVisual.transform.SetParent(portalRoot.transform, false);
        for (int i = 0; i < 10; i++)
        {
            float angle = i * Mathf.PI * 2f / 10f;
            Vector3 offset = new Vector3(Mathf.Cos(angle) * 1.15f, Mathf.Sin(angle) * 1.15f, 0f);
            GameObject ringCrystal = CreatePrimitive("Portal Ring Crystal", PrimitiveType.Sphere,
                portalRoot.transform.position + offset, new Vector3(0.34f, 0.52f, 0.28f),
                i % 2 == 0 ? crystal : gold);
            ringCrystal.transform.SetParent(portalVisual.transform, true);
            RemoveCollider(ringCrystal);
        }
        GameObject portalCore = CreatePrimitive("Portal Core", PrimitiveType.Sphere,
            portalRoot.transform.position, new Vector3(1.75f, 2.25f, 0.18f), crystal);
        portalCore.transform.SetParent(portalVisual.transform, true);
        RemoveCollider(portalCore);
        portalVisual.SetActive(false);

        CrystalRewardExitPortal exitPortal = portalRoot.AddComponent<CrystalRewardExitPortal>();
        SetObjectReference(exitPortal, "player", player.transform);
        SetObjectReference(exitPortal, "portalVisual", portalVisual);

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 60f;
        cameraObject.transform.position = new Vector3(0f, 4.2f, -7f);
        cameraObject.transform.LookAt(new Vector3(0f, 1.4f, 6f));
        cameraObject.AddComponent<AudioListener>();

        RiyzoneController movement = player.AddComponent<RiyzoneController>();
        SetObjectReference(movement, "cameraTransform", cameraObject.transform);

        RiyzoneCameraFollow follow = cameraObject.AddComponent<RiyzoneCameraFollow>();
        follow.SetTarget(player.transform);

        GameObject mobileHud = new GameObject("Mobile Controls Runtime");
        mobileHud.AddComponent<MobileControlUI>();

        CreatePointLight("Chamber Ambient Blue", new Vector3(0f, 4.5f, 5f),
            new Color(0.18f, 0.34f, 0.58f), 1.6f, 13f);
        RenderSettings.ambientLight = new Color(0.16f, 0.19f, 0.27f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.045f, 0.07f, 0.11f);
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.018f;

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeGameObject = relic;
        Debug.Log("Crystal Reward Room greybox saved at " + ScenePath +
                  ". Relic collection and relic-gated exit portal are connected; destination scene must be added to Build Settings.");
    }

    private static GameObject CreatePrimitive(string objectName, PrimitiveType type,
        Vector3 position, Vector3 scale, Material material)
    {
        GameObject item = GameObject.CreatePrimitive(type);
        item.name = objectName;
        item.transform.position = position;
        item.transform.localScale = scale;
        Renderer renderer = item.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = material;
        return item;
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

    private static Material MakeGlowMaterial(string materialName, Color color)
    {
        Material material = MakeMaterial(materialName, color);
        if (material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 2.4f);
        }
        return material;
    }

    private static void CreatePointLight(string objectName, Vector3 position, Color color,
        float intensity, float range)
    {
        GameObject lightObject = new GameObject(objectName);
        lightObject.transform.position = position;
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.range = range;
    }

    private static void SetObjectReference(Object target, string propertyName, Object value)
    {
        SerializedObject serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty(propertyName);
        if (property != null)
        {
            property.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    private static void RemoveCollider(GameObject item)
    {
        Collider collider = item.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
    }
}
