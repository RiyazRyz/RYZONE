using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Local single-device Escape Room puzzle prototype.
/// Three consoles reveal symbols; enter their sequence to unlock the exit.
/// No online room, server validation, wallet credit or ad playback is included.
/// </summary>
public sealed class EscapeRoomMiniGame : MonoBehaviour
{
    [Header("Puzzle")]
    [Tooltip("The correct console order. Keep values between 1 and 3.")]
    public int[] correctSequence = { 2, 1, 3 };
    [Min(1)] public int virtualCoinReward = 15;

    public event Action<int> CompletedLocally;
    public bool IsComplete { get; private set; }

    private readonly int[] entered = new int[3];
    private int enteredCount;
    private string feedback = "Find the three wall clues, then enter their order.";
    private float elapsed;
    private Transform exitDoor;
    private Material doorMaterial;
    private MiniGameAudioFeedback audioFeedback;

    private void Start()
    {
        audioFeedback = GetComponent<MiniGameAudioFeedback>();
        if (audioFeedback == null) audioFeedback = gameObject.AddComponent<MiniGameAudioFeedback>();
        if (correctSequence == null || correctSequence.Length != 3)
            correctSequence = new[] { 2, 1, 3 };
        for (int i = 0; i < 3; i++) correctSequence[i] = Mathf.Clamp(correctSequence[i], 1, 3);
        BuildRoom();
    }

