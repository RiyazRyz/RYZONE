using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Two independent fantasy-power slots. A slot only activates the exact
/// ability assigned to it; it never falls back to another selected power.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsTwoPowerSlots : MonoBehaviour
{
    [System.Serializable]
    public sealed class PowerSlotEvent : UnityEvent<int, string> { }

    [Header("Assigned powers")]
    [SerializeField] private MysteryWorldsPowerAbility slotOne;
    [SerializeField] private MysteryWorldsPowerAbility slotTwo;

    [Header("Events for HUD and inventory")]
    [SerializeField] private PowerSlotEvent onPowerAssigned = new PowerSlotEvent();
    [SerializeField] private PowerSlotEvent onPowerActivated = new PowerSlotEvent();

    public MysteryWorldsPowerAbility SlotOne => slotOne;
    public MysteryWorldsPowerAbility SlotTwo => slotTwo;

    public float GetCooldownRemaining(int slotIndex)
    {
        MysteryWorldsPowerAbility ability = GetSlot(slotIndex);
        return ability != null ? ability.CooldownRemaining : 0f;
    }

    public float GetCooldownProgress(int slotIndex)
    {
        MysteryWorldsPowerAbility ability = GetSlot(slotIndex);
        return ability != null ? ability.CooldownProgress : 1f;
    }

    public string GetPowerName(int slotIndex)
    {
        MysteryWorldsPowerAbility ability = GetSlot(slotIndex);
        return ability != null ? ability.DisplayName : "EMPTY";
    }

    /// <summary>
    /// Called by the player's power inventory/selection menu.
    /// slotIndex is 0 for left slot and 1 for right slot.
    /// </summary>
    public bool AssignPower(int slotIndex, MysteryWorldsPowerAbility ability)
    {
        if (slotIndex < 0 || slotIndex > 1 || ability == null) return false;
        if (!ability.isActiveAndEnabled) return false;

        if (slotIndex == 0) slotOne = ability;
        else slotTwo = ability;

        onPowerAssigned.Invoke(slotIndex, ability.DisplayName);
        return true;
    }

    /// <summary>Clears only the requested slot; the other slot is unchanged.</summary>
    public void ClearPower(int slotIndex)
    {
        if (slotIndex == 0) slotOne = null;
        else if (slotIndex == 1) slotTwo = null;
        else return;

        onPowerAssigned.Invoke(slotIndex, "EMPTY");
    }

    /// <summary>Activates only the power assigned to this exact slot.</summary>
    public bool ActivateSlot(int slotIndex)
    {
        MysteryWorldsPowerAbility ability = GetSlot(slotIndex);
        if (ability == null)
        {
            Debug.LogWarning("MYSTERY WORLDS: Power slot " + (slotIndex + 1) + " is empty.");
            return false;
        }

        if (!ability.TryActivate(gameObject))
        {
            Debug.Log("MYSTERY WORLDS: " + ability.DisplayName + " is not ready or could not activate.");
            return false;
        }

        onPowerActivated.Invoke(slotIndex, ability.DisplayName);
        return true;
    }

    private MysteryWorldsPowerAbility GetSlot(int slotIndex)
    {
        if (slotIndex == 0) return slotOne;
        if (slotIndex == 1) return slotTwo;
        return null;
    }
}
