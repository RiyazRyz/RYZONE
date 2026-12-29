using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Creates simple rabbit and squirrel placeholders that wander and gently move
/// away when the player approaches. Replace primitives with finished animal art later.
/// </summary>
public sealed class ForestGroundCreatureSpawner : MonoBehaviour
{
    [Range(0, 6)] public int rabbitCount = 3;
    [Range(0, 6)] public int squirrelCount = 3;
    public float roamRadius = 8f;
    public float reactionDistance = 3.5f;

    private readonly List<GameObject> creatures = new List<GameObject>();
    private Transform player;

    private void Start()
    {
        GameObject found = GameObject.Find("RIYZONE_Player_Placeholder");
        if (found != null) player = found.transform;
        SpawnGroup(rabbitCount, false);
        SpawnGroup(squirrelCount, true);
    }

    private void SpawnGroup(int count, bool squirrel)
    {
        Material fur = MakeMaterial(squirrel ? "Squirrel Fur Placeholder" : "Rabbit Fur Placeholder",
            squirrel ? new Color(0.48f, 0.27f, 0.13f) : new Color(0.82f, 0.78f, 0.67f));
        Material innerEar = MakeMaterial("Creature Ear Detail", new Color(0.72f, 0.48f, 0.46f));

        for (int i = 0; i < count; i++)
        {
            Vector2 offset = Random.insideUnitCircle * roamRadius;
            Vector3 position = transform.position + new Vector3(offset.x, 0.35f, offset.y);
            GameObject animal = new GameObject(squirrel ? "Squirrel Placeholder" : "Rabbit Placeholder");
            animal.transform.position = position;

            Part(animal.transform, PrimitiveType.Sphere, "Body", new Vector3(0f, 0f, 0f),
                squirrel ? new Vector3(0.42f, 0.34f, 0.62f) : new Vector3(0.48f, 0.38f, 0.72f), fur);
            Part(animal.transform, PrimitiveType.Sphere, "Head", new Vector3(0f, 0.18f, 0.34f),
                Vector3.one * 0.34f, fur);

            if (squirrel)
            {
                GameObject tail = Part(animal.transform, PrimitiveType.Sphere, "Tail",
                    new Vector3(0f, 0.42f, -0.38f), new Vector3(0.38f, 0.62f, 0.34f), fur);
                tail.transform.localRotation = Quaternion.Euler(-25f, 0f, 0f);
            }
            else
            {
                Part(animal.transform, PrimitiveType.Sphere, "Left Ear", new Vector3(-0.12f, 0.53f, 0.42f),
                    new Vector3(0.12f, 0.42f, 0.13f), fur);
                Part(animal.transform, PrimitiveType.Sphere, "Right Ear", new Vector3(0.12f, 0.53f, 0.42f),
                    new Vector3(0.12f, 0.42f, 0.13f), fur);
                Part(animal.transform, PrimitiveType.Sphere, "Ear Detail", new Vector3(0f, 0.56f, 0.49f),
                    new Vector3(0.08f, 0.23f, 0.025f), innerEar);
            }

            ForestGroundCreatureAI ai = animal.AddComponent<ForestGroundCreatureAI>();
            ai.Configure(transform, player, roamRadius, reactionDistance, squirrel ? 1.7f : 1.25f);
            ForestGroundCreatureAnimation animation = animal.AddComponent<ForestGroundCreatureAnimation>();
            animation.Configure(squirrel);
            creatures.Add(animal);
        }
    }

    private static GameObject Part(Transform parent, PrimitiveType type, string partName,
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
        return new Material(shader) { name = materialName, color = color };
    }
}

/// <summary>Roams within the forest patch and briefly flees from a nearby player.</summary>
public sealed class ForestGroundCreatureAI : MonoBehaviour
{
    private Transform areaRoot;
    private Transform player;
    private Vector3 target;
    private float radius;
    private float alertDistance;
    private float speed;
    private float fleeUntil;
    private float nextWander;
    private float bobPhase;

