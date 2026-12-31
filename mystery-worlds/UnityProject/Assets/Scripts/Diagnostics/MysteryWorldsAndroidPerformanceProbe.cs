using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Profiling;

/// <summary>
/// Optional on-device diagnostics overlay for Android performance checks.
/// Attach to a test scene only. It observes runtime metrics and does not
/// change quality settings, frame-rate targets, VFX, or gameplay state.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsAndroidPerformanceProbe : MonoBehaviour
{
    [Header("Diagnostics")]
    [SerializeField] private bool showOverlay = true;
    [SerializeField, Min(1f)] private float logIntervalSeconds = 5f;
    [SerializeField, Min(1f)] private float averagingWindowSeconds = 5f;

    private readonly Queue<float> frameTimes = new Queue<float>();
    private float elapsed;
    private float logElapsed;
    private float windowFrameTimeTotal;
    private int windowFrameCount;
    private float lastFps;
    private float averageFps;
    private float minimumFps = float.MaxValue;
    private float maximumFps;
    private GUIStyle labelStyle;
    private GUIStyle panelStyle;

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;
        if (dt <= 0f) return;

        lastFps = 1f / dt;
        frameTimes.Enqueue(dt);
        windowFrameTimeTotal += dt;
        windowFrameCount++;
        elapsed += dt;
        logElapsed += dt;

        while (elapsed > averagingWindowSeconds && frameTimes.Count > 0)
        {
            float removed = frameTimes.Dequeue();
            elapsed -= removed;
        }

        if (windowFrameCount > 0)
            averageFps = windowFrameCount / Mathf.Max(windowFrameTimeTotal, 0.0001f);

        minimumFps = Mathf.Min(minimumFps, lastFps);
        maximumFps = Mathf.Max(maximumFps, lastFps);

        if (logElapsed >= logIntervalSeconds)
        {
            Debug.Log(BuildReport());
            logElapsed = 0f;
            windowFrameTimeTotal = 0f;
            windowFrameCount = 0;
            minimumFps = float.MaxValue;
            maximumFps = 0f;
        }
    }

    private string BuildReport()
    {
        long allocatedMb = Profiler.GetTotalAllocatedMemoryLong() / (1024L * 1024L);
        long reservedMb = Profiler.GetTotalReservedMemoryLong() / (1024L * 1024L);
        var sb = new StringBuilder(512);
        sb.AppendLine("MYSTERY WORLDS ANDROID PERFORMANCE");
        sb.AppendLine("Device: " + SystemInfo.deviceModel);
        sb.AppendLine("OS: " + SystemInfo.operatingSystem);
        sb.AppendLine("GPU: " + SystemInfo.graphicsDeviceName);
        sb.AppendLine("Resolution: " + Screen.width + "x" + Screen.height);
        sb.AppendLine("Quality: " + QualitySettings.names[QualitySettings.GetQualityLevel()]);
        sb.AppendLine("FPS current/average/min/max: " +
            lastFps.ToString("0.0") + "/" + averageFps.ToString("0.0") + "/" +
            (minimumFps == float.MaxValue ? 0f : minimumFps).ToString("0.0") + "/" +
            maximumFps.ToString("0.0"));
        sb.AppendLine("Frame time: " + (Time.unscaledDeltaTime * 1000f).ToString("0.0") + " ms");
        sb.AppendLine("Unity memory allocated/reserved: " + allocatedMb + "/" + reservedMb + " MB");
        sb.AppendLine("GPU memory (reported): " + SystemInfo.graphicsMemorySize + " MB");
        sb.AppendLine("Target frame rate: " + Application.targetFrameRate +
            " | VSync: " + QualitySettings.vSyncCount);
        sb.Append("Capture repeated runs in the same scene; compare average FPS and frame-time spikes.");
        return sb.ToString();
    }

    private void OnGUI()
    {
        if (!showOverlay) return;

        if (labelStyle == null)
        {
            labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = Mathf.Max(12, Screen.width / 55),
                normal = { textColor = Color.white },
                wordWrap = true
            };
            panelStyle = new GUIStyle(GUI.skin.box);
        }

        string report = BuildReport();
        float width = Mathf.Min(Screen.width - 20f, 560f);
        float height = Mathf.Min(Screen.height - 20f, 300f);
        GUI.Box(new Rect(10f, 10f, width, height), GUIContent.none, panelStyle);
        GUI.Label(new Rect(20f, 18f, width - 20f, height - 16f), report, labelStyle);
    }
}
