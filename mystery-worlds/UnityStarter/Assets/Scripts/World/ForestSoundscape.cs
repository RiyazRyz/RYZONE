using UnityEngine;

/// <summary>
/// Audio routing prototype for the Living Forest.
/// Assign authored AudioClips in the Inspector; this script does not include recordings.
/// </summary>
public class ForestSoundscape : MonoBehaviour
{
    [Header("Assign audio clips in the Unity Inspector")]
    public AudioClip forestWind;
    public AudioClip waterfall;
    public AudioClip daytimeBirds;
    public AudioClip nightInsects;
    public AudioClip ambientMusic;

    [Header("Mix")]
    [Range(0f, 1f)] public float masterVolume = 0.7f;
    [Range(0f, 1f)] public float ambienceVolume = 0.65f;
    [Range(0f, 1f)] public float musicVolume = 0.25f;
    public float fadeSpeed = 1.5f;

    private AudioSource windSource;
    private AudioSource waterfallSource;
    private AudioSource birdsSource;
    private AudioSource insectsSource;
    private AudioSource musicSource;
    private Light sun;

    private void Start()
    {
        Light[] lights = FindObjectsOfType<Light>();
        foreach (Light lightItem in lights)
            if (lightItem.type == LightType.Directional) { sun = lightItem; break; }

        windSource = CreateLoop("Forest Wind Audio", forestWind, 0.28f, 0.85f);
        waterfallSource = CreateLoop("Waterfall Audio", waterfall, 0.55f, 1f);
        birdsSource = CreateLoop("Day Birds Audio", daytimeBirds, 0f, 0.9f);
        insectsSource = CreateLoop("Night Insects Audio", nightInsects, 0f, 0.85f);
        musicSource = CreateLoop("Forest Ambient Music", ambientMusic, musicVolume, 1f);
    }

    private void Update()
    {
        float daylight = sun != null ? Mathf.Clamp01(sun.intensity / 1.1f) : 1f;
        float night = 1f - Mathf.SmoothStep(0.08f, 0.55f, daylight);
        float ambience = masterVolume * ambienceVolume;

        Fade(windSource, ambience * 0.28f);
        Fade(waterfallSource, ambience * 0.55f);
        Fade(birdsSource, ambience * Mathf.Lerp(0.9f, 0f, night));
        Fade(insectsSource, ambience * Mathf.Lerp(0f, 0.85f, night));
        Fade(musicSource, masterVolume * musicVolume);
    }

    private AudioSource CreateLoop(string objectName, AudioClip clip, float volume, float spatialBlend)
    {
        GameObject sourceObject = new GameObject(objectName);
        sourceObject.transform.SetParent(transform, false);
        AudioSource source = sourceObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.loop = true;
        source.playOnAwake = false;
        source.volume = volume;
        source.spatialBlend = spatialBlend;
        source.rolloffMode = AudioRolloffMode.Logarithmic;
        source.minDistance = 5f;
        source.maxDistance = 45f;
        if (clip != null) source.Play();
        return source;
    }

    private void Fade(AudioSource source, float target)
    {
        if (source == null || source.clip == null) return;
        if (!source.isPlaying && target > 0.001f) source.Play();
        source.volume = Mathf.MoveTowards(source.volume, target, fadeSpeed * Time.deltaTime);
        if (source.isPlaying && source.volume <= 0.001f && target <= 0.001f)
            source.Pause();
    }
}
