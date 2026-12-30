using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Self-contained local Light Maze mini-game prototype.
/// Add to an empty scene object and press Play. It builds a small maze,
/// creates a controllable capsule, and exposes completion events for a
/// future trusted room/reward adapter. No online multiplayer or wallet writes.
/// </summary>
public sealed class LightMazeMiniGame : MonoBehaviour
{
    [Header("Maze")]
    [Min(5)] public int width = 9;
    [Min(5)] public int height = 9;
    [Min(1f)] public float cellSize = 4f;
    [Min(0.1f)] public float wallHeight = 2.8f;
    [Header("Player")]
    public float moveSpeed = 5f;
    public float turnSpeed = 540f;
    [Min(0f)] public float gravity = 20f;
    [Header("Reward preview only")]
    public int virtualCoinReward = 10;

    public event Action<int> CompletedLocally;
    public bool IsComplete { get; private set; }

    private bool[,] eastOpen;
    private bool[,] northOpen;
    private CharacterController player;
    private Transform playerVisual;
    private Vector2 touchMove;
    private float elapsed;
    private float verticalVelocity;
    private string status = "Find the glowing exit.";
    private Transform goal;
    private MiniGameAudioFeedback audioFeedback;
    private readonly List<GameObject> generated = new List<GameObject>();

    private void Awake()
    {
        width = Mathf.Max(5, width);
        height = Mathf.Max(5, height);
        audioFeedback = GetComponent<MiniGameAudioFeedback>();
        if (audioFeedback == null) audioFeedback = gameObject.AddComponent<MiniGameAudioFeedback>();
        BuildMaze();
    }

    private void Update()
    {
        if (IsComplete || player == null) return;
        elapsed += Time.deltaTime;

        Vector2 input = touchMove;
        input += new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        input = Vector2.ClampMagnitude(input, 1f);
        Vector3 move = new Vector3(input.x, 0f, input.y);
        if (player.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity -= gravity * Time.deltaTime;
        Vector3 velocity = move * moveSpeed + Vector3.up * verticalVelocity;
        player.Move(velocity * Time.deltaTime);

        if (move.sqrMagnitude > 0.001f)
        {
            Quaternion target = Quaternion.LookRotation(move, Vector3.up);
            playerVisual.rotation = Quaternion.RotateTowards(playerVisual.rotation, target, turnSpeed * Time.deltaTime);
        }
        if (goal != null && Vector3.Distance(player.transform.position, goal.position) < 1.5f)
            Complete();
    }

    private void BuildMaze()
    {
        eastOpen = new bool[width, height];
        northOpen = new bool[width, height];
        bool[,] visited = new bool[width, height];
        Stack<Vector2Int> stack = new Stack<Vector2Int>();
        stack.Push(new Vector2Int(0, 0));
        visited[0, 0] = true;
        System.Random rng = new System.Random();

        while (stack.Count > 0)
        {
            Vector2Int c = stack.Peek();
            List<Vector2Int> options = new List<Vector2Int>();
            Vector2Int[] dirs = { Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down };
            foreach (var d in dirs)
            {
                Vector2Int n = c + d;
                if (n.x >= 0 && n.x < width && n.y >= 0 && n.y < height && !visited[n.x, n.y])
                    options.Add(d);
            }
            if (options.Count == 0) { stack.Pop(); continue; }
            Vector2Int dir = options[rng.Next(options.Count)];
            Vector2Int next = c + dir;
            if (dir == Vector2Int.right) eastOpen[c.x, c.y] = true;
            else if (dir == Vector2Int.left) eastOpen[next.x, next.y] = true;
            else if (dir == Vector2Int.up) northOpen[c.x, c.y] = true;
            else northOpen[next.x, next.y] = true;
            visited[next.x, next.y] = true;
            stack.Push(next);
        }

        MakeCube("Maze Floor", new Vector3(width * cellSize * .5f, -.2f, height * cellSize * .5f),
            new Vector3(width * cellSize, .4f, height * cellSize), new Color(.09f, .12f, .15f));

        for (int x = 0; x < width; x++)
        for (int z = 0; z < height; z++)
        {
            Vector3 center = new Vector3((x + .5f) * cellSize, wallHeight * .5f, (z + .5f) * cellSize);
            if (!eastOpen[x, z])
                MakeCube("Maze Wall", center + Vector3.right * cellSize * .5f,
                    new Vector3(.25f, wallHeight, cellSize + .25f), new Color(.22f, .31f, .38f));
            if (!northOpen[x, z])
                MakeCube("Maze Wall", center + Vector3.forward * cellSize * .5f,
                    new Vector3(cellSize + .25f, wallHeight, .25f), new Color(.22f, .31f, .38f));
            if (x == 0) MakeCube("Outer Wall", center - Vector3.right * cellSize * .5f,
                new Vector3(.25f, wallHeight, cellSize), new Color(.22f, .31f, .38f));
            if (z == 0) MakeCube("Outer Wall", center - Vector3.forward * cellSize * .5f,
                new Vector3(cellSize, wallHeight, .25f), new Color(.22f, .31f, .38f));
        }
        MakeCube("Far Boundary", new Vector3(width * cellSize * .5f, wallHeight * .5f, height * cellSize),
            new Vector3(width * cellSize, wallHeight, .25f), new Color(.22f, .31f, .38f));
        MakeCube("Side Boundary", new Vector3(width * cellSize, wallHeight * .5f, height * cellSize * .5f),
            new Vector3(.25f, wallHeight, height * cellSize), new Color(.22f, .31f, .38f));

        GameObject avatar = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        avatar.name = "Light Maze Player";
        avatar.transform.SetParent(transform, true);
        avatar.transform.position = new Vector3(cellSize * .5f, 1f, cellSize * .5f);
        generated.Add(avatar);
        Destroy(avatar.GetComponent<Collider>());
        player = avatar.AddComponent<CharacterController>();
        player.height = 1.8f;
        player.radius = .4f;
        playerVisual = avatar.transform;
        SetMaterial(avatar, new Color(.25f, .85f, 1f));

        GameObject exit = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        exit.name = "Glowing Maze Exit";
        exit.transform.SetParent(transform, true);
        exit.transform.position = new Vector3((width - .5f) * cellSize, .25f, (height - .5f) * cellSize);
        exit.transform.localScale = new Vector3(1.5f, .12f, 1.5f);
        SetMaterial(exit, new Color(.25f, 1f, .55f));
        goal = exit.transform;
        generated.Add(exit);
        status = "Reach the green light at the far corner.";
    }

    private void MakeCube(string objectName, Vector3 position, Vector3 scale, Color color)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = objectName;
        cube.transform.SetParent(transform, true);
        cube.transform.position = position;
        cube.transform.localScale = scale;
        SetMaterial(cube, color);
        generated.Add(cube);
    }

