using System.Collections;
using UnityEngine;

/// <summary>
/// Optional cinematic feedback for the six Level 1 fantasy powers.
/// Assign lightweight ParticleSystems and AudioClips in the Inspector.
/// Uses a bounded local camera shake; no Cinemachine dependency.
/// </summary>
[DisallowMultipleComponent]
public sealed class Level1CinematicBattleFeedback : MonoBehaviour
{
    [Header("Power source")]
    [SerializeField] private Level1FantasyBattlePowers powerSource;

    [Header("Optional effects (index order)")]
    [Tooltip("0 Energy Shield, 1 Lightning Dash, 2 Healing Aura, 3 Thorn Shield, 4 Earth Roar, 5 Fury Aura.")]
    [SerializeField] private ParticleSystem[] powerParticles = new ParticleSystem[6];
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] powerSounds = new AudioClip[6];

    [Header("Camera feedback")]
    [SerializeField] private Transform cameraToShake;
    [SerializeField, Min(0f)] private float shakeDuration = 0.18f;
    [SerializeField, Min(0f)] private float shakeStrength = 0.045f;
    [SerializeField, Min(0f)] private float maximumShakeOffset = 0.08f;

    private Coroutine shakeRoutine;
    private Vector3 currentShakeOffset;

    private void Awake()
    {
        if (cameraToShake == null && Camera.main != null)
            cameraToShake = Camera.main.transform;
    }

    private void OnEnable()
    {
        if (powerSource == null)
            powerSource = GetComponent<Level1FantasyBattlePowers>();

        if (powerSource != null)
            powerSource.PowerActivated += HandlePowerActivated;
    }

    private void OnDisable()
    {
        if (powerSource != null)
            powerSource.PowerActivated -= HandlePowerActivated;

        if (shakeRoutine != null)
        {
            StopCoroutine(shakeRoutine);
            shakeRoutine = null;
        }

        ClearAppliedShakeOffset();
    }

    private void HandlePowerActivated(string powerName)
    {
        int index = GetPowerIndex(powerName);
        if (index < 0) return;

        if (powerParticles != null && index < powerParticles.Length && powerParticles[index] != null)
            powerParticles[index].Play();

        if (audioSource != null && powerSounds != null &&
            index < powerSounds.Length && powerSounds[index] != null)
            audioSource.PlayOneShot(powerSounds[index]);

        if (cameraToShake != null && shakeDuration > 0f && shakeStrength > 0f)
        {
            if (shakeRoutine != null)
                StopCoroutine(shakeRoutine);

            // Remove only our previous offset; preserve movement from the camera rig.
            ClearAppliedShakeOffset();
            shakeRoutine = StartCoroutine(ShakeCamera());
        }
    }

    private static int GetPowerIndex(string powerName)
    {
        switch (powerName)
        {
            case "Energy Shield": return 0;
            case "Lightning Dash": return 1;
            case "Healing Aura": return 2;
            case "Thorn Shield": return 3;
            case "Earth Roar": return 4;
            case "Fury Aura": return 5;
            default: return -1;
        }
    }

    private IEnumerator ShakeCamera()
    {
        float elapsed = 0f;

        while (elapsed < shakeDuration && cameraToShake != null)
        {
            elapsed += Time.deltaTime;
            float fade = 1f - Mathf.Clamp01(elapsed / shakeDuration);
            Vector2 random = Random.insideUnitCircle * shakeStrength * fade;
            Vector3 nextOffset = new Vector3(random.x, random.y, 0f);
            nextOffset = Vector3.ClampMagnitude(nextOffset, maximumShakeOffset);

            // Rebase every frame so camera-follow/aim movement remains intact.
            Vector3 rigPosition = cameraToShake.localPosition - currentShakeOffset;
            currentShakeOffset = nextOffset;
            cameraToShake.localPosition = rigPosition + currentShakeOffset;
            yield return null;
        }

        ClearAppliedShakeOffset();
        shakeRoutine = null;
    }

    private void ClearAppliedShakeOffset()
    {
        if (cameraToShake != null && currentShakeOffset != Vector3.zero)
            cameraToShake.localPosition -= currentShakeOffset;

        currentShakeOffset = Vector3.zero;
    }
}
