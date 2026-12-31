#if UNITY_EDITOR
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace MysteryWorlds.EditorTools
{
    /// <summary>
    /// Evidence-oriented material audit for character skin, hair, and clothing.
    /// Property names are configurable because custom shaders use different conventions.
    /// </summary>
    public sealed class MysteryWorldsCharacterMaterialAudit : EditorWindow
    {
        [SerializeField] private GameObject characterRoot;
        [SerializeField] private string skinNameHint = "Skin";
        [SerializeField] private string hairNameHint = "Hair";
        [SerializeField] private string clothingNameHint = "Cloth";
        [SerializeField] private string baseColorProperty = "_BaseMap";
        [SerializeField] private string normalProperty = "_BumpMap";
        [SerializeField] private string metallicProperty = "_MetallicGlossMap";
        private Vector2 scroll;
        private string report = "Assign a character prefab or scene object and run the audit.";

        [MenuItem("MYSTERY WORLDS/Art Pipeline/Character Material Audit")]
        private static void Open()
        {
            GetWindow<MysteryWorldsCharacterMaterialAudit>("Character Materials");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Character Skin, Hair & Clothing Material Audit", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Checks material and texture evidence by renderer/object name. Property names vary across shaders. This does not certify realistic skin, hair, fabric, or final visual quality.",
                MessageType.Info);

            characterRoot = (GameObject)EditorGUILayout.ObjectField("Character Root", characterRoot, typeof(GameObject), true);
            skinNameHint = EditorGUILayout.TextField("Skin Name Contains", skinNameHint);
            hairNameHint = EditorGUILayout.TextField("Hair Name Contains", hairNameHint);
            clothingNameHint = EditorGUILayout.TextField("Clothing Name Contains", clothingNameHint);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Shader Texture Property Names", EditorStyles.boldLabel);
            baseColorProperty = EditorGUILayout.TextField("Base Colour", baseColorProperty);
            normalProperty = EditorGUILayout.TextField("Normal Map", normalProperty);
            metallicProperty = EditorGUILayout.TextField("Metallic Map", metallicProperty);

            using (new EditorGUI.DisabledScope(characterRoot == null))
                if (GUILayout.Button("Run Character Material Audit", GUILayout.Height(28)))
                    report = BuildReport();

            using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(report)))
                if (GUILayout.Button("Copy Report"))
                    EditorGUIUtility.systemCopyBuffer = report;

            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.TextArea(report, GUILayout.ExpandHeight(true), GUILayout.MinHeight(240));
            EditorGUILayout.EndScrollView();
        }

        private string BuildReport()
        {
            var sb = new StringBuilder(4096);
            var warnings = new List<string>();
            sb.AppendLine("MYSTERY WORLDS — CHARACTER MATERIAL AUDIT");
            sb.AppendLine("Character: " + characterRoot.name);
            sb.AppendLine("Structural texture evidence only; manual visual review is mandatory.");
            sb.AppendLine();

            AuditGroup("SKIN", skinNameHint, sb, warnings);
            AuditGroup("HAIR", hairNameHint, sb, warnings);
            AuditGroup("CLOTHING", clothingNameHint, sb, warnings);

            if (warnings.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("REVIEW FLAGS");
                foreach (string warning in warnings)
                    sb.AppendLine("- " + warning);
            }

            sb.AppendLine();
            sb.AppendLine("NOT VERIFIED: realistic subsurface skin response, hair strand quality, cloth weave, texture colour correctness, UV distortion, normal-map orientation, metallic/roughness calibration, shader lighting, licensing, or Android performance.");
            return sb.ToString();
        }

        private void AuditGroup(string label, string hint, StringBuilder sb, List<string> warnings)
        {
            var matches = new List<Renderer>();
            foreach (Renderer renderer in characterRoot.GetComponentsInChildren<Renderer>(true))
            {
                if (string.IsNullOrWhiteSpace(hint) ||
                    renderer.name.IndexOf(hint, System.StringComparison.OrdinalIgnoreCase) >= 0)
                    matches.Add(renderer);
            }

            sb.AppendLine(label);
            sb.AppendLine("- Matching renderers: " + matches.Count);
            if (matches.Count == 0)
            {
                warnings.Add(label + ": no renderer matched name hint '" + hint + "'. Check object naming or update the hint.");
                sb.AppendLine("- No matching renderers.");
                sb.AppendLine();
                return;
            }

            int materialCount = 0;
            int baseColorFound = 0;
            int normalFound = 0;
            int metallicFound = 0;
            int missingMaterialSlots = 0;
            int maxTextureDimension = 0;
            var unique = new HashSet<Material>();

            foreach (Renderer renderer in matches)
            {
                foreach (Material material in renderer.sharedMaterials)
                {
                    if (material == null)
                    {
                        missingMaterialSlots++;
                        continue;
                    }
                    if (!unique.Add(material)) continue;
                    materialCount++;

                    if (HasTexture(material, baseColorProperty, ref maxTextureDimension)) baseColorFound++;
                    if (HasTexture(material, normalProperty, ref maxTextureDimension)) normalFound++;
                    if (HasTexture(material, metallicProperty, ref maxTextureDimension)) metallicFound++;
                }
            }

            sb.AppendLine("- Unique materials: " + materialCount);
            sb.AppendLine("- Materials with base-colour map: " + baseColorFound);
            sb.AppendLine("- Materials with normal map: " + normalFound);
            sb.AppendLine("- Materials with metallic map: " + metallicFound);
            sb.AppendLine("- Missing material slots: " + missingMaterialSlots);
            sb.AppendLine("- Largest referenced texture dimension: " + maxTextureDimension + " px");

            if (materialCount == 0)
                warnings.Add(label + ": no assigned materials found.");
            if (missingMaterialSlots > 0)
                warnings.Add(label + ": " + missingMaterialSlots + " missing material slot(s).");
            if (baseColorFound < materialCount)
                warnings.Add(label + ": some materials lack the configured base-colour texture property.");
            if (normalFound < materialCount)
                warnings.Add(label + ": some materials lack the configured normal texture property; this may be intentional.");
            if (metallicFound < materialCount)
                warnings.Add(label + ": some materials lack the configured metallic texture property; review whether metallic maps are appropriate.");

            sb.AppendLine();
        }

        private static bool HasTexture(Material material, string propertyName, ref int maxDimension)
        {
            if (material == null || material.shader == null || string.IsNullOrWhiteSpace(propertyName))
                return false;
            if (!material.HasProperty(propertyName))
                return false;

            Texture texture = material.GetTexture(propertyName);
            if (texture == null)
                return false;

            maxDimension = Mathf.Max(maxDimension, texture.width, texture.height);
            return true;
        }
    }
}
#endif
