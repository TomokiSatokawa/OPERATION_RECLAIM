using InGame.UI.Item;
using UnityEngine;

namespace InGame.Item
{
    /// <summary>
    /// プレイヤーに最も近い範囲内のアイテムカメラとその映像表示を切り替える。
    /// </summary>
    public sealed class ItemCameraSwitcher : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _cameraRange;
        [SerializeField] private Transform _player;
        [SerializeField] private ItemCameraView _cameraView;

        private readonly ItemCameraSelector _selector = new();
        private Camera _activeCamera;

        private void Awake()
        {
            _selector.SetRange(_cameraRange);
            if (_cameraView != null)
                _cameraView.Hide();
        }

        private void Update()
        {
            if (_player == null)
            {
                Debug.LogError("[ItemCamera] プレイヤーの参照がありません。", this);
                enabled = false;
                return;
            }

            SwitchCamera(_selector.FindNearest(_player.position));
        }

        private void OnDisable()
        {
            SwitchCamera(null);
        }

        private void OnValidate()
        {
            _selector.SetRange(_cameraRange);
        }

        public void RegisterCamera(Camera camera)
        {
            if (camera == null)
            {
                Debug.LogError("[ItemCamera] 登録するカメラの参照がありません。", this);
                return;
            }

            if (_selector.TryRegister(camera))
                camera.gameObject.SetActive(false);
        }

        public void UnregisterCamera(Camera camera)
        {
            _selector.Unregister(camera);
            if (camera == _activeCamera)
                SwitchCamera(isActiveAndEnabled && _player != null ? _selector.FindNearest(_player.position) : null);
        }

        private void SwitchCamera(Camera nextCamera)
        {
            if (ReferenceEquals(_activeCamera, nextCamera))
                return;

            if (_activeCamera != null)
                _activeCamera.gameObject.SetActive(false);

            _activeCamera = nextCamera;
            if (_activeCamera != null)
                _activeCamera.gameObject.SetActive(true);

            if (_cameraView == null)
                return;

            if (_activeCamera != null)
                _cameraView.Show();
            else
                _cameraView.Hide();
        }
    }
}
