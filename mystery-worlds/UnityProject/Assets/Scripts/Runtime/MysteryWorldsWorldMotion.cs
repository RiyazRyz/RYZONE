using System;
using UnityEngine;

/// <summary>
/// MYSTERY WORLDS environmental motion is deliberately restricted to water surfaces.
/// Static scenery (terrain, mountains, trees, flowers, clouds, buildings and landmarks)
/// must not be moved by this component. Character locomotion belongs to the player
/// controller and Animator, not this environmental component.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsWorldMotion : MonoBehaviour
{
    [Serializable]
    public sealed class WaterTarget
    {
        public Renderer target;
        [Tooltip("Must match a texture transform property read by the assigned water shader.")]
        public string textureTransformProperty = "_BaseMap_ST";
        public Vector2 uvSpeed = new Vector2(0.025f, 0.01f);
        public Vector2 uvScale = Vector2.one;
        [NonSerialized] internal MaterialPropertyBlock block;
        [NonSerialized] internal int propertyId;
        [NonSerialized] internal Vector2 offset;
    }

    [Header("Only moving environment elements: river and waterfall water surfaces")]
    public WaterTarget[] waterTargets;

    [Header("Global water animation")]
    [Range(0f, 2f)] public float motionScale = 1f;
    public bool useUnscaledTime;

    private void Awake()
    {
        if (waterTargets == null) return;
        foreach (var item in waterTargets)
        {
            if (item == null || item.target == null) continue;
            item.block = new MaterialPropertyBlock();
            item.propertyId = Shader.PropertyToID(
                string.IsNullOrWhiteSpace(item.textureTransformProperty)
                    ? "_BaseMap_ST" : item.textureTransformProperty);
            item.offset = Vector2.zero;
        }
    }

    private void Update()
    {
        float dt = (useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime) * motionScale;
        if (dt <= 0f || waterTargets == null) return;

        foreach (var item in waterTargets)
        {
            if (item == null || item.target == null || item.block == null) continue;

            item.offset += item.uvSpeed * dt;
            item.offset.x = Mathf.Repeat(item.offset.x, 1f);
            item.offset.y = Mathf.Repeat(item.offset.y, 1f);

            item.target.GetPropertyBlock(item.block);
            item.block.SetVector(item.propertyId, new Vector4(
                item.uvScale.x, item.uvScale.y, item.offset.x, item.offset.y));
            item.target.SetPropertyBlock(item.block);
        }
    }
}