    private void Update()
    {
        if (IsComplete) return;
        elapsed += Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1)) PressConsole(1);
        if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2)) PressConsole(2);
        if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3)) PressConsole(3);
        if (Input.GetKeyDown(KeyCode.Backspace)) ResetSequence();
    }

    public void PressConsole(int consoleNumber)
    {
        if (IsComplete || consoleNumber < 1 || consoleNumber > 3) return;
        if (enteredCount >= 3) ResetSequence();
        entered[enteredCount++] = consoleNumber;
        if (audioFeedback != null) audioFeedback.PlayTap();
        feedback = "Entered: " + FormatSequence();
        if (enteredCount == 3) CheckSequence();
    }

    public void ResetSequence()
    {
        if (IsComplete) return;
        enteredCount = 0;
        Array.Clear(entered, 0, entered.Length);
        feedback = "Sequence cleared. Read the clues and try again.";
    }

    private void CheckSequence()
    {
        for (int i = 0; i < 3; i++)
        {
            if (entered[i] != correctSequence[i])
            {
                feedback = "Not quite. Recheck all three clues and try again.";
                if (audioFeedback != null) audioFeedback.PlayError();
                enteredCount = 0;
                Array.Clear(entered, 0, entered.Length);
                return;
            }
        }
        IsComplete = true;
        feedback = "Door unlocked! Escape Room complete.";
        if (audioFeedback != null) audioFeedback.PlayComplete();
        if (doorMaterial != null)
        {
            doorMaterial.color = new Color(.2f, .9f, .55f);
            doorMaterial.SetColor("_EmissionColor", new Color(.1f, .8f, .35f));
        }
        if (exitDoor != null) StartCoroutine(OpenExitDoor());
        CompletedLocally?.Invoke(virtualCoinReward);
        Debug.Log("Escape Room completed locally. Reward preview: " + virtualCoinReward + " virtual coins. No wallet was changed.");
    }

    private IEnumerator OpenExitDoor()
    {
        if (exitDoor == null) yield break;
        Vector3 start = exitDoor.position;
        Vector3 end = start + Vector3.up * 3.8f;
        float duration = 1.25f;
        float elapsedOpen = 0f;
        Collider doorCollider = exitDoor.GetComponent<Collider>();
        while (elapsedOpen < duration)
        {
            elapsedOpen += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedOpen / duration);
            float smooth = t * t * (3f - 2f * t);
            exitDoor.position = Vector3.Lerp(start, end, smooth);
            yield return null;
        }
        exitDoor.position = end;
        if (doorCollider != null) doorCollider.enabled = false;
    }

    private string FormatSequence()
    {
        string s = "";
        for (int i = 0; i < enteredCount; i++) s += (i == 0 ? "" : " - ") + entered[i];
        return s;
    }

    private void BuildRoom()
    {
        CreateCube("Escape Room Floor", new Vector3(0, -.25f, 0), new Vector3(14, .5f, 14), new Color(.12f, .14f, .17f));
        CreateCube("Back Wall", new Vector3(0, 2, 7), new Vector3(14, 4, .4f), new Color(.24f, .28f, .32f));
        CreateCube("Front Wall", new Vector3(0, 2, -7), new Vector3(14, 4, .4f), new Color(.24f, .28f, .32f));
        CreateCube("Left Wall", new Vector3(-7, 2, 0), new Vector3(.4f, 4, 14), new Color(.24f, .28f, .32f));
        CreateCube("Right Wall", new Vector3(7, 2, 0), new Vector3(.4f, 4, 14), new Color(.24f, .28f, .32f));

        for (int i = 0; i < 3; i++)
        {
            float x = (i - 1) * 3.2f;
            GameObject clue = GameObject.CreatePrimitive(PrimitiveType.Cube);
            clue.name = "Clue Panel " + (i + 1);
            clue.transform.SetParent(transform, true);
            clue.transform.position = new Vector3(x, 2.5f, 6.72f);
            clue.transform.localScale = new Vector3(2.2f, 1.5f, .12f);
            SetMat(clue, new Color(.12f, .55f, .75f));
            CreateTextMarker(i == 0 ? "BLUE COMES BEFORE TRIANGLE" : (i == 1 ? "TRIANGLE IS NOT LAST" : "STAR COMES AFTER TRIANGLE"), new Vector3(x, 2.5f, 6.58f), new Color(.8f, .95f, 1f));
        }

        GameObject door = GameObject.CreatePrimitive(PrimitiveType.Cube);
        door.name = "Locked Exit Door";
        door.transform.SetParent(transform, true);
        door.transform.position = new Vector3(0, 1.7f, -6.72f);
        door.transform.localScale = new Vector3(2.5f, 3.4f, .18f);
        doorMaterial = SetMat(door, new Color(.65f, .28f, .12f));
        exitDoor = door.transform;

        for (int i = 0; i < 3; i++)
        {
            float x = (i - 1) * 2.3f;
            GameObject console = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            console.name = "Console " + (i + 1);
            console.transform.SetParent(transform, true);
            console.transform.position = new Vector3(x, .45f, 0);
            console.transform.localScale = new Vector3(1.1f, .35f, 1.1f);
            SetMat(console, i == 0 ? new Color(.8f, .55f, .2f) : (i == 1 ? new Color(.15f, .65f, 1f) : new Color(.65f, .3f, .95f)));
            string consoleClue = i == 0 ? "TRIANGLE" : (i == 1 ? "BLUE" : "STAR");
            CreateTextMarker("CONSOLE " + (i + 1) + " - " + consoleClue, new Vector3(x, 1.35f, 0), new Color(.95f, .95f, .85f));
        }
        feedback = "Use all three wall clues to work out the console order.";
    }

    private void CreateCube(string objectName, Vector3 pos, Vector3 scale, Color color)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = objectName;
        go.transform.SetParent(transform, true);
        go.transform.position = pos;
        go.transform.localScale = scale;
        SetMat(go, color);
    }

    private void CreateTextMarker(string value, Vector3 pos, Color color)
    {
        GameObject marker = new GameObject(value);
        marker.transform.SetParent(transform, true);
        marker.transform.position = pos;
        TextMesh text = marker.AddComponent<TextMesh>();
        text.text = value;
        text.fontSize = 48;
        text.characterSize = .08f;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = color;
    }

    private static Material SetMat(GameObject go, Color color)
    {
        Renderer r = go.GetComponent<Renderer>();
        Material m = new Material(Shader.Find("Standard"));
        m.color = color;
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", color * .15f);
        r.material = m;
        return m;
    }

    private void OnGUI()
    {
        float statusWidth = Mathf.Max(180f, Screen.width - 24f);
        GUI.Box(new Rect(12, 12, statusWidth, 112), "ESCAPE ROOM\n" + feedback + "\nTime: " + elapsed.ToString("0.0") + "s");
        if (IsComplete) return;
        float buttonH = Mathf.Clamp(Screen.height * .085f, 44f, 58f);
        float gap = 6f;
        float startX = 12f;
        float availableWidth = Mathf.Max(180f, Screen.width - startX * 2f - gap * 3f);
        float buttonW = availableWidth / 4f;
        float y = Screen.height - buttonH - 14f;
        for (int i = 1; i <= 3; i++)
        {
            int selected = i;
            if (GUI.Button(new Rect(startX + (i - 1) * (buttonW + gap), y, buttonW, buttonH), "CONSOLE " + i))
                PressConsole(selected);
        }
        if (GUI.Button(new Rect(startX + 3 * (buttonW + gap), y, buttonW, buttonH), "RESET"))
            ResetSequence();
    }
}
