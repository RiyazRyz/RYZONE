#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Creates the Thornmaw Boar URP material only after the artist imports
/// the named texture maps. It never fabricates texture maps or overwrites
/// an existing material.
/// </summary>
public static class ThornmawBoarMaterialSetup
{
    private const string Root = "Assets/MysteryWorlds/Art/Characters/ThornmawBoar";
    private const string TextureFolder = Root + "/Textures";
    private const string MaterialFolder = Root + "/Materials";
    private const string AlbedoName = "TB_Albedo";
    private const string NormalName = "TB_Normal";
    private const string MetallicSmoothnessName = "TB_MetallicSmoothness";
    private const string AoName = "TB_AO";
    private const string MaterialPath = MaterialFolder + "/M_ThornmawBoar_URP.mat";

    [MenuItem("MYSTERY WORLDS/Creatures/Build Thornmaw Boar URP Material")]
    public static void Build()
    {
        if (!AssetDatabase.IsValidFolder(TextureFolder))
        {
            Debug.LogWarning("Thornmaw Boar texture folder is missing. Create " +
                             TextureFolder + " and import the artist-authored maps first.");
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<Material>(MaterialPath) != null)
        {
            Debug.LogWarning("Material already exists; refusing to overwrite: " + MaterialPath);
            return;
        }

        Texture2D albedo = FindTexture(AlbedoName);
        Texture2D normal = FindTexture(NormalName);
        Texture2D metallicSmoothness = FindTexture(MetallicSmoothnessName);
        Texture2D ao = FindTexture(AoName);

        if (albedo == null || normal == null || metallicSmoothness == null || ao == null)
        {
            Debug.LogWarning(
                "Thornmaw Boar material not created. Missing required imported maps: " +
                (albedo == null ? AlbedoName + " " : "") +
                (normal == null ? NormalName + " " : "") +
                (metallicSmoothness == null ? MetallicSmoothnessName + " " : "") +
                (ao == null ? AoName + " " : "") +
                ". Expected maps: Albedo (sRGB), Normal (import as Normal Map), " +
                "Metallic/Smoothness (Metallic in RED, Smoothness in ALPHA), and AO. The separate AO map is assigned to Occlusion.");
            return;
        }

        if (!HasExpectedImportSettings(albedo, TextureImporterType.Default, true) ||
            !HasExpectedImportSettings(normal, TextureImporterType.NormalMap, false) ||
            !HasExpectedImportSettings(metallicSmoothness, TextureImporterType.Default, false) ||
            !HasExpectedImportSettings(ao, TextureImporterType.Default, false))
        {
            Debug.LogWarning("Thornmaw material not created. Run Validate Thornmaw Boar Texture Imports and correct sRGB/texture-type settings first.");
            return;
        }

        var metallicImporter = AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(metallicSmoothness)) as TextureImporter;
        if (metallicImporter == null || metallicImporter.alphaSource == TextureImporterAlphaSource.None)
        {
            Debug.LogWarning("Thornmaw material not created. TB_MetallicSmoothness must preserve its alpha channel for smoothness.");
            return;
        }

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            Debug.LogError("URP/Lit shader not found. Confirm URP is installed and active.");
            return;
        }

        if (!AssetDatabase.IsValidFolder(MaterialFolder))
            AssetDatabase.CreateFolder(Root, "Materials");

        var material = new Material(shader)
        {
            name = "M_ThornmawBoar_URP"
        };

        material.SetTexture("_BaseMap", albedo);
        material.SetTexture("_BumpMap", normal);
        material.SetTexture("_MetallicGlossMap", metallicSmoothness);
        material.SetTexture("_OcclusionMap", ao);
        material.SetFloat("_Metallic", 0.0f);
        material.SetFloat("_Smoothness", 0.28f);
        material.EnableKeyword("_NORMALMAP");
        material.EnableKeyword("_METALLICSPECGLOSSMAP");
        material.EnableKeyword("_OCCLUSIONMAP");
        material.SetFloat("_OcclusionStrength", 1.0f);

        AssetDatabase.CreateAsset(material, MaterialPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Created Thornmaw Boar URP material: " + MaterialPath +
                  ". Review the imported map channels and assign this material to the creature prefab.");
    }

    private static bool HasExpectedImportSettings(Texture2D texture, TextureImporterType expectedType, bool expectedSrgb)
    {
        if (texture == null) return false;
        var importer = AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(texture)) as TextureImporter;
        return importer != null &&
               importer.textureType == expectedType &&
               importer.sRGBTexture == expectedSrgb &&
               importer.mipmapEnabled;
    }

    private static Texture2D FindTexture(string exactName)
    {
        string[] guids = AssetDatabase.FindAssets(exactName + " t:Texture2D", new[] { TextureFolder });
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (Path.GetFileNameWithoutExtension(path) == exactName)
                return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
        return null;
    }
}
#endif
