using System;
using UnityEngine;

/// <summary>
/// Local cooperative Mystery Box prototype. Each of four player slots receives
/// one private clue. Players share their clues and enter the four-digit code.
/// This single-device prototype does not implement networking or wallet writes.
/// </summary>
public sealed class MysteryBoxCoopMiniGame : MonoBehaviour
{
    [Serializable]
    public class PlayerClue
    {
        public string playerLabel = "Player";
        [TextArea(2, 4)] public string privateClue;
    }

    [Header("Four separate clue cards")]
    public PlayerClue[] clues =
    {
        new PlayerClue { playerLabel = "Player 1", privateClue = "Your clue: The first digit is 7." },
        new PlayerClue { playerLabel = "Player 2", privateClue = "Your clue: The second digit is 2." },
        new PlayerClue { playerLabel = "Player 3", privateClue = "Your clue: The third digit is 9." },
        new PlayerClue { playerLabel = "Player 4", privateClue = "Your clue: The fourth digit is 4." }
    };

    [Header("Box answer and reward preview")]
    [SerializeField] private string correctCode = "7294";
    [Min(1)] public int virtualCoinReward = 20;

    public event Action<int> CompletedLocally;
    public bool IsUnlocked { get; private set; }

    private int selectedPlayer;
    private string enteredCode = "";
    private string status = "Each player checks their own clue and shares it with the team.";
    private float elapsed;
    private Material boxMaterial;
    private MiniGameAudioFeedback audioFeedback;

    private void Start()
    {
        audioFeedback = GetComponent<MiniGameAudioFeedback>();
        if (audioFeedback == null) audioFeedback = gameObject.AddComponent<MiniGameAudioFeedback>();
        if (clues == null || clues.Length != 4)
            clues = new[]
            {
                new PlayerClue { playerLabel = "Player 1", privateClue = "The first digit is 7." },
                new PlayerClue { playerLabel = "Player 2", privateClue = "The second digit is 2." },
                new PlayerClue { playerLabel = "Player 3", privateClue = "The third digit is 9." },
                new PlayerClue { playerLabel = "Player 4", privateClue = "The fourth digit is 4." }
            };
        if (string.IsNullOrEmpty(correctCode) || correctCode.Length != 4)
            correctCode = "7294";
        BuildBox();
    }

