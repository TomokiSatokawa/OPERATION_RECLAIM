//AI
using System;
using System.Collections.Generic;
using UnityEngine;

namespace InGame.UI
{
    /// <summary>
    /// ワールド座標の方向を、カメラの向きを基準にした画面中心の円周上にUIで示す。
    /// Showごとにインジケーターを1つ表示し、一定時間後に消す
    /// </summary>
    public class DirectionIndicator : MonoBehaviour
    {
        public static Action<Vector3> OnShow;

        [SerializeField] private RectTransform _indicatorPrefab;
        [SerializeField] private Camera _camera;
        [SerializeField, Min(0f)] private float _radius = 200f;
        [SerializeField, Min(0f)] private float _displayDuration = 2f;

        private readonly List<ActiveIndicator> _activeIndicators = new();
        private readonly Stack<RectTransform> _pool = new();

        private void Awake()
        {
            if (_camera == null)
            {
                _camera = Camera.main;
            }

            if (_indicatorPrefab == null || _camera == null)
            {
                Debug.LogError($"[DirectionIndicator] 参照が未設定です indicatorPrefab={_indicatorPrefab}, camera={_camera}");
            }

            OnShow += Show;
        }

        private void LateUpdate()
        {
            // 後ろから回すので、ループ中にRemoveAtしてもindexがずれない
            for (int i = _activeIndicators.Count - 1; i >= 0; i--)
            {
                var indicator = _activeIndicators[i];

                if (Time.time >= indicator.EndTime)
                {
                    Release(indicator.Rect);
                    _activeIndicators.RemoveAt(i);
                    continue;
                }

                // カメラが回っても方向が合うように毎フレーム更新する
                UpdateTransform(indicator);
            }
        }

        private void OnDestroy()
        {
            OnShow -= Show;
        }

        /// <summary>
        /// 指定したワールド座標の方向にUIを向けて、一定時間表示する
        /// </summary>
        public void Show(Vector3 targetPosition)
        {
            if (_indicatorPrefab == null || _camera == null)
            {
                return;
            }

            var indicator = new ActiveIndicator
            {
                Rect = Rent(),
                Position = targetPosition,
                EndTime = Time.time + _displayDuration,
            };

            _activeIndicators.Add(indicator);
            UpdateTransform(indicator);
        }

        /// <summary>
        /// 表示中のインジケーターをすべて消す
        /// </summary>
        public void Hide()
        {
            foreach (var indicator in _activeIndicators)
            {
                Release(indicator.Rect);
            }

            _activeIndicators.Clear();
        }

        private RectTransform Rent()
        {
            var rect = _pool.Count > 0 ? _pool.Pop() : Instantiate(_indicatorPrefab, transform);
            rect.gameObject.SetActive(true);
            return rect;
        }

        private void Release(RectTransform rect)
        {
            rect.gameObject.SetActive(false);
            _pool.Push(rect);
        }

        private void UpdateTransform(ActiveIndicator indicator)
        {
            var cameraTransform = _camera.transform;

            // 水平面に投影して、カメラの正面とターゲット方向のなす角を求める(右回りが正)
            var forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up);
            var toTarget = Vector3.ProjectOnPlane(indicator.Position - cameraTransform.position, Vector3.up);
            var angle = Vector3.SignedAngle(forward, toTarget, Vector3.up);
            var radian = angle * Mathf.Deg2Rad;

            // 正面=画面上方向、右=画面右方向
            indicator.Rect.anchoredPosition = new Vector2(Mathf.Sin(radian), Mathf.Cos(radian)) * _radius;
            indicator.Rect.localRotation = Quaternion.Euler(0f, 0f, -angle);
        }

        private struct ActiveIndicator
        {
            public RectTransform Rect;
            public Vector3 Position;
            public float EndTime;
        }
    }
}