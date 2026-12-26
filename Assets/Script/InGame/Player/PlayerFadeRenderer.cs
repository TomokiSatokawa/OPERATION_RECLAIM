using System;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace InGame.Player
{
    /// <summary>
    /// 描画対象ごとにフェード用のURPマテリアルを管理し、通常時は元の描画設定に戻す。
    /// </summary>
    internal sealed class PlayerFadeRenderer : IDisposable
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        private readonly Renderer _renderer;
        private readonly Material[] _originals;
        private readonly Material[] _transparent;
        private bool _isFading;

        public PlayerFadeRenderer(Renderer renderer)
        {
            _renderer = renderer;
            _originals = renderer.sharedMaterials;
            _transparent = new Material[_originals.Length];
        }

        public void SetOpacity(float opacity)
        {
            if (_renderer == null)
                return;

            if (opacity >= 1f)
            {
                if (_isFading)
                    _renderer.sharedMaterials = _originals;
                _isFading = false;
                return;
            }

            for (int i = 0; i < _originals.Length; i++)
            {
                Material source = _originals[i];
                if (source == null || !source.HasProperty(BaseColor))
                    continue;

                if (_transparent[i] == null)
                    _transparent[i] = CreateTransparentMaterial(source);

                Color color = source.GetColor(BaseColor);
                color.a *= opacity;
                _transparent[i].SetColor(BaseColor, color);
            }

            if (!_isFading)
                _renderer.sharedMaterials = _transparent;
            _isFading = true;
        }

        public void Dispose()
        {
            SetOpacity(1f);
            foreach (Material material in _transparent)
            {
                if (material != null)
                    Object.Destroy(material);
            }
        }

        private static Material CreateTransparentMaterial(Material source)
        {
            var material = new Material(source);
            material.SetFloat("_Surface", 1f);
            material.SetOverrideTag("RenderType", "Transparent");
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            material.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            material.SetInt("_SrcBlendAlpha", (int)BlendMode.One);
            material.SetInt("_DstBlendAlpha", (int)BlendMode.OneMinusSrcAlpha);
            material.SetInt("_ZWrite", 0);
            material.SetShaderPassEnabled("DepthOnly", false);
            material.renderQueue = (int)RenderQueue.Transparent;
            return material;
        }
    }
}
