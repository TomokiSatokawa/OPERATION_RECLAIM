using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace OperationReclaim.Editor
{
    /// <summary>
    /// 生成済みのプレイヤーPin画像をCanvasPrefabへ適用するエディター用ツールです。
    /// </summary>
    public static class PlayerPinSpriteSetup
    {
        private const string SpritePath = "Assets/2DAssets/Minimap/PlayerPin.png";
        private const string PrefabPath = "Assets/Prefab/Canvas.prefab";
        private const float PinSize = 24f;

        [MenuItem("Tools/UI/Apply Player Pin Sprite")]
        public static void Apply()
        {
            GameObject root = null;
            try
            {
                AssetDatabase.ImportAsset(SpritePath, ImportAssetOptions.ForceSynchronousImport);
                var importer = AssetImporter.GetAtPath(SpritePath) as TextureImporter;
                if (importer == null)
                    throw new InvalidOperationException($"画像がありません: {SpritePath}");
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
                Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
                if (sprite == null)
                    throw new InvalidOperationException($"Spriteを取得できません: {SpritePath}");
                root = PrefabUtility.LoadPrefabContents(PrefabPath);
                ApplySprite(root, sprite);
                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            }
            catch (Exception exception)
            {
                Debug.LogError($"[PlayerPin] 画像の適用に失敗しました: {exception}");
                throw;
            }
            finally
            {
                if (root != null)
                    PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void ApplySprite(GameObject root, Sprite sprite)
        {
            Image target = null;
            foreach (Image image in root.GetComponentsInChildren<Image>(true))
            {
                if (image.name == "PlayerPinLeft" || image.name == "PlayerPinSprite")
                    target = image;
                else if (image.name == "PlayerPinRight")
                    UnityEngine.Object.DestroyImmediate(image.gameObject);
            }
            if (target == null)
                throw new InvalidOperationException("CanvasPrefabにプレイヤーPinがありません。");
            target.name = "PlayerPinSprite";
            target.sprite = sprite;
            target.color = Color.white;
            target.preserveAspect = true;
            target.raycastTarget = false;
            target.rectTransform.localRotation = Quaternion.identity;
            target.rectTransform.anchoredPosition = Vector2.zero;
            target.rectTransform.sizeDelta = Vector2.one * PinSize;
        }
    }
}
