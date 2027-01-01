from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[2]
EDITOR = ROOT / "Assets" / "Editor"


class ThornmawPbrTextureContractTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.audit = (EDITOR / "ThornmawBoarTextureImportAudit.cs").read_text(encoding="utf-8")
        cls.setup = (EDITOR / "ThornmawBoarMaterialSetup.cs").read_text(encoding="utf-8")
        cls.standard = (ROOT / "Docs" / "HD_PBR_TEXTURE_PRODUCTION_STANDARD.md").read_text(encoding="utf-8")

    def test_required_maps_and_color_space(self):
        for name in ("TB_Albedo", "TB_Normal", "TB_MetallicSmoothness", "TB_AO"):
            self.assertIn(name, self.audit)
        self.assertIn("TB_Albedo", self.audit)
        self.assertIn("sRGB color sampling", self.audit)
        self.assertIn("linear (sRGB off)", self.audit)
        self.assertIn("TextureImporterType.NormalMap", self.audit)

    def test_dimensions_mipmaps_and_alpha_are_checked(self):
        self.assertIn("expectedWidth", self.audit)
        self.assertIn("expectedHeight", self.audit)
        self.assertIn("mipmapEnabled", self.audit)
        self.assertIn("TextureImporterAlphaSource.None", self.audit)
        self.assertIn("smoothness in alpha", self.audit.lower())

    def test_material_builder_refuses_bad_import_settings(self):
        self.assertIn("HasExpectedImportSettings", self.setup)
        self.assertIn("TextureImporterType.NormalMap", self.setup)
        self.assertIn("metallicImporter.alphaSource == TextureImporterAlphaSource.None", self.setup)
        self.assertIn("Metallic in RED, Smoothness in ALPHA", self.setup)
        self.assertIn("refusing to overwrite", self.setup)

    def test_documented_urp_channel_contract_is_consistent(self):
        self.assertIn("Metallic in R", self.standard)
        self.assertIn("smoothness in A", self.standard)
        self.assertIn("sRGB off", self.standard)
        self.assertIn("human visual review", self.standard.lower())

if __name__ == "__main__":
    unittest.main()
