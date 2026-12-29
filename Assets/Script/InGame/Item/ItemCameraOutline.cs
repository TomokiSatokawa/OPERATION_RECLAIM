using System.Collections.Generic;
using UnityEngine;

namespace InGame.Item
{
    /// <summary>
    /// 映像用カメラが有効な間だけ、設置した本体に輪郭を描画する。
    /// </summary>
    public sealed class ItemCameraOutline : MonoBehaviour
    {
        [SerializeField] private MeshRenderer _bodyRenderer;
        [SerializeField] private Material _outlineMaterial;

        private readonly List<Material> _materials = new();

        private void OnEnable()
        {
            if (_bodyRenderer == null || _outlineMaterial == null)
            {
                Debug.LogError($"[ItemCamera] 輪郭の設定が不足しています。Renderer={_bodyRenderer}, Material={_outlineMaterial}", this);
                return;
            }

            _bodyRenderer.GetSharedMaterials(_materials);
            _materials.Add(_outlineMaterial);
            _bodyRenderer.SetSharedMaterials(_materials);
        }

        private void OnDisable()
        {
            if (_bodyRenderer == null || _outlineMaterial == null)
                return;

            _bodyRenderer.GetSharedMaterials(_materials);
            if (_materials.Remove(_outlineMaterial))
                _bodyRenderer.SetSharedMaterials(_materials);
        }
    }
}
