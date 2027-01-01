using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MysteryWorlds.Characters
{
    /// <summary>
    /// Drives authored facial blendshapes on a Hero face mesh.
    /// This component does not create blendshapes, facial rigs, or animation clips.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MysteryWorldsHeroFacialExpressionDriver : MonoBehaviour
    {
        [Serializable]
        private sealed class Channel
        {
            public string blendshapeName = "Blink";
            [Range(0f, 100f)] public float neutralWeight;
            [NonSerialized] public int index = -1;
        }

        [Serializable]
        private sealed class ExpressionValue
        {
            public string channelName;
            [Range(0f, 100f)] public float weight = 100f;
        }

        [Serializable]
        private sealed class ExpressionPreset
        {
            public string expressionName = "Neutral";
            public ExpressionValue[] values = new ExpressionValue[0];
        }

        [Header("Authored Face Mesh")]
        [SerializeField] private SkinnedMeshRenderer faceRenderer;
        [SerializeField] private Channel[] channels =
        {
            new Channel { blendshapeName = "Blink" },
            new Channel { blendshapeName = "JawOpen" },
            new Channel { blendshapeName = "BrowRaise" },
            new Channel { blendshapeName = "Smile" },
            new Channel { blendshapeName = "Frown" }
        };

        [Header("Expression Presets")]
        [SerializeField] private ExpressionPreset[] presets = new ExpressionPreset[0];
        [SerializeField, Min(0.01f)] private float defaultTransitionSeconds = 0.16f;

        private readonly float[] currentWeights = new float[0];
        private float[] runtimeCurrent;
        private float[] runtimeTarget;
        private Coroutine blinkRoutine;
        private bool ready;

        public bool IsReady { get { return ready; } }

        private void Awake()
        {
            Initialize();
        }

        private void OnEnable()
        {
            if (!ready)
                Initialize();
        }

        private void LateUpdate()
        {
            if (!ready || faceRenderer == null)
                return;

            for (int i = 0; i < channels.Length; i++)
            {
                float next = Mathf.MoveTowards(
                    runtimeCurrent[i],
                    runtimeTarget[i],
                    100f * Time.deltaTime / Mathf.Max(0.01f, defaultTransitionSeconds));
                runtimeCurrent[i] = next;
                faceRenderer.SetBlendShapeWeight(channels[i].index, next);
            }
        }

        private void OnDisable()
        {
            if (blinkRoutine != null)
            {
                StopCoroutine(blinkRoutine);
                blinkRoutine = null;
            }
        }

        private void Initialize()
        {
            ready = false;

            if (faceRenderer == null || faceRenderer.sharedMesh == null || channels == null)
                return;

            runtimeCurrent = new float[channels.Length];
            runtimeTarget = new float[channels.Length];

            for (int i = 0; i < channels.Length; i++)
            {
                channels[i].index = faceRenderer.sharedMesh.GetBlendShapeIndex(channels[i].blendshapeName);
                if (channels[i].index < 0)
                {
                    Debug.LogWarning(
                        "Hero facial blendshape not found: " + channels[i].blendshapeName,
                        this);
                    continue;
                }

                float initial = Mathf.Clamp(channels[i].neutralWeight, 0f, 100f);
                runtimeCurrent[i] = initial;
                runtimeTarget[i] = initial;
                faceRenderer.SetBlendShapeWeight(channels[i].index, initial);
            }

            ready = true;
        }

        /// <summary>Blend toward a configured expression preset by exact preset name.</summary>
        public bool SetExpression(string expressionName, float transitionSeconds = -1f)
        {
            if (!ready || string.IsNullOrWhiteSpace(expressionName) || presets == null)
                return false;

            ExpressionPreset selected = null;
            foreach (ExpressionPreset preset in presets)
            {
                if (preset != null && string.Equals(
                    preset.expressionName, expressionName, StringComparison.OrdinalIgnoreCase))
                {
                    selected = preset;
                    break;
                }
            }

            if (selected == null)
                return false;

            for (int i = 0; i < channels.Length; i++)
                runtimeTarget[i] = Mathf.Clamp(channels[i].neutralWeight, 0f, 100f);

            if (selected.values != null)
            {
                foreach (ExpressionValue value in selected.values)
                {
                    if (value == null || string.IsNullOrWhiteSpace(value.channelName))
                        continue;

                    int channelIndex = FindChannel(value.channelName);
                    if (channelIndex >= 0 && channels[channelIndex].index >= 0)
                        runtimeTarget[channelIndex] = Mathf.Clamp(value.weight, 0f, 100f);
                }
            }

            if (transitionSeconds > 0f)
                defaultTransitionSeconds = transitionSeconds;

            return true;
        }

        /// <summary>Set a single configured facial channel's target weight.</summary>
        public bool SetChannelWeight(string channelName, float weight)
        {
            if (!ready)
                return false;

            int index = FindChannel(channelName);
            if (index < 0 || channels[index].index < 0)
                return false;

            runtimeTarget[index] = Mathf.Clamp(weight, 0f, 100f);
            return true;
        }

        /// <summary>Play a simple authored Blink blendshape pulse if that channel exists.</summary>
        public bool Blink(float closeSeconds = 0.07f, float reopenSeconds = 0.09f)
        {
            if (!ready)
                return false;

            int blinkIndex = FindChannel("Blink");
            if (blinkIndex < 0 || channels[blinkIndex].index < 0)
                return false;

            if (blinkRoutine != null)
                StopCoroutine(blinkRoutine);

            blinkRoutine = StartCoroutine(BlinkRoutine(
                blinkIndex,
                Mathf.Max(0.01f, closeSeconds),
                Mathf.Max(0.01f, reopenSeconds)));
            return true;
        }

        private IEnumerator BlinkRoutine(int index, float closeSeconds, float reopenSeconds)
        {
            float start = runtimeCurrent[index];
            float elapsed = 0f;
            while (elapsed < closeSeconds)
            {
                elapsed += Time.deltaTime;
                runtimeTarget[index] = Mathf.Lerp(start, 100f, elapsed / closeSeconds);
                yield return null;
            }

            runtimeTarget[index] = 100f;
            yield return new WaitForSeconds(0.025f);

            elapsed = 0f;
            while (elapsed < reopenSeconds)
            {
                elapsed += Time.deltaTime;
                runtimeTarget[index] = Mathf.Lerp(100f, channels[index].neutralWeight, elapsed / reopenSeconds);
                yield return null;
            }

            runtimeTarget[index] = Mathf.Clamp(channels[index].neutralWeight, 0f, 100f);
            blinkRoutine = null;
        }

        private int FindChannel(string channelName)
        {
            if (channels == null || string.IsNullOrWhiteSpace(channelName))
                return -1;

            for (int i = 0; i < channels.Length; i++)
                if (string.Equals(channels[i].blendshapeName, channelName, StringComparison.OrdinalIgnoreCase))
                    return i;

            return -1;
        }
    }
}
