using System;
using UnityEngine;

namespace MysteryWorlds.Characters
{
    /// <summary>
    /// Connects authored Animator states to configured facial-expression presets.
    /// Requires MysteryWorldsHeroFacialExpressionDriver and real Animator clips.
    /// It does not create facial shapes, presets, or body animation clips.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Animator))]
    public sealed class MysteryWorldsHeroFacialAnimatorBridge : MonoBehaviour
    {
        [Serializable]
        private sealed class StateExpression
        {
            [Tooltip("Animator state full path, for example Base Layer.Locomotion.")]
            public string animatorStateFullPath = "Base Layer.Locomotion";
            [Tooltip("Expression preset name configured on the facial driver.")]
            public string expressionPreset = "Neutral";
            [Min(0.01f)] public float transitionSeconds = 0.16f;
        }

        [Header("References")]
        [SerializeField] private Animator animator;
        [SerializeField] private MysteryWorldsHeroFacialExpressionDriver facialDriver;
        [SerializeField] private int animatorLayer;

        [Header("State to Expression Mapping")]
        [SerializeField] private StateExpression[] mappings =
        {
            new StateExpression { animatorStateFullPath = "Base Layer.Locomotion", expressionPreset = "Neutral" },
            new StateExpression { animatorStateFullPath = "Base Layer.Jump", expressionPreset = "Focused" },
            new StateExpression { animatorStateFullPath = "Base Layer.Hit", expressionPreset = "Alert" },
            new StateExpression { animatorStateFullPath = "Base Layer.Recovery", expressionPreset = "Neutral" }
        };

        [Header("Optional Automatic Blink")]
        [SerializeField] private bool automaticBlink = true;
        [SerializeField, Min(1f)] private float minimumBlinkInterval = 2.5f;
        [SerializeField, Min(1f)] private float maximumBlinkInterval = 5.5f;

        private int lastStateHash;
        private float nextBlinkTime;
        private bool referencesReady;

        private void Reset()
        {
            animator = GetComponent<Animator>();
            facialDriver = GetComponentInChildren<MysteryWorldsHeroFacialExpressionDriver>(true);
        }

        private void Awake()
        {
            if (animator == null)
                animator = GetComponent<Animator>();

            referencesReady = animator != null && facialDriver != null;
            if (!referencesReady)
            {
                Debug.LogWarning(
                    "Hero facial Animator bridge needs an Animator and a configured facial expression driver.",
                    this);
                enabled = false;
                return;
            }

            lastStateHash = int.MinValue;
            ScheduleNextBlink();
        }

        private void Update()
        {
            if (!referencesReady || animatorLayer < 0 || animatorLayer >= animator.layerCount)
                return;

            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(animatorLayer);
            if (!animator.IsInTransition(animatorLayer) && state.fullPathHash != lastStateHash)
            {
                lastStateHash = state.fullPathHash;
                ApplyMappedExpression(state);
            }

            if (automaticBlink && Time.time >= nextBlinkTime)
            {
                facialDriver.Blink();
                ScheduleNextBlink();
            }
        }

        private void ApplyMappedExpression(AnimatorStateInfo state)
        {
            if (mappings == null)
                return;

            foreach (StateExpression mapping in mappings)
            {
                if (mapping == null || string.IsNullOrWhiteSpace(mapping.animatorStateFullPath))
                    continue;

                if (state.IsName(mapping.animatorStateFullPath))
                {
                    if (!facialDriver.SetExpression(mapping.expressionPreset, mapping.transitionSeconds))
                    {
                        Debug.LogWarning(
                            "Hero facial preset not found or driver not ready: " + mapping.expressionPreset,
                            this);
                    }
                    return;
                }
            }
        }

        private void ScheduleNextBlink()
        {
            float min = Mathf.Max(1f, minimumBlinkInterval);
            float max = Mathf.Max(min, maximumBlinkInterval);
            nextBlinkTime = Time.time + UnityEngine.Random.Range(min, max);
        }
    }
}
