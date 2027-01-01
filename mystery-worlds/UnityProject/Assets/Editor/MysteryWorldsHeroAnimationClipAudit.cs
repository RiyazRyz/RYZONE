#if UNITY_EDITOR
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace MysteryWorlds.EditorTools
{
    /// <summary>
    /// Read-only quality gate for authored Hero animation clips.
    /// Checks clip metadata and curve evidence; it does not create or alter clips.
    /// </summary>
    public sealed class MysteryWorldsHeroAnimationClipAudit : EditorWindow
    {
        [System.Serializable]
        private sealed class ClipSlot
        {
            public string role;
            public AnimationClip clip;
            public bool shouldLoop;
        }

        [SerializeField] private List<ClipSlot> clips = new List<ClipSlot>
        {
            new ClipSlot { role = "Idle", shouldLoop = true },
            new ClipSlot { role = "Walk", shouldLoop = true },
            new ClipSlot { role = "Run", shouldLoop = true },
            new ClipSlot { role = "Jump", shouldLoop = false },
            new ClipSlot { role = "Fall", shouldLoop = true },
            new ClipSlot { role = "Land", shouldLoop = false },
            new ClipSlot { role = "Turn", shouldLoop = false },
            new ClipSlot { role = "Hit", shouldLoop = false },
            new ClipSlot { role = "Recovery", shouldLoop = false }
        };

        private Vector2 scroll;
        private string report = "Assign authored animation clips to each role, then run the audit.";

        [MenuItem("MYSTERY WORLDS/Art Pipeline/Hero Animation Clip Audit")]
        private static void Open()
        {
            GetWindow<MysteryWorldsHeroAnimationClipAudit>("Hero Clip Audit");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Hero Animation Clip Quality Gate", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Read-only metadata audit. It checks assigned clips, duration, frame rate, loop settings, Humanoid motion flag, and curve evidence. It cannot judge natural movement, foot sliding, or deformation.",
                MessageType.Info);

            if (GUILayout.Button("Add Clip Role"))
                clips.Add(new ClipSlot { role = "Additional", shouldLoop = false });

            scroll = EditorGUILayout.BeginScrollView(scroll);
            for (int i = 0; i < clips.Count; i++)
            {
                ClipSlot slot = clips[i];
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.BeginHorizontal();
                slot.role = EditorGUILayout.TextField("Role", slot.role);
                slot.shouldLoop = EditorGUILayout.ToggleLeft("Loop", slot.shouldLoop, GUILayout.Width(65));
                if (GUILayout.Button("Remove", GUILayout.Width(65)))
                {
                    clips.RemoveAt(i);
                    i--;
                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.EndVertical();
                    continue;
                }
                EditorGUILayout.EndHorizontal();
                slot.clip = (AnimationClip)EditorGUILayout.ObjectField("Authored Clip", slot.clip, typeof(AnimationClip), false);
                EditorGUILayout.EndVertical();
            }
            EditorGUILayout.EndScrollView();

            if (GUILayout.Button("Run Read-only Clip Audit", GUILayout.Height(30)))
                report = BuildReport();

            if (GUILayout.Button("Copy Report"))
                EditorGUIUtility.systemCopyBuffer = report;

            EditorGUILayout.TextArea(report, GUILayout.MinHeight(220), GUILayout.ExpandHeight(true));
        }

        private string BuildReport()
        {
            var sb = new StringBuilder(4096);
            var errors = new List<string>();
            var warnings = new List<string>();

            sb.AppendLine("MYSTERY WORLDS — HERO ANIMATION CLIP AUDIT");
            sb.AppendLine("READ ONLY — no clips or import settings are modified.");
            sb.AppendLine("Metadata and curve evidence only; manual motion review is mandatory.");
            sb.AppendLine();

            int assigned = 0;
            foreach (ClipSlot slot in clips)
            {
                sb.AppendLine("ROLE: " + slot.role);
                if (slot.clip == null)
                {
                    warnings.Add(slot.role + ": no authored clip assigned.");
                    sb.AppendLine("  MISSING");
                    sb.AppendLine();
                    continue;
                }

                assigned++;
                AnimationClip clip = slot.clip;
                AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
                EditorCurveBinding[] floatBindings = AnimationUtility.GetCurveBindings(clip);
                EditorCurveBinding[] objectBindings = AnimationUtility.GetObjectReferenceCurveBindings(clip);
                bool hasCurves = floatBindings.Length > 0 || objectBindings.Length > 0;

                sb.AppendLine("  Clip: " + clip.name);
                sb.AppendLine("  Length seconds: " + clip.length.ToString("F3"));
                sb.AppendLine("  Frame rate: " + clip.frameRate.ToString("F1"));
                sb.AppendLine("  Humanoid motion flag: " + clip.isHumanMotion);
                sb.AppendLine("  Loop time: " + settings.loopTime + " (expected " + slot.shouldLoop + ")");
                sb.AppendLine("  Float curve bindings: " + floatBindings.Length);
                sb.AppendLine("  Object-reference curve bindings: " + objectBindings.Length);

                if (clip.length <= 0.01f)
                    errors.Add(slot.role + ": clip duration is effectively zero.");
                if (clip.frameRate < 24f)
                    warnings.Add(slot.role + ": frame rate is below the initial 24 fps review target.");
                if (settings.loopTime != slot.shouldLoop)
                    warnings.Add(slot.role + ": loop setting differs from the requested role setting.");
                if (!hasCurves)
                    errors.Add(slot.role + ": no animation curve evidence found.");
                if ((slot.role == "Idle" || slot.role == "Walk" || slot.role == "Run") && !clip.isHumanMotion)
                    warnings.Add(slot.role + ": clip is not flagged as Humanoid motion; verify import rig configuration.");

                int rootBindings = 0;
                foreach (EditorCurveBinding binding in floatBindings)
                {
                    string path = binding.path ?? string.Empty;
                    string property = binding.propertyName ?? string.Empty;
                    if (path.Length == 0 &&
                        (property.IndexOf("Root", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                         property.IndexOf("Motion", System.StringComparison.OrdinalIgnoreCase) >= 0))
                        rootBindings++;
                }
                sb.AppendLine("  Root-level motion-like bindings: " + rootBindings);
                sb.AppendLine();
            }

            if (assigned == 0)
                errors.Add("No animation clips are assigned.");

            sb.AppendLine("Assigned clips: " + assigned + " / " + clips.Count);
            sb.AppendLine("RESULT: " + (errors.Count == 0 ? "STRUCTURAL CHECKS PASSED" : "REVIEW REQUIRED"));

            if (errors.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("ERRORS");
                foreach (string item in errors) sb.AppendLine("- " + item);
            }
            if (warnings.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("WARNINGS");
                foreach (string item in warnings) sb.AppendLine("- " + item);
            }

            sb.AppendLine();
            sb.AppendLine("MANUAL REVIEW REQUIRED: natural timing, foot contact/sliding, pose transitions, root-motion policy, retargeting, skin deformation, facial/hand motion, and Android performance.");
            return sb.ToString();
        }
    }
}
#endif
