using Common;
using CoreKit.UI;
using InGame.UI.SquadCommand;
using UnityEngine;

namespace InGame.Command
{
    /// <summary>
    /// コマンド画面のカメラのズームと移動を制御する
    /// </summary>
    public class CommandCameraControl : MonoBehaviour
    {
        [SerializeField] private float _zoomSpeed;
        [SerializeField] private FloatRange _zoomRange;
        [SerializeField] private Camera _camera;
        [SerializeField] private PanelControl _panel;

        private CommandSelector _selector;
        private float _currentZoom;
        private Vector3 _originPosition;
        private Vector2 _offset;
        private Vector2 _previousPointer;
        private bool _isDragging;

        public float ZoomFactor => _currentZoom > 0f ? _zoomRange.Max / _currentZoom : 1f;

        private void Start()
        {
            if (_camera == null || _panel == null || !_panel.TryGetComponent(out _selector))
            {
                Debug.LogError("[CommandCameraControl] カメラ、指揮パネル、CommandSelector の参照を確認してください。", this);
                enabled = false;
                return;
            }

            // 開始位置を移動範囲の中心にする
            _originPosition = _camera.transform.position;
            _currentZoom = _zoomRange.Clamp(_camera.orthographicSize);
            _camera.orthographicSize = _currentZoom;
        }

        private void Update()
        {
            if (!_panel.IsActive || !_selector.TryGetMapViewport(InputService.UI.Point.Value, out Vector2 viewport))
            {
                _isDragging = false;
                return;
            }

            // ビューポート中心からの距離をカメラの半高さを単位として表す
            Vector2 pointer = viewport * 2f - Vector2.one;
            pointer.x *= _camera.aspect;
            UpdateZoom(pointer);
            UpdateDrag(pointer);
            ApplyPosition();
        }

        private void UpdateZoom(Vector2 pointer)
        {
            float previousZoom = _currentZoom;
            float scroll = InputService.UI.ScrollWheel.Value.y;
            _currentZoom = _zoomRange.Clamp(previousZoom + scroll * _zoomSpeed);
            _camera.orthographicSize = _currentZoom;

            // ポインター直下の地点がズーム前後で動かないように補正する
            _offset += pointer * (previousZoom - _currentZoom);
        }

        private void UpdateDrag(Vector2 pointer)
        {
            if (!InputService.UI.RightClick.Key)
            {
                _isDragging = false;
                return;
            }

            if (_isDragging)
                _offset -= (pointer - _previousPointer) * _currentZoom;

            _previousPointer = pointer;
            _isDragging = true;
        }

        private void ApplyPosition()
        {
            // 最大ズーム時の画面端からはみ出さない移動量
            float limitY = _zoomRange.Max - _currentZoom;
            float limitX = limitY * _camera.aspect;

            _offset.x = Mathf.Clamp(_offset.x, -limitX, limitX);
            _offset.y = Mathf.Clamp(_offset.y, -limitY, limitY);

            Transform cameraTransform = _camera.transform;
            cameraTransform.position = _originPosition
                + cameraTransform.right * _offset.x
                + cameraTransform.up * _offset.y;
        }
    }
}