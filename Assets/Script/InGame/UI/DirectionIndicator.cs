//AI
using System;
using System.Collections.Generic;
using CoreKit.ObjectPool;
using UnityEngine;

namespace InGame.UI
{
    /// <summary>
    /// ターゲットの方向を、カメラの向きを基準にした画面中心の円周上にUIで示す。
    /// ターゲットごとにインジケーターを1つ表示し、一定時間後に消す。
    /// 表示中のターゲットが再度Showされた場合は、表示時間を延長するだけにする
    /// </summary>
    public class DirectionIndicator : MonoBehaviour
    {
        public static Action<Transform> OnShow;

        [SerializeField] private RectTransform _parent;
        [SerializeField] private PoolObject _indicatorPrefab;
        [SerializeField] private PoolManager _manager;
        [SerializeField] private Camera _camera;
        [SerializeField, Min(0f)] private float _radius = 200f;
        [SerializeField, Min(0f)] private float _displayDuration = 2f;

        private readonly Dictionary<Transform, ActiveIndicator> _activeIndicators = new();
        private readonly List<Transform> _expiredTargets = new();
        private bool _isValid;

        private void Awake()
        {
            if (_camera == null)
            {
                _camera = Camera.main;
            }

            _isValid = _parent != null && _indicatorPrefab != null && _manager != null && _camera != null;
            if (!_isValid)
            {
                Debug.LogError($"[DirectionIndicator] 参照が未設定です parent={_parent}, indicatorPrefab={_indicatorPrefab}, manager={_manager}, camera={_camera}");
            }

            OnShow += Show;
        }

        private void LateUpdate()
        {
            foreach (var pair in _activeIndicators)
            {
                var indicator = pair.Value;

                // ターゲットが破棄された、または表示時間を過ぎた
                if (pair.Key == null || Time.time >= indicator.EndTime)
                {
                    _expiredTargets.Add(pair.Key);
                    continue;
                }

                // カメラが回っても方向が合うように毎フレーム更新する
                UpdateTransform(indicator);
            }

            // Dictionaryは列挙中に変更できないので、ループの後で削除する
            foreach (var target in _expiredTargets)
            {
                _activeIndicators[target].PoolObject.Release();
                _activeIndicators.Remove(target);
            }

            _expiredTargets.Clear();
        }

        private void OnDestroy()
        {
            OnShow -= Show;
        }

        /// <summary>
        /// 指定したターゲットの方向にUIを向けて、一定時間表示する
        /// </summary>
        public void Show(Transform target)
        {
            if (!_isValid || target == null)
            {
                return;
            }

            float endTime = Time.time + _displayDuration;

            // 表示中のターゲットは表示時間を更新するだけ
            if (_activeIndicators.TryGetValue(target, out var existing))
            {
                existing.EndTime = endTime;
                _activeIndicators[target] = existing;
                return;
            }

            var poolObject = _manager.Get(_indicatorPrefab);
            poolObject.transform.SetParent(_parent, false);

            var indicator = new ActiveIndicator
            {
                PoolObject = poolObject,
                Rect = (RectTransform)poolObject.transform,
                Target = target,
                EndTime = endTime,
            };

            _activeIndicators.Add(target, indicator);
            UpdateTransform(indicator);
        }

        /// <summary>
        /// 表示中のインジケーターをすべて消す
        /// </summary>
        public void Hide()
        {
            foreach (var indicator in _activeIndicators.Values)
            {
                indicator.PoolObject.Release();
            }

            _activeIndicators.Clear();
        }

        private void UpdateTransform(ActiveIndicator indicator)
        {
            var cameraTransform = _camera.transform;

            // 水平面に投影して、カメラの正面とターゲット方向のなす角を求める(右回りが正)
            var forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up);
            var toTarget = Vector3.ProjectOnPlane(indicator.Target.position - cameraTransform.position, Vector3.up);
            var angle = Vector3.SignedAngle(forward, toTarget, Vector3.up);
            var radian = angle * Mathf.Deg2Rad;

            // 正面=画面上方向、右=画面右方向
            indicator.Rect.anchoredPosition = new Vector2(Mathf.Sin(radian), Mathf.Cos(radian)) * _radius;
            indicator.Rect.localRotation = Quaternion.Euler(0f, 0f, -angle);
        }

        private struct ActiveIndicator
        {
            public PoolObject PoolObject;
            public RectTransform Rect;
            public Transform Target;
            public float EndTime;
        }
    }
}