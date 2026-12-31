using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Scalable Android graphics defaults for MYSTERY WORLDS.
/// Auto selection is a starting point based on reported device memory, not a
/// guarantee of performance or a substitute for profiling the actual GPU.
/// </summary>
internal static class MysteryWorldsAndroidGraphicsProfile
{
    internal enum Tier
    {
        Low = 0,
        Balanced = 1,
        High = 2
    }

    private const string TierPreferenceKey = "MW.GraphicsTier";
    private const int AutoTierValue = -1;

    internal static Tier SelectedTier { get; private set; } = Tier.Balanced;
    internal static bool IsAutoMode => PlayerPrefs.GetInt(TierPreferenceKey, AutoTierValue) == AutoTierValue;

    internal static void ApplyAuto()
    {
        int savedTier = PlayerPrefs.GetInt(TierPreferenceKey, AutoTierValue);
        if (savedTier >= (int)Tier.Low && savedTier <= (int)Tier.High)
        {
            Apply((Tier)savedTier);
            Debug.Log("MYSTERY WORLDS Android graphics profile: manual " + SelectedTier);
            return;
        }

        int systemMemoryMb = SystemInfo.systemMemorySize;
        int graphicsMemoryMb = SystemInfo.graphicsMemorySize;

        // GPU memory is often unavailable or reported as zero on Android.
        // Recognize the Immortalis-G715 / Mali-G715 family used by Dimensity 9200
        // devices as a high-tier GPU when sufficient system RAM is reported.
        string gpuName = SystemInfo.graphicsDeviceName ?? string.Empty;
        bool isG715ClassGpu =
            gpuName.IndexOf("G715", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
            gpuName.IndexOf("Immortalis", System.StringComparison.OrdinalIgnoreCase) >= 0;

        if (systemMemoryMb >= 8192 &&
            (graphicsMemoryMb >= 4096 || isG715ClassGpu))
            Apply(Tier.High);
        else if (systemMemoryMb >= 6144 &&
                 (graphicsMemoryMb == 0 || graphicsMemoryMb >= 2048))
            Apply(Tier.Balanced);
        else
            Apply(Tier.Low);

        Debug.Log(
            "MYSTERY WORLDS Android graphics profile: auto " + SelectedTier +
            " | system RAM reported: " + systemMemoryMb + " MB" +
            " | graphics memory reported: " + graphicsMemoryMb + " MB" +
            " | GPU: " + SystemInfo.graphicsDeviceName);
    }

    /// <summary>Persists a user-selected graphics tier for the next startup.</summary>
    internal static void SetManualTier(Tier tier)
    {
        if (tier < Tier.Low || tier > Tier.High)
            tier = Tier.Balanced;

        PlayerPrefs.SetInt(TierPreferenceKey, (int)tier);
        PlayerPrefs.Save();
        Apply(tier);
    }

    /// <summary>Returns graphics selection to automatic device-based mode.</summary>
    internal static void UseAutoTier()
    {
        PlayerPrefs.SetInt(TierPreferenceKey, AutoTierValue);
        PlayerPrefs.Save();
        ApplyAuto();
    }

    internal static void Apply(Tier tier)
    {
        SelectedTier = tier;
        QualitySettings.vSyncCount = 0;
        QualitySettings.maximumLODLevel = 0;
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;

        // Apply scalable render resolution and MSAA to the active URP asset.
        // Keep the native display resolution; renderScale controls internal 3D resolution.
        UniversalRenderPipelineAsset urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (urp != null)
        {
            switch (tier)
            {
                case Tier.High:
                    urp.renderScale = 1.0f;
                    urp.msaaSampleCount = 4;
                    break;
                case Tier.Balanced:
                    urp.renderScale = 0.9f;
                    urp.msaaSampleCount = 2;
                    break;
                default:
                    urp.renderScale = 0.75f;
                    urp.msaaSampleCount = 1;
                    break;
            }
        }
        else
        {
            Debug.LogWarning("MYSTERY WORLDS: active render pipeline is not URP; scalable URP render settings were not applied.");
        }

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
