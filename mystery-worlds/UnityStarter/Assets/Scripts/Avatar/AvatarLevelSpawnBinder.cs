using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Connects an approved avatar profile to a level's visual character mount.
/// Add one binder to each level's player rig and assign its mount/default
/// visual plus the same avatar prefab catalogue. The gameplay controller
/// should remain on the player root; only the visual child is replaced.
/// </summary>
public class AvatarLevelSpawnBinder : MonoBehaviour
{
    [Serializable]
    public class AvatarPrefabEntry
    {
        [Tooltip("Opaque avatar asset ID saved in the approved player profile.")]
        public string avatarAssetId;
        public GameObject avatarPrefab;
    }

    [Header("Profile source")]
    [SerializeField] private ApprovedAvatarSaveLoad avatarProfile;

    [Header("Level character mount")]
    [SerializeField] private Transform avatarMount;
    [SerializeField] private GameObject defaultAvatarVisual;

    [Header("Approved avatar catalogue")]
    [SerializeField] private List<AvatarPrefabEntry> avatarPrefabs =
        new List<AvatarPrefabEntry>();

    [Header("Spawn placement")]
    [SerializeField] private Vector3 localPosition;
    [SerializeField] private Vector3 localEulerAngles;
    [SerializeField] private Vector3 localScale = Vector3.one;

    private GameObject spawnedAvatar;

    private void Start()
    {
        ApplyApprovedAvatarForLevel();
    }

    /// <summary>
    /// Call again after a player approves or changes their avatar in-game.
    /// Each level scene's binder uses the same saved profile and catalogue.
    /// </summary>
    public bool ApplyApprovedAvatarForLevel()
    {
        if (avatarMount == null)
        {
            Debug.LogWarning("AvatarLevelSpawnBinder: Avatar mount is not assigned.", this);
            return false;
        }

        if (avatarProfile == null)
        {
            Debug.LogWarning("AvatarLevelSpawnBinder: Profile source is not assigned.", this);
            ShowDefaultAvatar();
            return false;
        }

        // Refresh local profile data in case this level was opened after a
        // scene transition or the profile was saved by another UI component.
        avatarProfile.LoadApprovedAvatar();

        if (!avatarProfile.HasApprovedAvatar)
        {
            ShowDefaultAvatar();
            return false;
        }

        GameObject prefab = FindPrefab(avatarProfile.ActiveAvatarId);
        if (prefab == null)
        {
            Debug.LogWarning(
                "No approved avatar prefab is registered for asset ID: " +
                avatarProfile.ActiveAvatarId, this);
            ShowDefaultAvatar();
            return false;
        }

        if (spawnedAvatar != null)
            Destroy(spawnedAvatar);

        if (defaultAvatarVisual != null)
            defaultAvatarVisual.SetActive(false);

        spawnedAvatar = Instantiate(prefab, avatarMount);
        spawnedAvatar.transform.localPosition = localPosition;
        spawnedAvatar.transform.localRotation = Quaternion.Euler(localEulerAngles);
        spawnedAvatar.transform.localScale = localScale;
        return true;
    }

    private GameObject FindPrefab(string avatarAssetId)
    {
        if (string.IsNullOrWhiteSpace(avatarAssetId))
            return null;

        AvatarPrefabEntry entry = avatarPrefabs.Find(item =>
            item != null &&
            string.Equals(item.avatarAssetId, avatarAssetId, StringComparison.Ordinal) &&
            item.avatarPrefab != null);

        return entry != null ? entry.avatarPrefab : null;
    }

    private void ShowDefaultAvatar()
    {
        if (spawnedAvatar != null)
        {
            Destroy(spawnedAvatar);
            spawnedAvatar = null;
        }

        if (defaultAvatarVisual != null)
            defaultAvatarVisual.SetActive(true);
    }

    private void OnDestroy()
    {
        if (spawnedAvatar != null)
            Destroy(spawnedAvatar);
    }
}
