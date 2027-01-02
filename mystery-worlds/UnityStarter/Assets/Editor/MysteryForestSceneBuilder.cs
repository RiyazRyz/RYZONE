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
        CreateSecretCrystalCaveEntrance(rock);

        // Rocks and a small waterfall landmark.
        CreatePrimitive("Water Pool", PrimitiveType.Cylinder, new Vector3(7f, 0.08f, 7f),
            new Vector3(4.2f, 0.12f, 3.2f), water);
        CreatePrimitive("Waterfall Cliff", PrimitiveType.Cube, new Vector3(7f, 2.1f, 10f),
            new Vector3(5f, 4.2f, 1.2f), rock);
        CreatePrimitive("Waterfall Flow", PrimitiveType.Cube, new Vector3(7f, 1.25f, 9.25f),
            new Vector3(1.7f, 2.5f, 0.12f), water);
        CreateWaterfallShoreDetails(rock);
        for (int i = 0; i < 9; i++)
        {
            Vector3 p = new Vector3(5.4f + (i % 3) * 1.5f, 0.35f, 5.8f + (i / 3) * 1.0f);
            CreatePrimitive("Cliff Rock " + (i + 1), PrimitiveType.Sphere, p,
                new Vector3(1.1f, 0.7f, 0.9f), rock);
        }

        // Placeholder player: replace the capsule with the approved RYZONE model later.
        GameObject player = CreatePrimitive("RYZONE_Player_Placeholder", PrimitiveType.Capsule,
            new Vector3(0f, 1.1f, -5f), new Vector3(0.8f, 1.1f, 0.8f),
            MakeMaterial("Player Placeholder", new Color(0.12f, 0.42f, 0.82f)));
        // Primitive capsules include a CapsuleCollider. Remove it so the player uses
        // one movement collider only: the CharacterController.
        CapsuleCollider primitiveCollider = player.GetComponent<CapsuleCollider>();
        if (primitiveCollider != null) Object.DestroyImmediate(primitiveCollider);

        CharacterController characterController = player.AddComponent<CharacterController>();
        characterController.height = 2f;
        characterController.radius = 0.38f;
        // The player root is at the capsule's visual centre; keep the controller aligned.
        characterController.center = Vector3.zero;
        player.AddComponent<RiyzoneController>();

        // Ordered Moon -> River -> Star memory crystal trial.
        Transform[] memoryCrystals = new Transform[3];
        string[] crystalNames = { "Moon Memory Crystal", "River Memory Crystal", "Star Memory Crystal" };
        Vector3[] crystalPositions =
        {
            new Vector3(-0.9f, 0.85f, -0.5f),
            new Vector3(0.9f, 0.85f, 3.8f),
            new Vector3(-0.8f, 0.85f, 8.2f)
        };
        Color[] crystalColors =
        {
            new Color(0.35f, 0.55f, 1f),
            new Color(0.15f, 0.85f, 0.9f),
            new Color(0.85f, 0.55f, 1f)
        };
        for (int i = 0; i < memoryCrystals.Length; i++)
        {
            Material crystalMaterial = MakeMaterial(crystalNames[i] + " Material", crystalColors[i]);
            GameObject crystal = CreatePrimitive(crystalNames[i], PrimitiveType.Sphere,
                crystalPositions[i], new Vector3(0.75f, 1.05f, 0.75f), crystalMaterial);
            SphereCollider crystalTrigger = crystal.GetComponent<SphereCollider>();
            crystalTrigger.isTrigger = true;
            memoryCrystals[i] = crystal.transform;
        }

        Material portalMaterial = MakeMaterial("Exit Portal Material", new Color(0.25f, 0.8f, 1f));
        GameObject portal = CreatePrimitive("Forest Exit Portal", PrimitiveType.Cylinder,
            new Vector3(0f, 1.1f, 12f), new Vector3(1.6f, 0.12f, 1.6f), portalMaterial);
        Collider portalCollider = portal.GetComponent<Collider>();
        if (portalCollider != null) Object.DestroyImmediate(portalCollider);
        BoxCollider portalTrigger = portal.AddComponent<BoxCollider>();
        portalTrigger.isTrigger = true;
        portalTrigger.size = new Vector3(2.5f, 2.5f, 0.8f);
        OrderedCrystalTrial crystalTrial = player.AddComponent<OrderedCrystalTrial>();
        // Serialized fields are assigned through the public setup method below.
        crystalTrial.Configure(memoryCrystals, portal.transform);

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
        GameObject dayNight = new GameObject("Forest Day Night Cycle");
        dayNight.AddComponent<ForestDayNightCycle>();
        GameObject nightSky = new GameObject("Forest Night Sky");
        nightSky.AddComponent<ForestNightSkyEffect>();
        GameObject soundscape = new GameObject("Forest Soundscape");
        soundscape.AddComponent<ForestSoundscape>();
        GameObject wildlife = new GameObject("Forest Wildlife");
        wildlife.AddComponent<ForestWildlifeSpawner>();
        GameObject groundWildlife = new GameObject("Forest Ground Wildlife");
        groundWildlife.AddComponent<ForestGroundCreatureSpawner>();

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



    // Temporary greybox landmark for the Secret Crystal Cave region.
    private static void CreateSecretCrystalCaveEntrance(Material baseRock)
    {
        Vector3 center = new Vector3(-17f, 0f, 12f);
        Material darkStone = MakeMaterial("Cave Entrance Dark Stone", new Color(0.075f, 0.10f, 0.12f));
        Material crystal = MakeMaterial("Cave Crystal Glow", new Color(0.12f, 0.72f, 0.92f));
        if (crystal.HasProperty("_EmissionColor"))
        {
            crystal.EnableKeyword("_EMISSION");
            crystal.SetColor("_EmissionColor", new Color(0.08f, 0.65f, 1f) * 2.2f);
        }

        GameObject entrance = new GameObject("Secret Crystal Cave Entrance");
        entrance.transform.position = center;

        GameObject shadow = CreatePrimitive("Cave Mouth Shadow", PrimitiveType.Cylinder,
            center + new Vector3(0f, 1.8f, 0.15f), new Vector3(2.7f, 0.12f, 0.35f), darkStone);
        shadow.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        shadow.transform.SetParent(entrance.transform, true);
        RemoveDecorativeCollider(shadow);

        Vector3[] archPositions =
        {
            new Vector3(-2.3f, 1.2f, 0f), new Vector3(-1.9f, 2.5f, 0f),
            new Vector3(-0.9f, 3.3f, 0f), new Vector3(0.7f, 3.35f, 0f),
            new Vector3(1.9f, 2.5f, 0f), new Vector3(2.35f, 1.15f, 0f)
        };
        for (int i = 0; i < archPositions.Length; i++)
        {
            float size = i == 2 || i == 3 ? 1.15f : 1.35f;
            GameObject boulder = CreatePrimitive("Cave Arch Boulder", PrimitiveType.Sphere,
                center + archPositions[i], new Vector3(size, size * 1.15f, 1.25f), baseRock);
            boulder.transform.SetParent(entrance.transform, true);
            boulder.transform.rotation = Quaternion.Euler(i * 7f, i * 13f, i * 11f);
        }

        GameObject caveDarkness = CreatePrimitive("Cave Interior", PrimitiveType.Sphere,
            center + new Vector3(0f, 1.35f, 0.28f), new Vector3(3.4f, 2.9f, 0.28f), darkStone);
        caveDarkness.transform.SetParent(entrance.transform, true);
        RemoveDecorativeCollider(caveDarkness);

        Vector3[] crystalPositions =
        {
            new Vector3(-2.75f, 0.65f, -0.1f), new Vector3(2.65f, 0.8f, -0.05f),
            new Vector3(-1.25f, 2.7f, -0.12f), new Vector3(1.35f, 2.65f, -0.12f)
        };
        for (int i = 0; i < crystalPositions.Length; i++)
        {
            GameObject shard = CreatePrimitive("Glowing Cave Crystal", PrimitiveType.Sphere,
                center + crystalPositions[i],
                new Vector3(0.28f, 0.68f, 0.25f), crystal);
            shard.transform.rotation = Quaternion.Euler(0f, 0f, (i % 2 == 0 ? -18f : 18f));
            shard.transform.SetParent(entrance.transform, true);
            RemoveDecorativeCollider(shard);
        }

        GameObject sign = CreatePrimitive("Secret Cave Marker", PrimitiveType.Cube,
            center + new Vector3(0f, 0.55f, -1.1f), new Vector3(1.8f, 0.85f, 0.12f), darkStone);
        sign.transform.SetParent(entrance.transform, true);
        RemoveDecorativeCollider(sign);
        Debug.Log("Secret Crystal Cave entrance greybox added at " + center +
                  ". Placeholder rocks and glow only; no cave interior or traversal yet.");
    }

    // Lightweight shoreline art; highlights are not real-time reflections.
    private static void CreateWaterfallShoreDetails(Material rock)
    {
        Material wetStone = MakeMaterial("Wet Shore Stone", new Color(0.16f, 0.22f, 0.24f));
        Material waterGlint = MakeMaterial("Water Surface Glint", new Color(0.55f, 0.82f, 0.92f, 0.42f));
        Vector3[] positions = {
            new Vector3(4.5f, 0.22f, 7f), new Vector3(5f, 0.18f, 8f),
            new Vector3(8.9f, 0.20f, 7.1f), new Vector3(9.2f, 0.18f, 8f),
            new Vector3(6f, 0.17f, 5.5f), new Vector3(8f, 0.17f, 5.6f),
            new Vector3(5.2f, 0.24f, 9.6f), new Vector3(8.8f, 0.24f, 9.5f)
        };
        for (int i = 0; i < positions.Length; i++)
        {
            float size = 0.42f + (i % 3) * 0.16f;
            GameObject stone = CreatePrimitive("Shore Stone", PrimitiveType.Sphere, positions[i],
                new Vector3(size * 1.35f, size * 0.62f, size), i % 2 == 0 ? wetStone : rock);
            stone.transform.rotation = Quaternion.Euler(i * 13f, i * 37f, i * 9f);
            RemoveDecorativeCollider(stone);
        }
        Vector3[] wetPositions = {
            new Vector3(4.8f, 0.205f, 6.1f), new Vector3(9f, 0.205f, 6.2f),
            new Vector3(5.2f, 0.205f, 8.8f), new Vector3(8.7f, 0.205f, 8.9f)
        };
        foreach (Vector3 position in wetPositions)
        {
            GameObject patch = CreatePrimitive("Wet Ground Patch", PrimitiveType.Sphere, position,
                new Vector3(0.95f, 0.025f, 0.52f), wetStone);
            RemoveDecorativeCollider(patch);
        }
        Vector3[] glintPositions = {
            new Vector3(6.2f, 0.205f, 6.6f), new Vector3(7.8f, 0.205f, 7.1f),
            new Vector3(6.8f, 0.205f, 8f)
        };
        for (int i = 0; i < glintPositions.Length; i++)
        {
            GameObject glint = CreatePrimitive("Water Highlight", PrimitiveType.Cube, glintPositions[i],
                new Vector3(0.95f, 0.008f, 0.045f), waterGlint);
            glint.transform.rotation = Quaternion.Euler(0f, (i * 31f) - 18f, 0f);
            RemoveDecorativeCollider(glint);
        }
    }

    // Combined meshes keep ground decoration lightweight and avoid extra colliders.
    private static void CreateGroundDetails()
    {
        var grassVertices = new System.Collections.Generic.List<Vector3>();
        var grassTriangles = new System.Collections.Generic.List<int>();
        var flowerVertices = new System.Collections.Generic.List<Vector3>();
        var flowerTriangles = new System.Collections.Generic.List<int>();
        System.Random random = new System.Random(1842);

        for (int i = 0; i < 520; i++)
        {
            float x = (float)random.NextDouble() * 22f - 11f;
            float z = (float)random.NextDouble() * 22f - 9f;
            if (Mathf.Abs(x) < 2.15f && z > -7f) continue;
            if (x > 4.2f && z > 4.2f) continue;

            Vector3 basePoint = new Vector3(x, 0.06f, z);
            float height = 0.18f + (float)random.NextDouble() * 0.28f;
            float width = 0.035f + (float)random.NextDouble() * 0.035f;
            float lean = ((float)random.NextDouble() - 0.5f) * 0.18f;
            AddGrassBlade(grassVertices, grassTriangles, basePoint, height, width, lean);
            if (i % 22 == 0)
                AddWildflower(flowerVertices, flowerTriangles, basePoint, 0.12f);
        }

        CreateDetailMesh("Grass Patches", grassVertices, grassTriangles,
            MakeMaterial("Forest Grass Green", new Color(0.20f, 0.43f, 0.16f)));
        CreateDetailMesh("Small Wildflowers", flowerVertices, flowerTriangles,
            MakeMaterial("Forest Wildflower", new Color(0.92f, 0.72f, 0.30f)));
    }

    private static void AddGrassBlade(System.Collections.Generic.List<Vector3> vertices,
        System.Collections.Generic.List<int> triangles, Vector3 origin, float height, float width, float lean)
    {
        int start = vertices.Count;
        vertices.Add(origin + Vector3.left * width);
        vertices.Add(origin + Vector3.right * width);
        vertices.Add(origin + new Vector3(lean, height, lean * 0.4f));
        triangles.Add(start); triangles.Add(start + 1); triangles.Add(start + 2);
        triangles.Add(start + 2); triangles.Add(start + 1); triangles.Add(start);
    }

    private static void AddWildflower(System.Collections.Generic.List<Vector3> vertices,
        System.Collections.Generic.List<int> triangles, Vector3 origin, float size)
    {
        Vector3[] petals = {
            new Vector3(-size, 0.02f, 0f), new Vector3(size, 0.02f, 0f),
            new Vector3(0f, 0.02f, -size), new Vector3(0f, 0.02f, size),
            new Vector3(0f, 0.08f, 0f)
        };
        int start = vertices.Count;
        foreach (Vector3 petal in petals) vertices.Add(origin + petal);
        for (int i = 0; i < 4; i++)
        {
            triangles.Add(start + i);
            triangles.Add(start + ((i + 1) % 4));
            triangles.Add(start + 4);
        }
    }

    private static void CreateDetailMesh(string objectName,
        System.Collections.Generic.List<Vector3> vertices,
        System.Collections.Generic.List<int> triangles, Material material)
    {
        if (vertices.Count == 0) return;
        Mesh mesh = new Mesh();
        mesh.name = objectName + " Mesh";
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        GameObject detail = new GameObject(objectName);
        detail.AddComponent<MeshFilter>().sharedMesh = mesh;
        detail.AddComponent<MeshRenderer>().sharedMaterial = material;
    }

    private static void CreateTree(Vector3 position, Material bark, Material canopy, float scale)
    {
        GameObject tree = new GameObject("Forest Tree");
        tree.transform.position = position;

        GameObject stem = CreatePrimitive("Trunk", PrimitiveType.Cylinder,
            position + Vector3.up * (1.55f * scale),
            new Vector3(0.42f, 1.55f, 0.42f) * scale, bark);
        stem.transform.SetParent(tree.transform, true);

        // Four angled limbs break up the single-pole silhouette.
        Vector3[] branchDirections =
        {
            new Vector3(1f, 1.1f, 0.15f).normalized,
            new Vector3(-0.85f, 1f, 0.35f).normalized,
            new Vector3(0.15f, 1.05f, -1f).normalized,
            new Vector3(-0.25f, 0.95f, 1f).normalized
        };
        for (int i = 0; i < branchDirections.Length; i++)
        {
            Vector3 direction = branchDirections[i];
            Vector3 start = position + Vector3.up * (2.05f * scale);
            float length = 1.05f * scale;
            GameObject branch = CreatePrimitive("Tree Branch", PrimitiveType.Cylinder,
                start + direction * (length * 0.5f),
                new Vector3(0.15f, length * 0.5f, 0.15f) * scale, bark);
            branch.transform.rotation = Quaternion.FromToRotation(Vector3.up, direction);
            branch.transform.SetParent(tree.transform, true);
            RemoveDecorativeCollider(branch);
        }

        // Overlapping canopy clusters create a fuller, less geometric tree crown.
        Vector3 crownCenter = position + Vector3.up * (3.35f * scale);
        Vector3[] crownOffsets =
        {
            new Vector3(0f, 0.35f, 0f),
            new Vector3(0.82f, -0.08f, 0.12f),
            new Vector3(-0.78f, -0.12f, -0.18f),
            new Vector3(0.12f, -0.10f, 0.82f),
            new Vector3(-0.12f, 0.02f, -0.78f)
        };
        for (int i = 0; i < crownOffsets.Length; i++)
        {
            float size = (i == 0 ? 1.9f : 1.45f) * scale;
            GameObject crown = CreatePrimitive("Canopy Cluster", PrimitiveType.Sphere,
                crownCenter + crownOffsets[i] * scale,
                new Vector3(size * 1.12f, size, size * 1.08f), canopy);
            crown.transform.SetParent(tree.transform, true);
            RemoveDecorativeCollider(crown);
        }
    }

    private static void RemoveDecorativeCollider(GameObject item)
    {
        Collider decorativeCollider = item.GetComponent<Collider>();
        if (decorativeCollider != null)
            Object.DestroyImmediate(decorativeCollider);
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