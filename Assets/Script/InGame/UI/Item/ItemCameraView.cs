using InGame.UI.KeyPrompt;
using UnityEngine;
using UnityEngine.UI;

namespace InGame.UI.Item
{
    /// <summary>
    /// アイテムカメラの映像を表示し、切り替え時と表示終了時にノイズを重ねる。
    /// </summary>
    public sealed class ItemCameraView : MonoBehaviour
    {
        private static readonly int ProgressId = Shader.PropertyToID("_Progress");
        private static readonly int StrengthId = Shader.PropertyToID("_Strength");

        [SerializeField] private RawImage _image;
        [SerializeField] private Shader _noiseShader;
        [SerializeField, Min(0f)] private float _noiseDuration = 0.2f;
        [SerializeField, Range(0f, 1f)] private float _noiseStrength = 0.85f;

        private Material _originalMaterial;
        private Material _noiseMaterial;
        private float _startedAt;
        private bool _hideAfterNoise;

        private void Awake()
        {
            if (_image == null || _noiseShader == null)
            {
                Debug.LogError($"[ItemCamera] ノイズの設定が不足しています。Image={_image}, Shader={_noiseShader}", this);
                enabled = false;
                return;
            }

            _originalMaterial = _image.material;
            _noiseMaterial = new Material(_noiseShader);
        }

        private void Update()
        {
            float elapsed = Time.unscaledTime - _startedAt;
            if (elapsed >= _noiseDuration)
            {
                FinishNoise();
                return;
            }

            SetNoiseProgress(elapsed / _noiseDuration);
        }

        private void OnDisable()
        {
            if (_image != null && _noiseMaterial != null)
                _image.material = _originalMaterial;
        }

        private void OnDestroy()
        {
            if (_noiseMaterial != null)
                Destroy(_noiseMaterial);
        }

        internal void Show()
        {
            gameObject.SetActive(true);
            KeyPromptControl.ToggleKeyPrompt(KeyPromptType.CameraItem, true);
            PlayNoise(hideAfterNoise: false);
        }

        internal void Hide()
        {
            KeyPromptControl.ToggleKeyPrompt(KeyPromptType.CameraItem, false);
            if (!gameObject.activeInHierarchy)
            {
                gameObject.SetActive(false);
                return;
            }

            PlayNoise(hideAfterNoise: true);
        }

        private void PlayNoise(bool hideAfterNoise)
        {
            _hideAfterNoise = hideAfterNoise;
            if (_noiseMaterial == null || _noiseDuration <= 0f || _noiseStrength <= 0f)
            {
                FinishNoise();
                return;
            }

            _startedAt = Time.unscaledTime;
            SetNoiseProgress(0f);
            _noiseMaterial.SetFloat(StrengthId, _noiseStrength);
            _image.material = _noiseMaterial;
            enabled = true;
        }

        private void SetNoiseProgress(float progress)
        {
            // 終了時は最後の映像に重なる砂嵐が徐々に強くなるように逆再生する。
            _noiseMaterial.SetFloat(ProgressId, _hideAfterNoise ? 1f - progress : progress);
        }

        private void FinishNoise()
        {
            enabled = false;
            if (_hideAfterNoise)
                gameObject.SetActive(false);
        }
    }
}