    public void Configure(Transform root, Transform playerTarget, float roamRadius,
        float reactionDistance, float moveSpeed)
    {
        areaRoot = root;
        player = playerTarget;
        radius = roamRadius;
        alertDistance = reactionDistance;
        speed = moveSpeed;
        bobPhase = Random.Range(0f, 6.28f);
        ChooseWanderTarget();
    }

    private void Update()
    {
        if (player == null)
        {
            GameObject found = GameObject.Find("RIYZONE_Player_Placeholder");
            if (found != null) player = found.transform;
        }

        bool playerNearby = player != null &&
            Vector3.Distance(transform.position, player.position) < alertDistance;

        if (playerNearby)
        {
            Vector3 away = transform.position - player.position;
            away.y = 0f;
            if (away.sqrMagnitude < 0.01f) away = -transform.forward;
            target = transform.position + away.normalized * (radius * 0.65f);
            fleeUntil = Time.time + 1.8f;
        }
        else if (Time.time > fleeUntil && Time.time > nextWander)
        {
            ChooseWanderTarget();
        }

        Vector3 destination = target;
        destination.y = areaRoot.position.y + 0.35f + Mathf.Abs(Mathf.Sin(Time.time * 3f + bobPhase)) * 0.035f;
        transform.position = Vector3.MoveTowards(transform.position, destination,
            (Time.time < fleeUntil ? speed * 2.2f : speed * 0.55f) * Time.deltaTime);

        Vector3 direction = target - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.02f)
        {
            Quaternion look = Quaternion.LookRotation(direction.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * 5f);
        }

        Vector3 fromCenter = transform.position - areaRoot.position;
        if (fromCenter.magnitude > radius)
            target = areaRoot.position + fromCenter.normalized * (radius * 0.75f) + Vector3.up * 0.35f;
    }

    private void ChooseWanderTarget()
    {
        Vector2 offset = Random.insideUnitCircle * radius;
        target = areaRoot.position + new Vector3(offset.x, 0.35f, offset.y);
        nextWander = Time.time + Random.Range(2f, 5f);
    }
}

/// <summary>Procedural placeholder animation: rabbit hops and squirrel tail sways.</summary>
public sealed class ForestGroundCreatureAnimation : MonoBehaviour
{
    private Transform body;
    private Transform head;
    private Transform tail;
    private Transform leftEar;
    private Transform rightEar;
    private bool squirrel;
    private float phase;

    public void Configure(bool isSquirrel)
    {
        squirrel = isSquirrel;
        body = transform.Find("Body");
        head = transform.Find("Head");
        tail = transform.Find("Tail");
        leftEar = transform.Find("Left Ear");
        rightEar = transform.Find("Right Ear");
        phase = Random.Range(0f, 6.28f);
    }

    private void Update()
    {
        float wave = Time.time * (squirrel ? 4.2f : 6.5f) + phase;
        if (squirrel)
        {
            if (tail != null)
                tail.localRotation = Quaternion.Euler(-25f + Mathf.Sin(wave) * 16f,
                    Mathf.Sin(wave * 0.6f) * 12f, Mathf.Sin(wave) * 9f);
            if (head != null)
                head.localRotation = Quaternion.Euler(Mathf.Sin(wave * 0.5f) * 4f, 0f, 0f);
        }
        else
        {
            float hop = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(wave)), 5f) * 0.16f;
            if (body != null) body.localPosition = new Vector3(0f, hop, 0f);
            if (head != null)
                head.localPosition = new Vector3(0f, 0.18f + hop * 0.7f, 0.34f);
            if (leftEar != null) leftEar.localRotation = Quaternion.Euler(0f, 0f, -8f + Mathf.Sin(wave) * 9f);
            if (rightEar != null) rightEar.localRotation = Quaternion.Euler(0f, 0f, 8f - Mathf.Sin(wave) * 9f);
        }
    }
}
