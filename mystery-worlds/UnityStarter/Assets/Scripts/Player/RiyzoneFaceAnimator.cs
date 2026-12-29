using UnityEngine;

/// <summary>
/// Lightweight facial animation bridge for a character mesh that already has
/// facial blendshapes. Blendshape indices are model-specific and must be set
/// in the Inspector after importing the final RIYZONE face mesh.
/// </summary>
public class RiyzoneFaceAnimator : MonoBehaviour
{
    [Header("Face Mesh")]
    [SerializeField] private SkinnedMeshRenderer faceMesh;

    [Header("Blendshape Indices (-1 disables a feature)")]
    [SerializeField] private int blinkLeftIndex = -1;
    [SerializeField] private int blinkRightIndex = -1;
    [SerializeField] private int mouthOpenIndex = -1;
    [SerializeField] private int smileIndex = -1;

    [Header("Blink")]
    [SerializeField, Min(0.1f)] private float blinkIntervalMin = 2.5f;
    [SerializeField, Min(0.1f)] private float blinkIntervalMax = 5.5f;
    [SerializeField, Min(0.01f)] private float blinkCloseSpeed = 18f;

    private float nextBlinkTime;
    private float blinkWeight;
    private bool blinking;
    private bool holdingBlink;
    private float reopenTime;

    private void Awake()
    {
        if (faceMesh == null)
            faceMesh = GetComponentInChildren<SkinnedMeshRenderer>();

        ScheduleNextBlink();
    }

    private void Update()
    {
        if (faceMesh == null || faceMesh.sharedMesh == null)
            return;

        if (!blinking && Time.time >= nextBlinkTime)
            blinking = true;

        if (blinking)
        {
            if (!holdingBlink)
            {
                blinkWeight = Mathf.MoveTowards(blinkWeight, 100f, blinkCloseSpeed * 100f * Time.deltaTime);
                if (blinkWeight >= 100f)
                {
                    holdingBlink = true;
                    reopenTime = Time.time + 0.08f;
                }
            }
            else if (Time.time >= reopenTime)
            {
                blinkWeight = Mathf.MoveTowards(blinkWeight, 0f, blinkCloseSpeed * 100f * Time.deltaTime);
                if (blinkWeight <= 0f)
                {
                    blinking = false;
                    holdingBlink = false;
                    ScheduleNextBlink();
                }
            }

            ApplyBlendshape(blinkLeftIndex, blinkWeight);
            ApplyBlendshape(blinkRightIndex, blinkWeight);
        }
    }

    /// <summary>Drive mouth opening from a normalized 0..1 voice/audio level.</summary>
    public void SetMouthOpen(float normalizedAmount)
    {
        ApplyBlendshape(mouthOpenIndex, Mathf.Clamp01(normalizedAmount) * 100f);
    }

    /// <summary>Set a neutral-to-smile expression from 0..1.</summary>
    public void SetSmile(float normalizedAmount)
    {
        ApplyBlendshape(smileIndex, Mathf.Clamp01(normalizedAmount) * 100f);
    }

    public void SetFaceMesh(SkinnedMeshRenderer renderer)
    {
        faceMesh = renderer;
    }

    private void ApplyBlendshape(int index, float weight)
    {
        if (faceMesh == null || faceMesh.sharedMesh == null)
            return;
        if (index < 0 || index >= faceMesh.sharedMesh.blendShapeCount)
            return;

        faceMesh.SetBlendShapeWeight(index, weight);
    }

    private void ScheduleNextBlink()
    {
        float min = Mathf.Max(0.1f, blinkIntervalMin);
        float max = Mathf.Max(min, blinkIntervalMax);
        nextBlinkTime = Time.time + Random.Range(min, max);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        blinkIntervalMin = Mathf.Max(0.1f, blinkIntervalMin);
        blinkIntervalMax = Mathf.Max(blinkIntervalMin, blinkIntervalMax);
        blinkCloseSpeed = Mathf.Max(0.01f, blinkCloseSpeed);
    }
#endif
}
