using System.IO;
using UnityEditor;
using UnityEngine;

namespace Lab10.EditorTools
{
    internal static class Lab10AssetFactory
    {
        private const string MaterialsPath = "Assets/Materials";
        private const string TexturesPath = "Assets/Textures";
        private static readonly string[] TextureNames = { "Lab10_CobaltGrid", "Lab10_CoralWeave" };

        internal static void Rebuild()
        {
            EnsureFolder(MaterialsPath);
            EnsureFolder(TexturesPath);
            CreateTexture(TextureNames[0], new Color32(28, 92, 190, 255), new Color32(105, 198, 255, 255), true);
            CreateTexture(TextureNames[1], new Color32(205, 74, 55, 255), new Color32(255, 205, 128, 255), false);
            Material("Lab10_White");
            Material("Lab10_Floor").SetColor("_BaseColor", new Color(0.72f, 0.77f, 0.81f));
            Material("Lab10_Coral").SetColor("_BaseColor", new Color(0.82f, 0.25f, 0.16f));
            Material("Lab10_Blue").SetColor("_BaseColor", new Color(0.12f, 0.35f, 0.72f));
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        internal static Material Material(string name)
        {
            string path = MaterialsPath + "/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                material = new Material(shader) { name = name };
                AssetDatabase.CreateAsset(material, path);
            }
            return material;
        }

        internal static Texture2D Texture(string name) => AssetDatabase.LoadAssetAtPath<Texture2D>(TexturesPath + "/" + name + ".png");

        private static void CreateTexture(string name, Color32 a, Color32 b, bool grid)
        {
            string path = TexturesPath + "/" + name + ".png";
            var image = new Texture2D(128, 128, TextureFormat.RGBA32, false) { name = name, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat };
            var pixels = new Color32[128 * 128];
            for (int y = 0; y < 128; y++) for (int x = 0; x < 128; x++)
            {
                bool mark = grid ? (x % 32 < 4 || y % 32 < 4) : (((x / 16) + (y / 16)) % 2 == 0);
                pixels[y * 128 + x] = mark ? b : a;
            }
            image.SetPixels32(pixels);
            image.Apply();
            File.WriteAllBytes(path, image.EncodeToPNG());
            Object.DestroyImmediate(image);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Default;
            importer.filterMode = FilterMode.Point;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.SaveAndReimport();
        }

        private static void EnsureFolder(string path)
        {
            if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder("Assets", Path.GetFileName(path));
        }
    }
}
