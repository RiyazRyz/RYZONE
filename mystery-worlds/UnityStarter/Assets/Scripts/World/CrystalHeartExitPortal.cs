using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Exit unlocked only after the Crystal Heart memory trial is completed.</summary>
public sealed class CrystalHeartExitPortal : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private GameObject portalVisual;
    [SerializeField] private string nextSceneName = "MysteryForest_Test";
    [SerializeField, Min(0.5f)] private float interactDistance = 3f;
    private bool unlocked;

    public void Configure(Transform playerTransform, GameObject visual, string destinationScene)
    {
        player = playerTransform;
        portalVisual = visual;
        if (!string.IsNullOrWhiteSpace(destinationScene)) nextSceneName = destinationScene;
        if (portalVisual != null) portalVisual.SetActive(false);
    }

    public void Unlock()
    {
        unlocked = true;
        if (portalVisual != null) portalVisual.SetActive(true);
    }

    private void Update()
    {
        if (unlocked && portalVisual != null)
            portalVisual.transform.Rotate(Vector3.up, 28f * Time.deltaTime, Space.World);
        if (unlocked && player != null &&
            Vector3.Distance(player.position, transform.position) <= interactDistance &&
            Input.GetKeyDown(KeyCode.E))
            TryEnter();
    }

    public bool TryEnter()
    {
        if (!unlocked || player == null ||
            Vector3.Distance(player.position, transform.position) > interactDistance)
            return false;
        if (string.IsNullOrWhiteSpace(nextSceneName) || !Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            Debug.LogWarning("Crystal Heart portal: destination scene is not in Build Settings: " + nextSceneName);
            return false;
        }
        SceneManager.LoadScene(nextSceneName);
        return true;
    }

    private void OnGUI()
    {
        if (!unlocked || player == null ||
            Vector3.Distance(player.position, transform.position) > interactDistance) return;
        GUI.Box(new Rect((Screen.width - 390f) * 0.5f, Screen.height - 138f, 390f, 34f),
            "CRYSTAL HEART PORTAL: Press E / INTERACT to return");
    }
}