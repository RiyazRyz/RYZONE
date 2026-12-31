using UnityEngine;

/// <summary>
/// Conservative frame-time watchdog. It does not read battery temperature;
/// sustained slow frames are only an indirect signal of load or thermal throttling.
/// It only lowers automatic graphics settings and never overrides manual selection.
/// </summary>
internal sealed class MysteryWorldsRuntimePerformanceMonitor : MonoBehaviour
{
    private const float SampleWindowSeconds = 2f;
    private const int SlowWindowsBeforeDowngrade = 3;
    private const float SlowFrameMultiplier = 1.35f;
    private const float DowngradeCooldownSeconds = 20f;

    private float sampleTime;
    private float accumulatedFrameTime;
    private int frameCount;
    private int consecutiveSlowWindows;
    private float cooldownRemaining;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (FindObjectOfType<MysteryWorldsRuntimePerformanceMonitor>() != null)
            return;

        var host = new GameObject("MYSTERY WORLDS Runtime Performance Monitor");
        DontDestroyOnLoad(host);
        host.AddComponent<MysteryWorldsRuntimePerformanceMonitor>();
    }

    private void Update()
    {
        if (!MysteryWorldsAndroidGraphicsProfile.IsAutoMode)
            return;

        if (cooldownRemaining > 0f)
            cooldownRemaining -= Time.unscaledDeltaTime;

        accumulatedFrameTime += Time.unscaledDeltaTime;
        frameCount++;
        sampleTime += Time.unscaledDeltaTime;

        if (sampleTime < SampleWindowSeconds)
            return;

        float averageFrameTime = accumulatedFrameTime / Mathf.Max(1, frameCount);
        float targetFrameTime = 1f / Mathf.Max(1, Application.targetFrameRate);
        bool isSlow = averageFrameTime > targetFrameTime * SlowFrameMultiplier;

        consecutiveSlowWindows = isSlow ? consecutiveSlowWindows + 1 : 0;

        sampleTime = 0f;
        accumulatedFrameTime = 0f;
        frameCount = 0;

        if (cooldownRemaining > 0f ||
            consecutiveSlowWindows < SlowWindowsBeforeDowngrade)
            return;

        var current = MysteryWorldsAndroidGraphicsProfile.SelectedTier;
        if (current == MysteryWorldsAndroidGraphicsProfile.Tier.High)
        {
            MysteryWorldsAndroidGraphicsProfile.Apply(
                MysteryWorldsAndroidGraphicsProfile.Tier.Balanced);
            Debug.LogWarning("MYSTERY WORLDS: sustained slow frames; automatic graphics lowered to Balanced.");
        }
        else if (current == MysteryWorldsAndroidGraphicsProfile.Tier.Balanced)
        {
            MysteryWorldsAndroidGraphicsProfile.Apply(
                MysteryWorldsAndroidGraphicsProfile.Tier.Low);
            Debug.LogWarning("MYSTERY WORLDS: sustained slow frames; automatic graphics lowered to Low.");
        }

        consecutiveSlowWindows = 0;
        cooldownRemaining = DowngradeCooldownSeconds;
    }
}
