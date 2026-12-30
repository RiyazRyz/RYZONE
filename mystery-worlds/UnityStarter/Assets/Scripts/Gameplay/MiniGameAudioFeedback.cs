using UnityEngine;

/// <summary>
/// Small original procedural UI/gameplay sound cues for local mini-game prototypes.
/// Clips are generated at runtime; no third-party or copyrighted audio is used.
/// </summary>
[DisallowMultipleComponent]
public sealed class MiniGameAudioFeedback : MonoBehaviour
{
    [Range(0f, 1f)] public float volume = 0.35f;
    private AudioSource source;
    private AudioClip tapClip;
    private AudioClip errorClip;
    private AudioClip completeClip;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        if (source == null) source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;
        source.volume = volume;
        tapClip = CreateTone("MiniGame_Tap", 620f, 0.075f, 0.18f);
        errorClip = CreateTone("MiniGame_Error", 190f, 0.19f, 0.24f);
        completeClip = CreateSequence("MiniGame_Complete", new[] { 523f, 659f, 784f }, 0.13f);
    }

    public void PlayTap() { Play(tapClip); }
    public void PlayError() { Play(errorClip); }
    public void PlayComplete() { Play(completeClip); }

    private void Play(AudioClip clip)
    {
        if (source != null && clip != null)
        {
            source.volume = volume;
            source.PlayOneShot(clip);
        }
    }

    private static AudioClip CreateTone(string clipName, float frequency, float duration, float amplitude)
    {
        const int sampleRate = 22050;
        int count = Mathf.Max(1, Mathf.CeilToInt(sampleRate * duration));
        float[] samples = new float[count];
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)sampleRate;
            float fadeIn = Mathf.Clamp01(t / 0.012f);
            float fadeOut = Mathf.Clamp01((duration - t) / 0.035f);
            float envelope = fadeIn * fadeOut;
            float fundamental = Mathf.Sin(2f * Mathf.PI * frequency * t);
            float harmonic = Mathf.Sin(2f * Mathf.PI * frequency * 2.01f * t) * 0.16f;
            samples[i] = (fundamental + harmonic) * amplitude * envelope;
        }
        AudioClip clip = AudioClip.Create(clipName, count, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private static AudioClip CreateSequence(string clipName, float[] notes, float noteDuration)
    {
        const int sampleRate = 22050;
        int noteSamples = Mathf.CeilToInt(sampleRate * noteDuration);
        int count = noteSamples * notes.Length;
        float[] samples = new float[count];
        for (int note = 0; note < notes.Length; note++)
        {
            for (int i = 0; i < noteSamples; i++)
            {
                float t = i / (float)sampleRate;
                float local = i / (float)noteSamples;
                float envelope = Mathf.Clamp01(local / 0.08f) * Mathf.Clamp01((1f - local) / 0.22f);
                samples[note * noteSamples + i] = Mathf.Sin(2f * Mathf.PI * notes[note] * t) * 0.22f * envelope;
            }
        }
        AudioClip clip = AudioClip.Create(clipName, count, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
