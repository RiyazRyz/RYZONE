using System;
using UnityEngine;

/// <summary>
/// Lightweight, opt-in ambient motion for MYSTERY WORLDS environments.
/// Assign real scene objects in the Inspector; this component creates no placeholder art.
/// Wind is transform sway, water is UV scrolling, clouds drift, and birds follow waypoints.
/// Water requires a shader that reads the configured texture scale/offset property.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsWorldMotion : MonoBehaviour
{
    [Serializable]
    public sealed class SwayTarget
    {
        public Transform target;
        [Min(0f)] public float angleDegrees = 2f;
        [Min(0.01f)] public float cyclesPerSecond = 0.18f;
        [Min(0f)] public float phaseOffset;
        [NonSerialized] internal Quaternion initialLocalRotation;
    }

    [Serializable]
    public sealed class DriftTarget
    {
        public Transform target;
        public Vector3 localDirection = Vector3.right;
        [Min(0f)] public float unitsPerSecond = 0.15f;
        [Min(0.1f)] public float wrapDistance = 20f;
        [NonSerialized] internal Vector3 initialLocalPosition;
        [NonSerialized] internal float travelled;
        [NonSerialized] internal Vector3 direction;
    }

    [Serializable]
    public sealed class WaterTarget
    {
        public Renderer target;
        public string textureTransformProperty = "_BaseMap_ST";
        public Vector2 uvSpeed = new Vector2(0.025f, 0.01f);
        public Vector2 uvScale = Vector2.one;
        [NonSerialized] internal MaterialPropertyBlock block;
        [NonSerialized] internal int propertyId;
        [NonSerialized] internal Vector2 offset;
    }

    [Serializable]
    public sealed class FlightPath
    {
        public Transform flyer;
        public Transform[] waypoints;
        [Min(0.1f)] public float speed = 4f;
        [Min(0.1f)] public float turnSpeed = 3f;
        [Min(0.01f)] public float arrivalDistance = 1f;
        [NonSerialized] internal int nextWaypoint;
    }

    [Header("Wind: assign foliage branches, flower stems, or cape/hair bones")]
    public SwayTarget[] swayTargets;

    [Header("Ambient drift: assign cloud meshes or floating particles")]
    public DriftTarget[] driftTargets;

    [Header("Water: assign river/waterfall renderers using a scrolling-UV shader")]
    public WaterTarget[] waterTargets;

    [Header("Flying creatures: assign an original bird/creature rig and waypoint transforms")]
    public FlightPath[] flightPaths;

    [Header("Global")]
    [Range(0f, 2f)] public float motionScale = 1f;
    public bool useUnscaledTime;

    private void Awake()
    {
        if (swayTargets != null)
        {
            foreach (var item in swayTargets)
            {
                if (item == null || item.target == null) continue;
                item.initialLocalRotation = item.target.localRotation;
            }
        }

        if (driftTargets != null)
        {
            foreach (var item in driftTargets)
            {
                if (item == null || item.target == null) continue;
                item.initialLocalPosition = item.target.localPosition;
                item.direction = item.localDirection.sqrMagnitude > 0.0001f
                    ? item.localDirection.normalized : Vector3.right;
                item.travelled = 0f;
            }
        }

        if (waterTargets != null)
        {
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

        if (flightPaths != null)
        {
            foreach (var path in flightPaths)
            {
                if (path == null || path.waypoints == null || path.waypoints.Length == 0)
                    continue;
                path.nextWaypoint = FindFirstValidWaypoint(path, 0);
            }
        }
    }

    private void Update()
    {
        float dt = (useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime) * motionScale;
        if (dt <= 0f) return;

        UpdateSway(dt);
        UpdateDrift(dt);
        UpdateWater(dt);
        UpdateFlight(dt);
    }

    private void UpdateSway(float dt)
    {
        if (swayTargets == null) return;
        float time = useUnscaledTime ? Time.unscaledTime : Time.time;
        foreach (var item in swayTargets)
        {
            if (item == null || item.target == null) continue;
            float phase = (time * item.cyclesPerSecond + item.phaseOffset) * Mathf.PI * 2f;
            float angle = Mathf.Sin(phase) * item.angleDegrees;
            item.target.localRotation = item.initialLocalRotation *
                Quaternion.Euler(angle, 0f, angle * 0.35f);
        }
    }

    private void UpdateDrift(float dt)
    {
        if (driftTargets == null) return;
        foreach (var item in driftTargets)
        {
            if (item == null || item.target == null) continue;
            float step = item.unitsPerSecond * dt;
            item.target.localPosition += item.direction * step;
            item.travelled += step;
            if (item.travelled >= item.wrapDistance)
            {
                item.target.localPosition = item.initialLocalPosition;
                item.travelled = 0f;
            }
        }
    }

    private void UpdateWater(float dt)
    {
        if (waterTargets == null) return;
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

    private void UpdateFlight(float dt)
    {
        if (flightPaths == null) return;
        foreach (var path in flightPaths)
        {
            if (path == null || path.flyer == null || path.waypoints == null ||
                path.waypoints.Length == 0) continue;

            Transform waypoint = GetWaypoint(path, path.nextWaypoint);
            if (waypoint == null)
            {
                path.nextWaypoint = FindFirstValidWaypoint(path, path.nextWaypoint + 1);
                waypoint = GetWaypoint(path, path.nextWaypoint);
                if (waypoint == null) continue;
            }

            Vector3 toTarget = waypoint.position - path.flyer.position;
            if (toTarget.sqrMagnitude <= path.arrivalDistance * path.arrivalDistance)
            {
                path.nextWaypoint = FindFirstValidWaypoint(path, path.nextWaypoint + 1);
                waypoint = GetWaypoint(path, path.nextWaypoint);
                if (waypoint == null) continue;
                toTarget = waypoint.position - path.flyer.position;
            }

            if (toTarget.sqrMagnitude > 0.0001f)
            {
                Quaternion desired = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
                path.flyer.rotation = Quaternion.Slerp(
                    path.flyer.rotation, desired, path.turnSpeed * dt);
                path.flyer.position = Vector3.MoveTowards(
                    path.flyer.position, waypoint.position, path.speed * dt);
            }
        }
    }

    private static Transform GetWaypoint(FlightPath path, int index)
    {
        if (path.waypoints == null || index < 0 || index >= path.waypoints.Length)
            return null;
        return path.waypoints[index];
    }

    private static int FindFirstValidWaypoint(FlightPath path, int start)
    {
        if (path.waypoints == null || path.waypoints.Length == 0) return -1;
        for (int i = 0; i < path.waypoints.Length; i++)
        {
            int index = (start + i) % path.waypoints.Length;
            if (path.waypoints[index] != null) return index;
        }
        return -1;
    }
}
