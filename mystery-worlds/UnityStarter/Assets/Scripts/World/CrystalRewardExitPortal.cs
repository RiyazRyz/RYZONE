using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Exit portal for the Crystal Reward Room. It only activates after the
/// Ancient Crystal Relic has been collected on this device.
/// Place this on the portal trigger and assign the portal visual and player.
/// </summary>
[RequireComponent(typeof(Collider))]
public sealed class CrystalRewardExitPortal : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private GameObject portalVisual;
    [SerializeField] private string nextSceneName = "MysteryForest_Test";

    [Header("Progress")]
    [SerializeField] private string relicSaveKey = "MW_AncientCrystalRelic_Collected";

    [Header("Portal")]
    [SerializeField, Min(0.5f)] private float interactDistance = 2.5f;
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private float rotationSpeed = 22f;

    private bool unlocked;
    private bool insideTrigger;

    private void Reset()
    {
        Collider trigger = GetComponent<Collider>();
        trigger.isTrigger = true;
    }

    private void Awake()
    {
        Collider trigger = GetComponent<Collider>();
        trigger.isTrigger = true;
        RefreshUnlockState();
    }

    private void Update()
    {
        RefreshUnlockState();

        if (unlocked && portalVisual != null && portalVisual.activeSelf)
            portalVisual.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);

        if (!unlocked || player == null || !insideTrigger)
            return;

        if (Input.GetKeyDown(interactKey))
            TryEnterPortal();
    }

    public void RefreshUnlockState()
    {
        unlocked = PlayerPrefs.GetInt(relicSaveKey, 0) == 1;
        if (portalVisual != null)
            portalVisual.SetActive(unlocked);
    }

    /// <summary>Connect this method to a mobile UI interaction button.</summary>
    public bool TryEnterPortal()
    {
        if (!unlocked || player == null)
            return false;

        if (Vector3.Distance(player.position, transform.position) > interactDistance)
            return false;

        if (string.IsNullOrWhiteSpace(nextSceneName) ||
            !Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            Debug.LogWarning("Crystal Reward exit: destination scene is not in Build Settings: " + nextSceneName);
            return false;
        }

        SceneManager.LoadScene(nextSceneName);
        return true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (player != null && (other.transform == player || other.transform.IsChildOf(player)))
            insideTrigger = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (player != null && (other.transform == player || other.transform.IsChildOf(player)))
            insideTrigger = false;
    }

    private void OnGUI()
    {
        if (!insideTrigger)
            return;

        string message = unlocked
            ? "Press E / tap Enter to leave the Crystal Room"
            : "The exit portal is sealed. Find the Ancient Crystal Relic.";
        GUI.Label(new Rect(20f, 54f, 480f, 30f), message);
    }
}
