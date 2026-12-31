using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Builds a separate greybox interior for the Secret Crystal Cave.
/// Run from Tools > MYSTERY WORLDS > Build Crystal Cave Interior.
/// All meshes and materials are placeholders for later finished art.
/// </summary>
public static class SecretCrystalCaveInteriorBuilder
{
    private const string SceneFolder = "Assets/Scenes";
    private const string ScenePath = SceneFolder + "/SecretCrystalCave_Test.unity";

    [MenuItem("Tools/MYSTERY WORLDS/Build Crystal Cave Interior")]
    public static void BuildScene()
    {
        if (!AssetDatabase.IsValidFolder(SceneFolder))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Material floorMat = MakeMaterial("Cave Floor Slate", new Color(0.12f, 0.16f, 0.19f));
        Material wallMat = MakeMaterial("Cave Wall Stone", new Color(0.19f, 0.22f, 0.25f));
        Material darkMat = MakeMaterial("Cave Deep Shadow", new Color(0.025f, 0.04f, 0.055f));
        Material crystalMat = MakeGlowMaterial("Cave Cyan Crystal", new Color(0.08f, 0.68f, 0.95f));
        Material runeMat = MakeGlowMaterial("Ancient Rune Blue", new Color(0.22f, 0.48f, 1f));
        Material mechanismMat = MakeMaterial("Crystal Mechanism Stone", new Color(0.28f, 0.31f, 0.34f));

        CreatePrimitive("Cave Floor", PrimitiveType.Cube, new Vector3(0f, -0.35f, 8f),
            new Vector3(18f, 0.7f, 26f), floorMat);
        CreatePrimitive("Left Cave Wall", PrimitiveType.Cube, new Vector3(-9f, 3.1f, 8f),
            new Vector3(1.2f, 7f, 26f), wallMat);
        CreatePrimitive("Right Cave Wall", PrimitiveType.Cube, new Vector3(9f, 3.1f, 8f),
            new Vector3(1.2f, 7f, 26f), wallMat);
        // Split rear wall leaves a real doorway for the sealed gate.
        CreatePrimitive("Rear Wall Left", PrimitiveType.Cube, new Vector3(-6.5f, 3.1f, 21f),
            new Vector3(5f, 7f, 1.2f), wallMat);
        CreatePrimitive("Rear Wall Right", PrimitiveType.Cube, new Vector3(6.5f, 3.1f, 21f),
            new Vector3(5f, 7f, 1.2f), wallMat);
        CreatePrimitive("Rear Doorway Lintel", PrimitiveType.Cube, new Vector3(0f, 6.1f, 21f),
            new Vector3(8f, 1f, 1.2f), wallMat);
        CreatePrimitive("Cave Ceiling", PrimitiveType.Cube, new Vector3(0f, 7f, 8f),
            new Vector3(18f, 1f, 26f), darkMat);

        // Uneven rock formations soften the greybox chamber silhouette.
        for (int i = 0; i < 18; i++)
        {
            float side = i % 2 == 0 ? -1f : 1f;
            float z = 0.5f + (i / 2) * 2.2f;
            float height = 1.2f + (i % 3) * 0.55f;
            GameObject boulder = CreatePrimitive("Cave Wall Boulder", PrimitiveType.Sphere,
                new Vector3(side * (7.8f - (i % 3) * 0.25f), height, z),
                new Vector3(1.8f, height * 1.25f, 2.1f), wallMat);
            boulder.transform.rotation = Quaternion.Euler(i * 9f, i * 17f, i * 13f);
        }

        // Crystal clusters illuminate both sides of the walking route.
        for (int i = 0; i < 12; i++)
        {
            float side = i % 2 == 0 ? -1f : 1f;
            float z = 1.5f + (i / 2) * 3.1f;
            float height = 0.75f + (i % 3) * 0.3f;
            GameObject shard = CreatePrimitive("Large Cave Crystal", PrimitiveType.Sphere,
                new Vector3(side * (6.6f - (i % 3) * 0.35f), height, z),
                new Vector3(0.48f, 1.45f + (i % 3) * 0.3f, 0.48f), crystalMat);
            shard.transform.rotation = Quaternion.Euler(0f, 0f, side * (12f + i * 3f));
            RemoveCollider(shard);
            CreatePointLight("Crystal Glow", shard.transform.position, new Color(0.08f, 0.55f, 1f), 2.2f, 5.5f);
        }

        // The central route leads to a raised crystal puzzle console.
        CreatePrimitive("Console Foundation", PrimitiveType.Cylinder, new Vector3(0f, 0.18f, 17f),
            new Vector3(3.4f, 0.35f, 3.4f), mechanismMat);
        CreatePrimitive("Crystal Puzzle Console", PrimitiveType.Cube, new Vector3(0f, 0.85f, 17f),
            new Vector3(2.2f, 1.1f, 2.2f), mechanismMat);
        CreatePrimitive("Console Power Crystal", PrimitiveType.Sphere, new Vector3(0f, 1.75f, 17f),
            new Vector3(0.48f, 0.95f, 0.48f), crystalMat);
        CreatePointLight("Console Light", new Vector3(0f, 2.2f, 17f),
            new Color(0.12f, 0.55f, 1f), 3.5f, 8f);

        Transform[] runePillars = new Transform[4];
        for (int i = 0; i < 4; i++)
        {
            float angle = i * 90f * Mathf.Deg2Rad;
            Vector3 p = new Vector3(Mathf.Sin(angle) * 3.2f, 1.15f, 17f + Mathf.Cos(angle) * 3.2f);
            GameObject pillar = CreatePrimitive("Rune Pillar " + (i + 1), PrimitiveType.Cube, p,
                new Vector3(0.65f, 2.3f, 0.65f), mechanismMat);
            pillar.transform.rotation = Quaternion.Euler(0f, i * 90f, 0f);
            runePillars[i] = pillar.transform;
            GameObject rune = CreatePrimitive("Glowing Rune", PrimitiveType.Cube,
                p + new Vector3(0f, 0.2f, -0.34f), new Vector3(0.22f, 0.9f, 0.06f), runeMat);
            RemoveCollider(rune);
        }

        // Hinged gate sits inside the opening and swings from its left edge.
        GameObject gatePivot = new GameObject("Ancient Gate Hinge");
        gatePivot.transform.position = new Vector3(-2.55f, 2.4f, 20.25f);
        GameObject gateLeaf = CreatePrimitive("Ancient Sealed Gate", PrimitiveType.Cube,
            new Vector3(0f, 2.4f, 20.25f), new Vector3(5.1f, 4.8f, 0.45f), darkMat);
        gateLeaf.transform.SetParent(gatePivot.transform, true);
        GameObject gateRune = CreatePrimitive("Gate Central Rune", PrimitiveType.Cube,
            new Vector3(0f, 2.4f, 19.98f), new Vector3(0.32f, 2.2f, 0.08f), runeMat);
        gateRune.transform.SetParent(gatePivot.transform, true);
        RemoveCollider(gateRune);
        CreatePointLight("Gate Rune Glow", new Vector3(0f, 2.5f, 19.65f),
            new Color(0.12f, 0.55f, 1f), 2f, 5f);

        // Secret chamber beyond the rune gate: a larger reveal space around the Crystal Heart.
        CreatePrimitive("Secret Chamber Floor", PrimitiveType.Cube, new Vector3(0f, -0.35f, 32f),
            new Vector3(18f, 0.7f, 21f), floorMat);
        CreatePrimitive("Secret Chamber Left Wall", PrimitiveType.Cube, new Vector3(-9f, 3.1f, 32f),
            new Vector3(1.2f, 7f, 21f), wallMat);
        CreatePrimitive("Secret Chamber Right Wall", PrimitiveType.Cube, new Vector3(9f, 3.1f, 32f),
            new Vector3(1.2f, 7f, 21f), wallMat);
        CreatePrimitive("Secret Chamber Rear Wall", PrimitiveType.Cube, new Vector3(0f, 3.1f, 42.5f),
            new Vector3(18f, 7f, 1.2f), wallMat);

        // Four tall crystal monoliths frame the heart without blocking the path.
        for (int i = 0; i < 4; i++)
        {
            float side = i % 2 == 0 ? -1f : 1f;
            float z = i < 2 ? 27f : 37f;
            GameObject monolith = CreatePrimitive("Chamber Crystal Monolith",
                PrimitiveType.Sphere, new Vector3(side * 6.4f, 2.1f, z),
                new Vector3(1.1f, 4.2f, 1.1f), crystalMat);
            monolith.transform.rotation = Quaternion.Euler(0f, i * 37f, side * 9f);
            RemoveCollider(monolith);
            CreatePointLight("Monolith Glow", monolith.transform.position,
                new Color(0.08f, 0.55f, 1f), 2.5f, 7f);
        }

        CreatePrimitive("Crystal Heart Pedestal Base", PrimitiveType.Cylinder,
            new Vector3(0f, 0.2f, 34f), new Vector3(4.2f, 0.4f, 4.2f), mechanismMat);
        CreatePrimitive("Crystal Heart Pedestal", PrimitiveType.Cylinder,
            new Vector3(0f, 1.1f, 34f), new Vector3(2.2f, 1.4f, 2.2f), wallMat);
        GameObject heart = CreatePrimitive("Ancient Crystal Heart", PrimitiveType.Sphere,
            new Vector3(0f, 3.35f, 34f), new Vector3(1.35f, 1.8f, 1.35f), crystalMat);
        RemoveCollider(heart);
        Light heartLight = CreatePointLight("Crystal Heart Radiance",
            new Vector3(0f, 3.35f, 34f), new Color(0.08f, 0.65f, 1f), 3.2f, 13f);
        CrystalHeartCoreEffect heartEffect = heart.AddComponent<CrystalHeartCoreEffect>();
        SerializedObject heartSerialized = new SerializedObject(heartEffect);
        heartSerialized.FindProperty("glowLight").objectReferenceValue = heartLight;
        heartSerialized.ApplyModifiedPropertiesWithoutUndo();

        // Small floating shards make the chamber focal point feel ancient and alive.
        for (int i = 0; i < 3; i++)
        {
            float angle = i * 120f * Mathf.Deg2Rad;
            Vector3 shardPosition = new Vector3(Mathf.Cos(angle) * 2.1f,
                3.1f + (i % 2) * 0.55f, 34f + Mathf.Sin(angle) * 2.1f);
            GameObject shard = CreatePrimitive("Floating Heart Shard", PrimitiveType.Sphere,
                shardPosition, new Vector3(0.28f, 0.9f, 0.28f), runeMat);
            shard.transform.rotation = Quaternion.Euler(0f, i * 120f, 18f);
            RemoveCollider(shard);
        }

        // Player start, camera, and a cool cave ambience for the test scene.
        GameObject player = CreatePrimitive("Cave_Test_Player", PrimitiveType.Capsule,
            new Vector3(0f, 1.1f, -2.5f), new Vector3(0.8f, 1.1f, 0.8f),
            MakeMaterial("Cave Test Player Blue", new Color(0.12f, 0.42f, 0.82f)));
        player.AddComponent<CharacterController>();
        RiyzoneController movement = player.AddComponent<RiyzoneController>();

        // Peaceful Ancient Guardian sentinel stands between the gate and the Crystal Heart.
        Material guardianMat = MakeMaterial("Guardian Ancient Stone", new Color(0.12f, 0.2f, 0.28f));
        Material guardianGlowMat = MakeGlowMaterial("Guardian Blue Glow", new Color(0.12f, 0.72f, 1f));
        GameObject guardianRoot = new GameObject("Ancient Guardian Sentinel");
        guardianRoot.transform.position = new Vector3(0f, 2.15f, 28.5f);
        GameObject guardianBody = CreatePrimitive("Guardian Core", PrimitiveType.Sphere,
            new Vector3(0f, 2.15f, 28.5f), new Vector3(1.5f, 2.1f, 1.15f), guardianMat);
        guardianBody.transform.SetParent(guardianRoot.transform, true);
        GameObject guardianHead = CreatePrimitive("Guardian Head", PrimitiveType.Sphere,
            new Vector3(0f, 3.45f, 28.5f), new Vector3(1.05f, 0.95f, 0.95f), guardianMat);
        guardianHead.transform.SetParent(guardianRoot.transform, true);
        GameObject guardianCrest = CreatePrimitive("Guardian Crystal Crest", PrimitiveType.Sphere,
            new Vector3(0f, 4.12f, 28.5f), new Vector3(0.28f, 0.8f, 0.28f), guardianGlowMat);
        guardianCrest.transform.SetParent(guardianRoot.transform, true);
        GameObject guardianLeftEye = CreatePrimitive("Guardian Left Eye Glow", PrimitiveType.Sphere,
            new Vector3(-0.25f, 3.5f, 27.98f), new Vector3(0.13f, 0.13f, 0.08f), guardianGlowMat);
        guardianLeftEye.transform.SetParent(guardianRoot.transform, true);
        GameObject guardianRightEye = CreatePrimitive("Guardian Right Eye Glow", PrimitiveType.Sphere,
            new Vector3(0.25f, 3.5f, 27.98f), new Vector3(0.13f, 0.13f, 0.08f), guardianGlowMat);
        guardianRightEye.transform.SetParent(guardianRoot.transform, true);
        GameObject guardianLeftShoulder = CreatePrimitive("Guardian Left Shoulder", PrimitiveType.Sphere,
            new Vector3(-0.9f, 2.75f, 28.5f), new Vector3(0.55f, 0.85f, 0.6f), guardianMat);
        guardianLeftShoulder.transform.SetParent(guardianRoot.transform, true);
        GameObject guardianRightShoulder = CreatePrimitive("Guardian Right Shoulder", PrimitiveType.Sphere,
            new Vector3(0.9f, 2.75f, 28.5f), new Vector3(0.55f, 0.85f, 0.6f), guardianMat);
        guardianRightShoulder.transform.SetParent(guardianRoot.transform, true);
        Renderer[] guardianGlowParts =
        {
            guardianCrest.GetComponent<Renderer>(),
            guardianLeftEye.GetComponent<Renderer>(),
            guardianRightEye.GetComponent<Renderer>()
        };
        foreach (GameObject part in new[] { guardianBody, guardianHead, guardianCrest,
                     guardianLeftEye, guardianRightEye, guardianLeftShoulder, guardianRightShoulder })
            RemoveCollider(part);
        AncientGuardianSentinel guardian = guardianRoot.AddComponent<AncientGuardianSentinel>();
        guardian.Configure(player.transform, guardianGlowParts);

        // Three floating memory orbs form the guardian-gated Crystal Heart trial.
        Transform[] memoryNodes = new Transform[3];
        string[] memoryNames = { "River Memory", "Star Memory", "Moon Memory" };
        Vector3[] memoryPositions =
        {
            new Vector3(-3.1f, 2.1f, 32.2f),
            new Vector3(3.1f, 2.8f, 32.2f),
            new Vector3(0f, 3.1f, 37.2f)
        };
        for (int i = 0; i < memoryNodes.Length; i++)
        {
            GameObject memoryOrb = CreatePrimitive(memoryNames[i], PrimitiveType.Sphere,
                memoryPositions[i], new Vector3(0.55f, 0.55f, 0.55f), runeMat);
            RemoveCollider(memoryOrb);
            memoryNodes[i] = memoryOrb.transform;
            CreatePointLight(memoryNames[i] + " Glow", memoryPositions[i],
                new Color(0.12f, 0.58f, 1f), 1.2f, 3.5f);
        }
        // Dormant secret exit; the memory trial activates this portal.
        GameObject exitPortalRoot = new GameObject("Crystal Heart Secret Exit");
        exitPortalRoot.transform.position = new Vector3(0f, 2.2f, 40f);
        GameObject exitPortalVisual = CreatePrimitive("Dormant Crystal Exit Ring", PrimitiveType.Cylinder,
            new Vector3(0f, 2.2f, 40f), new Vector3(2.3f, 0.18f, 2.3f), runeMat);
        exitPortalVisual.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        exitPortalVisual.transform.SetParent(exitPortalRoot.transform, true);
        RemoveCollider(exitPortalVisual);
        GameObject exitPortalCore = CreatePrimitive("Exit Portal Light", PrimitiveType.Sphere,
            new Vector3(0f, 2.2f, 40f), new Vector3(1.45f, 2.2f, 0.18f), crystalMat);
        exitPortalCore.transform.SetParent(exitPortalRoot.transform, true);
        RemoveCollider(exitPortalCore);
        CreatePointLight("Secret Exit Glow", new Vector3(0f, 2.2f, 39.5f),
            new Color(0.12f, 0.62f, 1f), 2.8f, 8f);
        CrystalHeartExitPortal exitPortal = exitPortalRoot.AddComponent<CrystalHeartExitPortal>();
        exitPortal.Configure(player.transform, exitPortalVisual, "MysteryForest_Test");

        CrystalHeartMysteryTrial heartTrial = new GameObject("Crystal Heart Mystery Trial")
            .AddComponent<CrystalHeartMysteryTrial>();
        heartTrial.Configure(player.transform, guardian, memoryNodes, heart.GetComponent<Renderer>(), exitPortal);

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 60f;
        cameraObject.transform.position = new Vector3(0f, 4f, -8f);
        cameraObject.transform.LookAt(new Vector3(0f, 1.4f, 5f));
        cameraObject.AddComponent<AudioListener>();
        RiyzoneCameraFollow follow = cameraObject.AddComponent<RiyzoneCameraFollow>();
        follow.SetTarget(player.transform);
        SerializedObject movementSerialized = new SerializedObject(movement);
        movementSerialized.FindProperty("cameraTransform").objectReferenceValue = cameraObject.transform;
        movementSerialized.ApplyModifiedPropertiesWithoutUndo();

        GameObject puzzleObject = new GameObject("Four Rune Pillars Puzzle");
        FourRunePillarsPuzzle puzzle = puzzleObject.AddComponent<FourRunePillarsPuzzle>();
        SerializedObject puzzleSerialized = new SerializedObject(puzzle);
        puzzleSerialized.FindProperty("player").objectReferenceValue = player.transform;
        SerializedProperty pillarsProperty = puzzleSerialized.FindProperty("runePillars");
        pillarsProperty.arraySize = runePillars.Length;
        for (int i = 0; i < runePillars.Length; i++)
            pillarsProperty.GetArrayElementAtIndex(i).objectReferenceValue = runePillars[i];
        puzzleSerialized.FindProperty("sealedGate").objectReferenceValue = gatePivot.transform;
        puzzleSerialized.ApplyModifiedPropertiesWithoutUndo();

        GameObject mobileHud = new GameObject("Mobile Controls Runtime");
        mobileHud.AddComponent<MobileControlUI>();

        CreatePointLight("Cave Entrance Fill", new Vector3(0f, 4f, -1f),
            new Color(0.18f, 0.36f, 0.52f), 1.8f, 9f);
        RenderSettings.ambientLight = new Color(0.12f, 0.16f, 0.22f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.035f, 0.065f, 0.095f);
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.025f;

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeGameObject = player;
        Debug.Log("Secret Crystal Cave greybox saved at " + ScenePath +
                  ". Placeholder geometry only; puzzle logic and final art are not included.");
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
            material.SetColor("_EmissionColor", color * 2.5f);
        }
        return material;
    }

    private static void CreatePointLight(string objectName, Vector3 position,
        Color color, float intensity, float range)
    {
        GameObject lightObject = new GameObject(objectName);
        lightObject.transform.position = position;
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.range = range;
    }

    private static void RemoveCollider(GameObject item)
    {
        Collider collider = item.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
    }
}
