using UnityEngine;

/// <summary>
/// Presentation-only controller for the in-world Friends Live TV.
/// Assign a TV Renderer and a RenderTexture supplied by the future WebRTC
/// video compositor. This component does not capture, transmit, or receive media.
/// </summary>
[DisallowMultipleComponent]
public sealed class FriendsLiveTVDisplay : MonoBehaviour
{
    [SerializeField] private Renderer screenRenderer;
    [SerializeField] private RenderTexture callCompositeTexture;
    [SerializeField] private string textureProperty = "_BaseMap";
    [SerializeField] private bool showIdleScreenWhenNoCall = true;

    private MaterialPropertyBlock propertyBlock;
    private bool callDisplayEnabled;

    public bool CallDisplayEnabled => callDisplayEnabled;

    private void Awake()
    {
        if (screenRenderer == null)
            screenRenderer = GetComponent<Renderer>();
        propertyBlock = new MaterialPropertyBlock();
        ShowIdleScreen();
    }

    // Reveals the TV only. It does not join a call or enable devices.
    public void OpenDisplay()
    {
        callDisplayEnabled = true;
        if (screenRenderer != null)
            screenRenderer.enabled = true;
        ApplyTexture(callCompositeTexture);
    }

    // Called by the future WebRTC compositor adapter when its 2x2 texture is ready.
    public void SetCallCompositeTexture(RenderTexture texture)
    {
        callCompositeTexture = texture;
        if (callDisplayEnabled)
            ApplyTexture(callCompositeTexture);
    }

    // Hides the TV without changing camera/mic consent.
    public void MinimiseDisplay()
    {
        callDisplayEnabled = false;
        if (screenRenderer != null)
            screenRenderer.enabled = false;
    }

    // Leaves the display idle; call teardown belongs to the call service.
    public void ShowIdleScreen()
    {
        callDisplayEnabled = false;
        if (screenRenderer != null)
        {
            screenRenderer.enabled = showIdleScreenWhenNoCall;
            ApplyTexture(null);
        }
    }

    private void ApplyTexture(Texture texture)
    {
        if (screenRenderer == null)
            return;
        if (propertyBlock == null)
            propertyBlock = new MaterialPropertyBlock();
        screenRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetTexture(textureProperty, texture);
        screenRenderer.SetPropertyBlock(propertyBlock);
    }

    private void OnDisable()
    {
        callDisplayEnabled = false;
    }
}