    private void Update()
    {
        if (IsUnlocked) return;
        elapsed += Time.deltaTime;
        for (int i = 0; i < 10; i++)
            if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha0 + i)) || Input.GetKeyDown((KeyCode)((int)KeyCode.Keypad0 + i)))
                AddDigit(i.ToString());
        if (Input.GetKeyDown(KeyCode.Backspace)) RemoveDigit();
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) TryUnlock();
    }

    public void SelectPlayerClue(int playerIndex)
    {
        if (playerIndex < 0 || playerIndex >= 4) return;
        selectedPlayer = playerIndex;
        status = clues[selectedPlayer].playerLabel + "'s private clue is selected.";
    }

    public string GetSelectedClue()
    {
        if (clues == null || clues.Length != 4) return "Clues are not configured.";
        return clues[selectedPlayer].privateClue;
    }

    public void AddDigit(string digit)
    {
        if (IsUnlocked || string.IsNullOrEmpty(digit) || digit.Length != 1 || digit[0] < '0' || digit[0] > '9') return;
        if (enteredCode.Length >= 4) return;
        enteredCode += digit;
        if (audioFeedback != null) audioFeedback.PlayTap();
        status = "Code entered: " + enteredCode.Length + " / 4 digits.";
    }

    public void RemoveDigit()
    {
        if (IsUnlocked || enteredCode.Length == 0) return;
        enteredCode = enteredCode.Substring(0, enteredCode.Length - 1);
        status = "Last digit removed.";
    }

    public void ClearCode()
    {
        if (IsUnlocked) return;
        enteredCode = "";
        status = "Code cleared. Share clues and try again.";
    }

    public void TryUnlock()
    {
        if (IsUnlocked) return;
        if (enteredCode.Length != 4)
        {
            status = "Enter all four digits before opening the box.";
            return;
        }
        if (!string.Equals(enteredCode, correctCode, StringComparison.Ordinal))
        {
            status = "That code did not open the box. Compare all four clues.";
            if (audioFeedback != null) audioFeedback.PlayError();
            enteredCode = "";
            return;
        }
        IsUnlocked = true;
        status = "Mystery Box opened! Team puzzle complete.";
        if (audioFeedback != null) audioFeedback.PlayComplete();
        if (boxMaterial != null)
        {
            boxMaterial.color = new Color(.2f, .85f, .5f);
            boxMaterial.SetColor("_EmissionColor", new Color(.1f, .7f, .3f));
        }
        CompletedLocally?.Invoke(virtualCoinReward);
        Debug.Log("Mystery Box completed locally. Reward preview: " + virtualCoinReward + " virtual coins. No wallet was changed.");
    }

    private void BuildBox()
    {
        GameObject basePlatform = GameObject.CreatePrimitive(PrimitiveType.Cube);
        basePlatform.name = "Mystery Box Chamber Floor";
        basePlatform.transform.SetParent(transform, true);
        basePlatform.transform.position = new Vector3(0, -.25f, 0);
        basePlatform.transform.localScale = new Vector3(12, .5f, 10);
        SetMaterial(basePlatform, new Color(.1f, .13f, .17f));

        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = "Four Clue Mystery Box";
        box.transform.SetParent(transform, true);
        box.transform.position = new Vector3(0, 1.2f, 1.4f);
        box.transform.localScale = new Vector3(2.5f, 2.2f, 2.5f);
        boxMaterial = SetMaterial(box, new Color(.45f, .29f, .12f));

        for (int i = 0; i < 4; i++)
        {
            float angle = i * 90f;
            Vector3 pos = new Vector3(Mathf.Sin(angle * Mathf.Deg2Rad) * 3.5f, 1f,
                                      Mathf.Cos(angle * Mathf.Deg2Rad) * 3.5f);
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            marker.name = "Clue Station " + (i + 1);
            marker.transform.SetParent(transform, true);
            marker.transform.position = pos;
            marker.transform.localScale = new Vector3(1f, .25f, 1f);
            SetMaterial(marker, new Color(.15f + i * .12f, .5f, .8f - i * .1f));
        }
    }

    private static Material SetMaterial(GameObject target, Color color)
    {
        Renderer renderer = target.GetComponent<Renderer>();
        Material material = new Material(Shader.Find("Standard"));
        material.color = color;
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", color * .16f);
        renderer.material = material;
        return material;
    }

    private void OnGUI()
    {
        float uiScale = Mathf.Min(1f, Mathf.Min(Screen.width / 380f, Screen.height / 620f));
        Matrix4x4 previousMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(uiScale, uiScale, 1f));

        GUI.Box(new Rect(12, 12, 350, 118),
            "MYSTERY BOX — TEAM CLUE CHALLENGE\n" + status +
            "\nSelected: " + clues[selectedPlayer].playerLabel +
            "\nTime: " + elapsed.ToString("0.0") + "s");

        float top = 140;
        GUI.Box(new Rect(12, top, 350, 112), "PRIVATE CLUE — " + clues[selectedPlayer].playerLabel +
            "\n" + clues[selectedPlayer].privateClue);

        if (IsUnlocked)
        {
            GUI.Box(new Rect(12, top + 120, 350, 55), "BOX OPENED — TEAM COMPLETE");
            GUI.matrix = previousMatrix;
            return;
        }

        float tabW = 82;
        for (int i = 0; i < 4; i++)
        {
            int index = i;
            if (GUI.Button(new Rect(12 + i * (tabW + 5), top + 118, tabW, 42), "PLAYER " + (i + 1)))
                SelectPlayerClue(index);
        }

        GUI.Box(new Rect(12, top + 170, 350, 50), "SHARED CODE: " + enteredCode.PadRight(4, '_'));
        float keyW = 62, keyH = 45;
        for (int i = 1; i <= 9; i++)
        {
            int digit = i;
            int row = (i - 1) / 3;
            int col = (i - 1) % 3;
            if (GUI.Button(new Rect(12 + col * (keyW + 6), top + 230 + row * (keyH + 5), keyW, keyH), digit.ToString()))
                AddDigit(digit.ToString());
        }
        if (GUI.Button(new Rect(12, top + 380, keyW, keyH), "0")) AddDigit("0");
        if (GUI.Button(new Rect(12 + keyW + 6, top + 380, keyW, keyH), "DEL")) RemoveDigit();
        if (GUI.Button(new Rect(12 + (keyW + 6) * 2, top + 380, keyW, keyH), "CLEAR")) ClearCode();
        if (GUI.Button(new Rect(12 + (keyW + 6) * 3, top + 380, keyW, keyH), "OPEN")) TryUnlock();

        GUI.matrix = previousMatrix;
    }
}
