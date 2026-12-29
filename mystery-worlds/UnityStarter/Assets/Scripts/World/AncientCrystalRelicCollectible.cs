using UnityEngine;

/// <summary>
/// Runtime collectible for the Ancient Crystal Relic in the hidden reward room.
/// Assign the player Transform and relic visual in the Inspector.
/// Mobile UI can call TryCollect() from an interaction button.
/// </summary>
public sealed class AncientCrystalRelicCollectible : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private GameObject relicVisual;

    [Header("Interaction")]
    [SerializeField, Min(0.5f)] private float collectDistance = 2.4f;
    [SerializeField] private KeyCode keyboardKey = KeyCode.E;
    [SerializeField] private string saveKey = "MW_AncientCrystalRelic_Collected";

    [Header("Visual Motion")]
    [SerializeField] private float rotationSpeed = 35f;
    [SerializeField] private float bobHeight = 0.16f;
    [SerializeField] private float bobSpeed = 1.6f;

    private Vector3 startLocalPosition;
    private bool collected;

    public bool IsCollected => collected;

    private void Awake()
    {
        if (relicVisual == null)
            relicVisual = gameObject;

        startLocalPosition = relicVisual.transform.localPosition;
        collected = PlayerPrefs.GetInt(saveKey, 0) == 1;

        if (collected)
            relicVisual.SetActive(false);
    }

    private void Update()
    {
        if (collected || relicVisual == null || !relicVisual.activeSelf)
            return;

        relicVisual.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
        Vector3 position = startLocalPosition;
        position.y += Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        relicVisual.transform.localPosition = position;

        if (player == null)
            return;

        if (Vector3.Distance(player.position, relicVisual.transform.position) <= collectDistance &&
            Input.GetKeyDown(keyboardKey))
        {
            TryCollect();
        }
    }

    /// <summary>
    /// Call this from a mobile interaction button. Returns true only on first collection.
    /// </summary>
    public bool TryCollect()
    {
        if (collected || player == null || relicVisual == null)
            return false;

        if (Vector3.Distance(player.position, relicVisual.transform.position) > collectDistance)
            return false;

        collected = true;
        PlayerPrefs.SetInt(saveKey, 1);
        PlayerPrefs.Save();
        relicVisual.SetActive(false);
        Debug.Log("Ancient Crystal Relic collected. Saved locally.");
        return true;
    }

    private void OnGUI()
    {
        if (collected)
        {
            GUI.Label(new Rect(20f, 20f, 320f, 30f), "Ancient Crystal Relic collected!");
            return;
        }

        if (player == null || relicVisual == null || !relicVisual.activeSelf)
            return;

        if (Vector3.Distance(player.position, relicVisual.transform.position) <= collectDistance)
            GUI.Label(new Rect(20f, 20f, 360f, 30f), "Press E / tap Collect to claim the Ancient Crystal Relic");
    }

    /// <summary>Reset helper for testing a fresh playthrough in the Editor.</summary>
    [ContextMenu("Reset Relic Collection Save")]
    private void ResetCollectionSave()
    {
        PlayerPrefs.DeleteKey(saveKey);
        PlayerPrefs.Save();
        collected = false;
        if (relicVisual != null)
            relicVisual.SetActive(true);
    }
}
