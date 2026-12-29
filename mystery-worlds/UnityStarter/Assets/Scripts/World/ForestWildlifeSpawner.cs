using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Lightweight placeholder wildlife for the Mystery Forest greybox.
/// Uses simple meshes and bounded movement; replace visuals with authored models later.
/// </summary>
public sealed class ForestWildlifeSpawner : MonoBehaviour
{
    [Header("Mobile-friendly population")]
    [Range(0, 12)] public int butterflyCount = 7;
    [Range(0, 8)] public int birdCount = 4;
    [Range(0, 12)] public int fireflyCount = 6;
    public float areaRadius = 9f;
    public float movementSpeed = 1.2f;

    private readonly List<GameObject> spawned = new List<GameObject>();

    private void Start()
    {
        SpawnButterflies();
        SpawnBirds();
        SpawnFireflies();
    }

    private void SpawnButterflies()
    {
        Material wing = MakeMaterial("Butterfly Wing Placeholder", new Color(0.95f, 0.62f, 0.20f));
        Material body = MakeMaterial("Butterfly Body Placeholder", new Color(0.18f, 0.14f, 0.10f));
        for (int i = 0; i < butterflyCount; i++)
        {
            Vector3 p = RandomPoint(0.8f, 2.2f);
            GameObject insect = new GameObject("Butterfly Placeholder");
            insect.transform.position = p;
            CreatePart(insect.transform, PrimitiveType.Sphere, "Body", new Vector3(0f, 0f, 0f),
                new Vector3(0.07f, 0.22f, 0.07f), body);
            CreatePart(insect.transform, PrimitiveType.Sphere, "Left Wing", new Vector3(-0.13f, 0.02f, 0f),
                new Vector3(0.23f, 0.035f, 0.17f), wing);
            CreatePart(insect.transform, PrimitiveType.Sphere, "Right Wing", new Vector3(0.13f, 0.02f, 0f),
                new Vector3(0.23f, 0.035f, 0.17f), wing);
            ForestWildlifeMover mover = insect.AddComponent<ForestWildlifeMover>();
            mover.Configure(RandomPoint(0.8f, 2.2f), areaRadius, movementSpeed * 0.75f, 0.35f, true);
            spawned.Add(insect);
        }
    }

    private void SpawnBirds()
    {
        Material feathers = MakeMaterial("Forest Bird Placeholder", new Color(0.20f, 0.34f, 0.48f));
        for (int i = 0; i < birdCount; i++)
        {
            Vector3 p = RandomPoint(3.5f, 5.5f);
            GameObject bird = new GameObject("Forest Bird Placeholder");
            bird.transform.position = p;
            CreatePart(bird.transform, PrimitiveType.Sphere, "Body", Vector3.zero,
                new Vector3(0.28f, 0.18f, 0.42f), feathers);
            CreatePart(bird.transform, PrimitiveType.Sphere, "Head", new Vector3(0f, 0.13f, 0.28f),
                new Vector3(0.18f, 0.18f, 0.18f), feathers);
            CreatePart(bird.transform, PrimitiveType.Sphere, "Left Wing", new Vector3(-0.2f, 0.02f, -0.02f),
                new Vector3(0.28f, 0.055f, 0.22f), feathers);
            CreatePart(bird.transform, PrimitiveType.Sphere, "Right Wing", new Vector3(0.2f, 0.02f, -0.02f),
                new Vector3(0.28f, 0.055f, 0.22f), feathers);
            ForestBirdPerchMotion perchMotion = bird.AddComponent<ForestBirdPerchMotion>();
            perchMotion.Configure(areaRadius, movementSpeed * 1.4f);
            spawned.Add(bird);
        }
    }

    private void SpawnFireflies()
    {
        Material glow = MakeMaterial("Wildlife Glow Placeholder", new Color(0.72f, 0.95f, 0.34f));
        glow.EnableKeyword("_EMISSION");
        glow.SetColor("_EmissionColor", new Color(0.35f, 0.8f, 0.12f));
        for (int i = 0; i < fireflyCount; i++)
        {
            GameObject bug = CreatePart(transform, PrimitiveType.Sphere, "Firefly Placeholder",
                RandomPoint(0.6f, 2.6f), Vector3.one * 0.09f, glow);
            ForestWildlifeMover mover = bug.AddComponent<ForestWildlifeMover>();
            mover.Configure(RandomPoint(0.6f, 2.6f), areaRadius, movementSpeed * 0.45f, 0.25f, true);
            spawned.Add(bug);
        }
    }

    private Vector3 RandomPoint(float minHeight, float maxHeight)
    {
        Vector2 offset = Random.insideUnitCircle * areaRadius;
        return transform.position + new Vector3(offset.x, Random.Range(minHeight, maxHeight), offset.y);
    }

