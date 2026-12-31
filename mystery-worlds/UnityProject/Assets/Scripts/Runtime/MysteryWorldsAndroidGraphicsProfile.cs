using UnityEngine;

/// <summary>
/// Scalable Android graphics defaults for MYSTERY WORLDS.
/// Auto selection is a starting point based on reported device memory, not a
/// guarantee of performance or a substitute for profiling the actual GPU.
/// </summary>
internal static class MysteryWorldsAndroidGraphicsProfile
{
    internal enum Tier
    {
        Low,
        Balanced,
        High
    }

    internal static Tier SelectedTier { get; private set; } = Tier.Balanced;

    internal static void ApplyAuto()
    {
        int systemMemoryMb = SystemInfo.systemMemorySize;
        int graphicsMemoryMb = SystemInfo.graphicsMemorySize;

        // Avoid assuming an unknown/zero GPU-memory report means a powerful GPU.
        if (systemMemoryMb >= 8192 && graphicsMemoryMb >= 4096)
            Apply(Tier.High);
        else if (systemMemoryMb >= 6144 && graphicsMemoryMb >= 2048)
            Apply(Tier.Balanced);
        else
            Apply(Tier.Low);

        Debug.Log(
            "MYSTERY WORLDS Android graphics profile: " + SelectedTier +
            " | system RAM reported: " + systemMemoryMb + " MB" +
            " | graphics memory reported: " + graphicsMemoryMb + " MB" +
            " | GPU: " + SystemInfo.graphicsDeviceName);
    }

    internal static void Apply(Tier tier)
    {
        SelectedTier = tier;
        QualitySettings.vSyncCount = 0;
        QualitySettings.maximumLODLevel = 0;
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;

        switch (tier)
        {
            case Tier.High:
                Application.targetFrameRate = 60;
                QualitySettings.antiAliasing = 4;
                QualitySettings.shadowResolution = ShadowResolution.High;
                QualitySettings.shadowCascades = 2;
                QualitySettings.shadowDistance = 80f;
                QualitySettings.lodBias = 1.8f;
                QualitySettings.pixelLightCount = 3;
                break;

            case Tier.Balanced:
                Application.targetFrameRate = 60;
                QualitySettings.antiAliasing = 2;
                QualitySettings.shadowResolution = ShadowResolution.Medium;
                QualitySettings.shadowCascades = 2;
                QualitySettings.shadowDistance = 55f;
                QualitySettings.lodBias = 1.25f;
                QualitySettings.pixelLightCount = 2;
                break;

            default:
                Application.targetFrameRate = 30;
                QualitySettings.antiAliasing = 0;
                QualitySettings.shadowResolution = ShadowResolution.Low;
                QualitySettings.shadowCascades = 1;
                QualitySettings.shadowDistance = 30f;
                QualitySettings.lodBias = 0.8f;
                QualitySettings.pixelLightCount = 1;
                break;
        }
    }
}
