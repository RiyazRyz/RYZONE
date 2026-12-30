using System;
using UnityEngine;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

/// <summary>
/// Local-only voice note recorder for the team-invite screen.
/// Records up to 20 seconds and supports preview/discard. It does not upload audio.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(AudioSource))]
public sealed class InviteVoiceMessageRecorder : MonoBehaviour
{
    public const int MaximumSeconds = 20;

    public event Action RecordingStarted;
    public event Action<AudioClip> PreviewReady;
    public event Action<string> StatusChanged;

    [SerializeField] private AudioSource previewSource;
    [SerializeField, Range(8000, 48000)] private int sampleRate = 16000;

    private string activeDevice;
    private AudioClip recordingClip;
    private float recordingStartedAt;
    private bool recording;
    private bool permissionPending;

    public bool IsRecording => recording;
    public AudioClip CurrentPreview => recordingClip;

    private void Awake()
    {
        if (previewSource == null) previewSource = GetComponent<AudioSource>();
        previewSource.playOnAwake = false;
        previewSource.loop = false;
    }

    public void RequestRecord()
    {
        if (recording || permissionPending) return;
        if (Microphone.devices == null || Microphone.devices.Length == 0)
        {
            StatusChanged?.Invoke("No microphone is available.");
            return;
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
        {
            permissionPending = true;
            var callbacks = new PermissionCallbacks();
            callbacks.PermissionGranted += _ => { permissionPending = false; BeginRecording(); };
            callbacks.PermissionDenied += _ => { permissionPending = false; StatusChanged?.Invoke("Microphone permission was denied."); };
            callbacks.PermissionDeniedAndDontAskAgain += _ => { permissionPending = false; StatusChanged?.Invoke("Microphone permission is disabled in device settings."); };
            Permission.RequestUserPermission(Permission.Microphone, callbacks);
            return;
        }
#endif
        BeginRecording();
    }

    private void BeginRecording()
    {
        if (recording || Microphone.devices.Length == 0) return;
        DiscardPreview();
        activeDevice = Microphone.devices[0];
        recordingClip = Microphone.Start(activeDevice, false, MaximumSeconds, sampleRate);
        if (recordingClip == null)
        {
            StatusChanged?.Invoke("Could not start microphone recording.");
            return;
        }

        recordingStartedAt = Time.realtimeSinceStartup;
        recording = true;
        RecordingStarted?.Invoke();
        StatusChanged?.Invoke("Recording. Maximum length: 20 seconds.");
    }

    private void Update()
    {
        if (!recording) return;
        if (Time.realtimeSinceStartup - recordingStartedAt >= MaximumSeconds)
            StopAndPreparePreview();
    }

    public void StopAndPreparePreview()
    {
        if (!recording) return;
        int samples = Microphone.GetPosition(activeDevice);
        Microphone.End(activeDevice);
        recording = false;

        if (recordingClip == null || samples <= 0)
        {
            recordingClip = null;
            StatusChanged?.Invoke("No audio was captured.");
            return;
        }

        samples = Mathf.Min(samples, recordingClip.samples);
        float[] data = new float[samples * recordingClip.channels];
        recordingClip.GetData(data, 0);
        var trimmed = AudioClip.Create("InviteVoicePreview", samples,
            recordingClip.channels, recordingClip.frequency, false);
        trimmed.SetData(data, 0);
        Destroy(recordingClip);
        recordingClip = trimmed;

        PreviewReady?.Invoke(recordingClip);
        StatusChanged?.Invoke("Preview ready. Listen, then send through a future secure service or discard.");
    }

    public void PlayPreview()
    {
        if (recording || recordingClip == null) return;
        previewSource.Stop();
        previewSource.clip = recordingClip;
        previewSource.Play();
    }

    public void StopPreview()
    {
        if (previewSource != null) previewSource.Stop();
    }

    public void DiscardPreview()
    {
        StopPreview();
        if (recording)
        {
            Microphone.End(activeDevice);
            recording = false;
        }
        if (recordingClip != null)
        {
            Destroy(recordingClip);
            recordingClip = null;
        }
        StatusChanged?.Invoke("Voice preview discarded.");
    }

    private void OnDisable()
    {
        StopPreview();
        if (recording && !string.IsNullOrEmpty(activeDevice))
            Microphone.End(activeDevice);
        recording = false;
    }

    private void OnDestroy()
    {
        if (recordingClip != null) Destroy(recordingClip);
    }
}