    private static GameObject CreatePart(Transform parent, PrimitiveType type, string partName,
        Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = partName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        Renderer renderer = part.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = material;
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Object.Destroy(collider);
        return part;
    }

    private static Material MakeMaterial(string materialName, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader) { name = materialName, color = color };
        return material;
    }
}

/// <summary>Simple wandering motion with gentle vertical bobbing and no physics/colliders.</summary>
public sealed class ForestWildlifeMover : MonoBehaviour
{
    private Vector3 target;
    private float radius;
    private float speed;
    private float bob;
    private bool flutter;
    private float phase;

    public void Configure(Vector3 firstTarget, float movementRadius, float moveSpeed, float bobAmount, bool flutterWings)
    {
        target = firstTarget;
        radius = movementRadius;
        speed = moveSpeed;
        bob = bobAmount;
        flutter = flutterWings;
        phase = Random.Range(0f, 6.28f);
    }

    private void Update()
    {
        Vector3 destination = target;
        destination.y += Mathf.Sin(Time.time * 2f + phase) * bob;
        transform.position = Vector3.MoveTowards(transform.position, destination, speed * Time.deltaTime);
        Vector3 direction = target - transform.position;
        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion look = Quaternion.LookRotation(direction.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * 2f);
        }
        if (Vector3.Distance(transform.position, target) < 0.35f)
        {
            Vector2 offset = Random.insideUnitCircle * radius;
            target = new Vector3(transform.position.x + offset.x,
                Mathf.Clamp(transform.position.y + Random.Range(-1.1f, 1.1f), 0.5f, 6f),
                transform.position.z + offset.y);
        }
        if (flutter)
        {
            Transform left = transform.Find("Left Wing");
            Transform right = transform.Find("Right Wing");
            float flap = Mathf.Sin(Time.time * 13f + phase) * 28f;
            if (left != null) left.localRotation = Quaternion.Euler(0f, 0f, flap);
            if (right != null) right.localRotation = Quaternion.Euler(0f, 0f, -flap);
        }
    }
}

/// <summary>Birds fly between branch-height perches, pause, then take off again.</summary>
public sealed class ForestBirdPerchMotion : MonoBehaviour
{
    private static readonly float[] TreeX = { -10f, -6f, 6f, 10f };
    private static readonly float[] TreeZ = { -8f, -5f, -2f, 1f, 4f, 7f, 10f };
    private Vector3 target;
    private float speed;
    private float radius;
    private float pauseUntil;
    private float nextFlight;
    private float phase;
    private Transform leftWing;
    private Transform rightWing;
    private bool moving;

    public void Configure(float movementRadius, float moveSpeed)
    {
        radius = movementRadius;
        speed = moveSpeed;
        leftWing = transform.Find("Left Wing");
        rightWing = transform.Find("Right Wing");
        phase = Random.Range(0f, 6.28f);
        ChoosePerch();
    }

    private void Update()
    {
        if (moving)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
            Vector3 direction = target - transform.position;
            if (direction.sqrMagnitude > 0.02f)
                transform.rotation = Quaternion.Slerp(transform.rotation,
                    Quaternion.LookRotation(direction.normalized, Vector3.up), Time.deltaTime * 4f);

            if (Vector3.Distance(transform.position, target) < 0.18f)
            {
                moving = false;
                pauseUntil = Time.time + Random.Range(2.5f, 5.5f);
            }
        }
        else if (Time.time >= pauseUntil && Time.time >= nextFlight)
        {
            ChoosePerch();
        }

        float flap = moving ? Mathf.Sin(Time.time * 18f + phase) * 42f : Mathf.Sin(Time.time * 2f + phase) * 5f;
        if (leftWing != null) leftWing.localRotation = Quaternion.Euler(0f, 0f, flap);
        if (rightWing != null) rightWing.localRotation = Quaternion.Euler(0f, 0f, -flap);
        if (!moving)
            transform.position += Vector3.up * Mathf.Sin(Time.time * 2f + phase) * 0.0008f;
    }

    private void ChoosePerch()
    {
        float x = TreeX[Random.Range(0, TreeX.Length)] + Random.Range(-0.45f, 0.45f);
        float z = TreeZ[Random.Range(0, TreeZ.Length)] + Random.Range(-0.45f, 0.45f);
        target = new Vector3(x, Random.Range(3.6f, 4.8f), z);
        if (Vector2.Distance(new Vector2(transform.position.x, transform.position.z),
            new Vector2(target.x, target.z)) < 1.5f)
            target += new Vector3(radius * 0.35f, 0.5f, radius * 0.25f);
        moving = true;
        nextFlight = Time.time + 1f;
    }
}
