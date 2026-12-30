using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Small HUD binding for a friend who is eligible to join an active match.
/// A trusted friends/match service must call SetVerifiedJoinOffer only after
/// authenticating the friend and validating the invite. This UI never grants access.
/// </summary>
[DisallowMultipleComponent]
public sealed class MatchJoinCurrentGameUI : MonoBehaviour
{
    [SerializeField] private MatchPartyCreatureRoster roster;
    [SerializeField] private Button joinCurrentGameButton;
    [SerializeField] private Text rosterStatusLabel;
    [SerializeField] private Text joinButtonLabel;

    public event Action JoinCurrentGameRequested;

    private bool verifiedJoinOffer;

    private void Awake()
    {
        if (joinCurrentGameButton != null)
            joinCurrentGameButton.onClick.AddListener(RequestJoin);
    }

    private void OnEnable()
    {
        if (roster == null) roster = FindObjectOfType<MatchPartyCreatureRoster>();
        if (roster != null) roster.RosterChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        if (roster != null) roster.RosterChanged -= Refresh;
    }

    private void OnDestroy()
    {
        if (joinCurrentGameButton != null)
            joinCurrentGameButton.onClick.RemoveListener(RequestJoin);
    }

    /// <summary>
    /// Call true only for a signed-in friend with a valid accepted invite
    /// and an available match slot, as confirmed by the trusted service.
    /// </summary>
    public void SetVerifiedJoinOffer(bool available)
    {
        verifiedJoinOffer = available;
        Refresh();
    }

    private void RequestJoin()
    {
        if (!CanShowJoin()) return;
        // The server adapter must revalidate the slot and invite at click time.
        JoinCurrentGameRequested?.Invoke();
        verifiedJoinOffer = false;
        Refresh();
    }

    private bool CanShowJoin()
    {
        return verifiedJoinOffer && roster != null && roster.CanJoinMidMatch;
    }

    private void Refresh()
    {
        int active = roster != null ? roster.ActivePlayerCount : 0;
        int creatures = roster != null ? roster.ActiveCreatureCount : 0;
        if (rosterStatusLabel != null)
            rosterStatusLabel.text = active + "/4 PLAYERS  •  " + creatures + " COMPANION CREATURES";

        bool visible = CanShowJoin();
        if (joinCurrentGameButton != null)
            joinCurrentGameButton.gameObject.SetActive(visible);
        if (joinButtonLabel != null)
            joinButtonLabel.text = "JOIN CURRENT GAME";
    }
}
