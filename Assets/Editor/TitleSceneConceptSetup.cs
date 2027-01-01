using System;
using UnityEditor;
using UnityEngine;

namespace OperationReclaim.Editor
{
    /// <summary>
    /// タイトルのデザイン資料から、UIで個別に参照するスプライトの範囲を登録する。
    /// </summary>
    internal static class TitleSceneConceptSetup
    {
        private const string Folder = "Assets/Art/Title/";
        private const float ReferenceHeight = 941f;
        private const float ReferenceWidth = 1672f;
        private const float LoadoutWidth = 1670f;
        private const float PixelsPerUnit = 100f;
        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

        [MenuItem("Tools/Title/Import UI Sprites")]
        private static void ImportIcons()
        {
            try
            {
                ImportBackground();
                Register("TitleScreenBackground", "Emblem", 53, 156, 56, 49);
                Register("TitleScreenBackground", "PlayIcon", 105, 421, 45, 49);
                Register("TitleScreenBackground", "SettingsIcon", 95, 575, 62, 62);
                Register("AllyNames", "AllyPortrait", 516, 266, 103, 107);
                Register("AllyNames", "RankIcon", 654, 292, 52, 53);
                Register("AllyNames", "EditIcon", 1240, 294, 46, 44);
                Register("Loadout", "DeployIcon", 1274, 842, 56, 53);
                Register("Loadout", "BackIcon", 72, 847, 46, 43);
                AssetDatabase.SaveAssets();
            }
            catch (Exception exception)
            {
                Debug.LogError($"[Title] アイコンの登録に失敗しました: {exception}");
            }
        }

        private static void ImportBackground()
        {
            const string path = Folder + "MenuBackground.png";
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
                throw new InvalidOperationException($"背景画像が見つかりません: {path}");

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        private static void Register(string source, string icon, int x, int y, int width, int height)
        {
            string path = Folder + icon + ".asset";
            if (AssetDatabase.LoadAssetAtPath<Sprite>(path) != null)
                return;

            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + source + ".png");
            if (texture == null)
                throw new InvalidOperationException($"画像が見つかりません: {source}");

            float scaleX = texture.width / (source == "Loadout" ? LoadoutWidth : ReferenceWidth);
            float scaleY = texture.height / ReferenceHeight;
            var rect = new Rect(x * scaleX, (ReferenceHeight - y - height) * scaleY,
                width * scaleX, height * scaleY);
            Sprite sprite = Sprite.Create(texture, rect, Center, PixelsPerUnit, 0, SpriteMeshType.FullRect);
            sprite.name = icon;
            AssetDatabase.CreateAsset(sprite, path);
        }
    }
}