    private static void SetMaterial(GameObject target, Color color)
    {
        Renderer r = target.GetComponent<Renderer>();
        if (r == null) return;
        r.material = new Material(Shader.Find("Standard"));
        r.material.color = color;
        r.material.EnableKeyword("_EMISSION");
        r.material.SetColor("_EmissionColor", color * .18f);
    }

    private void Complete()
    {
        if (IsComplete) return;
        IsComplete = true;
        status = "Maze complete! Time: " + elapsed.ToString("0.0") + "s";
        if (audioFeedback != null) audioFeedback.PlayComplete();
        CompletedLocally?.Invoke(virtualCoinReward);
        Debug.Log("Light Maze completed locally. Reward preview: " + virtualCoinReward + " virtual coins. No wallet was changed.");
    }

    private void OnGUI()
    {
        GUI.Box(new Rect(12, 12, 255, 72), "LIGHT MAZE\n" + status + "\nTime: " + elapsed.ToString("0.0") + "s");
        if (IsComplete) return;
        float w = 64f, h = 54f, x = 18f, y = Screen.height - 190f;
        GUI.Box(new Rect(x, y, w * 3f + 12f, h * 3f + 12f), "MOVE");
        if (GUI.RepeatButton(new Rect(x + w + 6f, y + 6f, w, h), "UP")) touchMove.y = 1f;
        else if (GUI.RepeatButton(new Rect(x + 6f, y + h + 6f, w, h), "LEFT")) touchMove.x = -1f;
        else if (GUI.RepeatButton(new Rect(x + w + 6f, y + h + 6f, w, h), "DOWN")) touchMove.y = -1f;
        else if (GUI.RepeatButton(new Rect(x + w * 2f + 6f, y + h + 6f, w, h), "RIGHT")) touchMove.x = 1f;
        else touchMove = Vector2.zero;
    }
}
