using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Optional Unity UI presenter for the Level 1 "Congratulations / Continue Now / Play Later" flow.
/// Progress is already saved by MysteryWorldsLevel1Progression before this UI is notified.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsLevel1StepCompletionUI : MonoBehaviour
{
    [Header("Required References")]
    [SerializeField] private MysteryWorldsLevel1Progression progression;
    [SerializeField] private MysteryWorldsLevel1EncounterBridge encounterBridge;
    [SerializeField] private GameObject completionPanel;
    [SerializeField] private Text titleText;
    [SerializeField] private Text messageText;
    [SerializeField] private Button continueNowButton;
    [SerializeField] private Button playLaterButton;

    [Header("Scene Navigation Events")]
    [SerializeField] private UnityEvent onPlayLaterRequested = new UnityEvent();
    [SerializeField] private UnityEvent onGoldenEggStepContinueRequested = new UnityEvent();

    private bool listenersRegistered;

    private void Awake()
    {
        if (completionPanel != null)
            completionPanel.SetActive(false);
    }

    private void OnEnable()
    {
        RegisterListeners();
        if (progression != null)
            progression.onCreatureVictoryConfirmed.AddListener(HandleCreatureVictory);
    }

    private void OnDisable()
    {
        if (progression != null)
            progression.onCreatureVictoryConfirmed.RemoveListener(HandleCreatureVictory);
        UnregisterListeners();
    }

    private void RegisterListeners()
    {
        if (listenersRegistered) return;
        if (continueNowButton != null)
            continueNowButton.onClick.AddListener(HandleContinueNow);
        if (playLaterButton != null)
            playLaterButton.onClick.AddListener(HandlePlayLater);
        listenersRegistered = true;
    }

    private void UnregisterListeners()
    {
        if (!listenersRegistered) return;
        if (continueNowButton != null)
            continueNowButton.onClick.RemoveListener(HandleContinueNow);
        if (playLaterButton != null)
            playLaterButton.onClick.RemoveListener(HandlePlayLater);
        listenersRegistered = false;
    }

    private void HandleCreatureVictory(int completedStep, string creatureId)
    {
        if (completionPanel == null || progression == null) return;

        completionPanel.SetActive(true);
        if (titleText != null)
            titleText.text = "Congratulations!";
        if (messageText != null)
        {
            messageText.text = progression.IsGoldenEggUnlocked
                ? "Step " + completedStep + " completed! All 14 creatures are defeated. The Golden Egg is now unlocked."
                : "Step " + completedStep + " completed! You can continue to the next mystery now or play later.";
        }

        if (continueNowButton != null)
            continueNowButton.interactable = true;
    }

    /// <summary>Continue immediately to the next creature; after Step 14, request the Golden Egg scene/reveal.</summary>
    public void HandleContinueNow()
    {
        if (progression == null) return;

        if (completionPanel != null)
            completionPanel.SetActive(false);

        if (progression.IsGoldenEggUnlocked)
        {
            onGoldenEggStepContinueRequested.Invoke();
            return;
        }

        if (encounterBridge == null || !encounterBridge.TryStartNextEncounter())
        {
            Debug.LogWarning("MYSTERY WORLDS: Could not start the next Level 1 encounter. Check the encounter bridge and scene wiring.", this);
            if (completionPanel != null)
                completionPanel.SetActive(true);
        }
    }

    /// <summary>Leave the completion panel closed and request the configured menu/home navigation.</summary>
    public void HandlePlayLater()
    {
        if (completionPanel != null)
            completionPanel.SetActive(false);
        onPlayLaterRequested.Invoke();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (progression == null)
            progression = FindObjectOfType<MysteryWorldsLevel1Progression>();
        if (encounterBridge == null)
            encounterBridge = FindObjectOfType<MysteryWorldsLevel1EncounterBridge>();
    }
#endif
}
