using UnityEngine;

/// <summary>
/// Audio mixer-by-script for the Veyrwing flight prototype.
/// Assign original, licensed or self-created clips in the Inspector.
/// No sound recordings are bundled with this script.
/// </summary>
[DisallowMultipleComponent]
public sealed class VeyrwingFlightAudio : MonoBehaviour
{
    [Header("Original Audio Clips")]
    [SerializeField] private AudioClip creatureCall;
    [SerializeField] private AudioClip wingFlapLoop;
    [SerializeField] private AudioClip flightWindLoop;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource creatureSource;
    [SerializeField] private AudioSource wingSource;
    [SerializeField] private AudioSource windSource;

    [Header("Mix")]
    [SerializeField, Range(0f, 1f)] private float creatureCallVolume = 0.7f;
    [SerializeField, Range(0f, 1f)] private float wingVolume = 0.65f;
    [SerializeField, Range(0f, 1f)] private float windVolume = 0.45f;
    [SerializeField, Min(0.1f)] private float windFullSpeed = 12f;
    [SerializeField, Min(0.1f)] private float fadeSpeed = 2f;

    private float targetWingVolume;
    private float targetWindVolume;

    private void Awake()
    {
        creatureSource = EnsureSource(creatureSource, "Veyrwing Creature Voice", false);
        wingSource = EnsureSource(wingSource, "Veyrwing Wing Movement", true);
        windSource = EnsureSource(windSource, "Veyrwing Flight Wind", true);

        wingSource.clip = wingFlapLoop;
        windSource.clip = flightWindLoop;
        wingSource.volume = 0f;
        windSource.volume = 0f;
        if (wingSource.clip != null) wingSource.Play();
        if (windSource.clip != null) windSource.Play();
    }

    private AudioSource EnsureSource(AudioSource source, string sourceName, bool loop)
    {
        if (source == null) source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = loop;
        source.spatialBlend = 1f;
        source.dopplerLevel = 0.15f;
        source.rolloffMode = AudioRolloffMode.Logarithmic;
        source.minDistance = 3f;
        source.maxDistance = 55f;
        source.name = sourceName;
        return source;
    }

    public void PlayCreatureCall()
    {
        if (creatureSource == null || creatureCall == null) return;
        creatureSource.PlayOneShot(creatureCall, creatureCallVolume);
    }

    public void SetFlightAudio(bool flying, float speed, bool landing)
    {
        float intensity = flying ? Mathf.Clamp01(speed / windFullSpeed) : 0f;
        targetWingVolume = flying ? wingVolume * Mathf.Lerp(0.45f, 1f, intensity) : 0f;
        targetWindVolume = flying && !landing ? windVolume * intensity : 0f;
        if (landing) targetWindVolume *= 0.35f;
    }

    private void Update()
    {
        if (wingSource == null || windSource == null) return;
        wingSource.volume = Mathf.MoveTowards(wingSource.volume, targetWingVolume,
            fadeSpeed * Time.deltaTime);
        windSource.volume = Mathf.MoveTowards(windSource.volume, targetWindVolume,
            fadeSpeed * Time.deltaTime);
        if (wingSource.clip != null && !wingSource.isPlaying && targetWingVolume > 0.01f)
            wingSource.Play();
        if (windSource.clip != null && !windSource.isPlaying && targetWindVolume > 0.01f)
            windSource.Play();
    }
}
