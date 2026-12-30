using UnityEngine;

/// <summary>
/// Connects the Rest & Play menu to the three existing local mini-game prototypes.
/// One device runs one local prototype instance; playerCount is informational only.
/// This does not create a networked multiplayer room or grant coins.
/// </summary>
[DefaultExecutionOrder(-100)]
public sealed class RestAndPlayMiniGameLauncher : MonoBehaviour
{
    [SerializeField] private RestAndPlayRoomMenuUI menu;
    private GameObject activeGameRoot;
    private Camera gameCamera;
    private Light gameLight;
    private RestAndPlayRoomMenuUI.MiniGame lastGame;
    private int lastPlayerCount = 1;

    private void Awake()
    {
        if (menu == null) menu = FindObjectOfType<RestAndPlayRoomMenuUI>();
        if (menu != null) menu.GameLaunchRequested += Launch;
        else Debug.LogWarning("RestAndPlayMiniGameLauncher: add RestAndPlayRoomMenuUI to the scene.");
    }

    private void OnDestroy()
    {
        if (menu != null) menu.GameLaunchRequested -= Launch;
    }

    private void Launch(RestAndPlayRoomMenuUI.MiniGame game, int selectedPlayerCount)
    {
        lastGame = game;
        lastPlayerCount = Mathf.Clamp(selectedPlayerCount, 1, 4);
        if (activeGameRoot != null) Destroy(activeGameRoot);
        if (menu != null) menu.HideMenu();
        activeGameRoot = new GameObject("Rest And Play - " + game);
        EnsureCamera(game);
        EnsureLight();

        switch (game)
        {
            case RestAndPlayRoomMenuUI.MiniGame.LightMaze:
                activeGameRoot.AddComponent<LightMazeMiniGame>();
                PositionCamera(new Vector3(18f, 34f, 18f), new Vector3(18f, 0f, 18f), 48f);
                break;
            case RestAndPlayRoomMenuUI.MiniGame.EscapeRoom:
                activeGameRoot.AddComponent<EscapeRoomMiniGame>();
                PositionCamera(new Vector3(0f, 10f, -15f), new Vector3(0f, 1.5f, 0f), 55f);
                break;
            case RestAndPlayRoomMenuUI.MiniGame.MysteryBoxChallenge:
                activeGameRoot.AddComponent<MysteryBoxCoopMiniGame>();
                PositionCamera(new Vector3(0f, 9f, -15f), new Vector3(0f, 1f, 0f), 55f);
                break;
        }

        Debug.Log("Rest & Play local prototype launched: " + game +
            ". Selected room size: " + Mathf.Clamp(selectedPlayerCount, 1, 4) +
            ". This is not network multiplayer.");
    }

    private void OnGUI()
    {
        if (activeGameRoot == null) return;
        float margin = 12f;
        float buttonWidth = Mathf.Max(90f, (Screen.width - margin * 3f) * 0.5f);
        float buttonHeight = Mathf.Clamp(Screen.height * 0.065f, 44f, 56f);
        float buttonY = 12f;
        float restartX = margin;
        float backX = Screen.width - margin - buttonWidth;

        if (GUI.Button(new Rect(restartX, buttonY, buttonWidth, buttonHeight), "RESTART"))
            Launch(lastGame, lastPlayerCount);

        if (GUI.Button(new Rect(backX, buttonY, buttonWidth, buttonHeight), "BACK TO ROOM"))
        {
            Destroy(activeGameRoot);
            activeGameRoot = null;
            if (menu != null) menu.ShowMenu();
        }
    }

    private void EnsureCamera(RestAndPlayRoomMenuUI.MiniGame game)
    {
        if (gameCamera == null)
        {
            gameCamera = Camera.main;
            if (gameCamera == null)
            {
                GameObject cameraObject = new GameObject("Rest And Play Camera");
                gameCamera = cameraObject.AddComponent<Camera>();
                cameraObject.tag = "MainCamera";
            }
        }
        gameCamera.enabled = true;
        if (gameCamera.GetComponent<AudioListener>() == null &&
            FindObjectOfType<AudioListener>() == null)
            gameCamera.gameObject.AddComponent<AudioListener>();
    }

    private void EnsureLight()
    {
        if (gameLight == null)
        {
            gameLight = FindObjectOfType<Light>();
            if (gameLight == null)
            {
                GameObject lightObject = new GameObject("Rest And Play Key Light");
                gameLight = lightObject.AddComponent<Light>();
                gameLight.type = LightType.Directional;
                gameLight.intensity = 1.15f;
            }
        }
        gameLight.enabled = true;
    }

    private void PositionCamera(Vector3 position, Vector3 target, float fieldOfView)
    {
        if (gameCamera == null) return;
        gameCamera.transform.position = position;
        gameCamera.transform.rotation = Quaternion.LookRotation(target - position, Vector3.up);
        gameCamera.fieldOfView = fieldOfView;
        gameCamera.clearFlags = CameraClearFlags.Skybox;
    }
}
