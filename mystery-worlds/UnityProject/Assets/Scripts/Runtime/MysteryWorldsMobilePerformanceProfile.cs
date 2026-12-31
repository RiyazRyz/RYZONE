using UnityEngine;

/// <summary>
/// Conservative mobile defaults for MYSTERY WORLDS.
/// This is a baseline only; final values must be profiled on target Android devices.
/// </summary>
internal static class MysteryWorldsMobilePerformanceProfile
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Apply()
    {
        Application.targetFrameRate = 60;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        // Balanced defaults: avoid forcing expensive effects on every Android device.
        QualitySettings.vSyncCount = 0;
        QualitySettings.antiAliasing = 2;
        QualitySettings.shadowResolution = ShadowResolution.Medium;
        QualitySettings.shadowCascades = 2;
        QualitySettings.shadowDistance = 55f;
        QualitySettings.lodBias = 1.25f;
        QualitySettings.maximumLODLevel = 0;
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;

        // Select a scalable profile using reported system/GPU memory.
        MysteryWorldsAndroidGraphicsProfile.ApplyAuto();
    }
}
