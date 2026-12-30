using UnityEditor;
using UnityEngine;

namespace InGame.Editor
{
    /// <summary>
    /// LaserArea の表示用マテリアルを作成して選択します。
    /// </summary>
    public static class LaserAreaMaterialSetup
    {
        private const string ShaderPath = "Assets/Shader/LaserArea/LaserArea.shader";
        private const string MaterialPath = "Assets/Shader/LaserArea/LaserArea.mat";

        [MenuItem("Tools/Stage/Create Laser Area Material")]
        public static void CreateMaterial()
        {
            Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                Shader shader = AssetDatabase.LoadAssetAtPath<Shader>(ShaderPath);
                if (shader == null)
                {
                    Debug.LogError("[LaserArea] 表示用シェーダーを取得できませんでした。");
                    return;
                }

                material = new Material(shader);
                AssetDatabase.CreateAsset(material, MaterialPath);
                AssetDatabase.SaveAssets();
            }

            Selection.activeObject = material;
        }
    }
}
