using UnityEngine;

namespace InGame.Item
{
    /// <summary>
    /// プレイヤーと三人称カメラの位置に応じて煙の表示を切り替える。
    /// </summary>
    [DefaultExecutionOrder(AfterCameraUpdate)]
    public sealed class SmokeVisibility : MonoBehaviour
    {
        // CinemachineBrain（実行順100）がカメラ位置を確定した後に判定する。
        private const int AfterCameraUpdate = 200;

        [SerializeField] private SphereCollider _area;
        [SerializeField] private ParticleSystemRenderer _renderer;
        [SerializeField] private Mesh _interiorMesh;

        private Camera _mainCamera;
        private Mesh _originalMesh;

        private void Awake()
        {
            if (_area == null || _renderer == null || _renderer.mesh == null || _interiorMesh == null)
            {
                Debug.LogError($"[Smoke] 表示設定が不正です。範囲={_area}, 描画={_renderer}, 内側={_interiorMesh}", this);
                enabled = false;
                return;
            }

            _mainCamera = Camera.main;
            _originalMesh = _renderer.mesh;
        }

        private void LateUpdate()
        {
            PlayerManager player = PlayerManager.Instance;
            bool playerInside = player != null && IsInside(player.transform.position);
            // カメラだけが煙に残る間は、プレイヤーの背後にある煙の描画だけを止める。
            _renderer.forceRenderingOff = player != null && !playerInside
                && _mainCamera != null && IsInside(_mainCamera.transform.position);

            Mesh mesh = playerInside ? _interiorMesh : _originalMesh;
            if (_renderer.mesh != mesh)
                _renderer.mesh = mesh;
        }

        private void OnDisable()
        {
            if (_renderer == null || _originalMesh == null)
                return;

            _renderer.forceRenderingOff = false;
            _renderer.mesh = _originalMesh;
        }

        private bool IsInside(Vector3 position)
        {
            return _area.ClosestPoint(position) == position;
        }
    }
}
