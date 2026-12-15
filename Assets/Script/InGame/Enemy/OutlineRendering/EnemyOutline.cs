using UnityEngine;

namespace InGame.Enemy
{
    /// <summary>
    /// Controls the through-wall outline for one enemy.
    /// </summary>
    public sealed class EnemyOutline : MonoBehaviour
    {
        private static readonly int OutlineEnabledId = Shader.PropertyToID("_OutlineEnabled");

        [SerializeField, Min(0f)] private float _heardOutlineDuration = 3f;

        private Renderer[] _renderers;
        private MaterialPropertyBlock _propertyBlock;
        private Material[] _materials;
        private float _enabledUntil;

        private void Awake()
        {
            _renderers = GetComponentsInChildren<Renderer>(true);
            _propertyBlock = new MaterialPropertyBlock();
            SetEnabled(false);
        }

        private void Update()
        {
            if (_enabledUntil > 0f && Time.time >= _enabledUntil)
            {
                _enabledUntil = 0f;
                SetEnabled(false);
            }
        }

        public void ShowWhenHeard()
        {
            _enabledUntil = Time.time + _heardOutlineDuration;
            SetEnabled(true);
        }

        private void SetEnabled(bool isEnabled)
        {
            foreach (var renderer in _renderers)
            {
                if (renderer == null)
                    continue;

                renderer.GetPropertyBlock(_propertyBlock);
                _propertyBlock.SetFloat(OutlineEnabledId, isEnabled ? 1f : 0f);
                renderer.SetPropertyBlock(_propertyBlock);

                _materials = renderer.sharedMaterials;
                for (int i = 0; i < _materials.Length; i++)
                {
                    renderer.GetPropertyBlock(_propertyBlock, i);
                    _propertyBlock.SetFloat(OutlineEnabledId, isEnabled ? 1f : 0f);
                    renderer.SetPropertyBlock(_propertyBlock, i);
                }
            }
        }
    }
}
