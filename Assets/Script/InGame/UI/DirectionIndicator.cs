//AI
using System;
using System.Collections.Generic;
using CoreKit.ObjectPool;
using UnityEngine;

namespace InGame.UI
{
    /// <summary>
    /// カメラの向きを基準に、音源の方向を画面端の円周上に表示します。
    /// 音源ごとにインジケーターを1つ表示し、一定時間後に消します。
    /// </summary>
    public class DirectionIndicator : MonoBehaviour
    {
        private static DirectionIndicator _instance;

        [SerializeField] private TeamType _targeTeam;
        [SerializeField] private RectTransform _parent;
        [SerializeField] private PoolObject _indicatorPrefab;
        [SerializeField] private PoolManager _manager;
        [SerializeField] private Camera _camera;
        [SerializeField] private CanvasGroup _soundViewCanvasGroup;
        [SerializeField, Min(0f)] private float _fadeDuration = 0.35f;
        private float _fadeElapsed;
        private float _soundViewRemaining;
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
                Debug.LogError($"[DirectionIndicator] 必要な参照が設定されていません。 parent={_parent}, indicatorPrefab={_indicatorPrefab}, manager={_manager}, camera={_camera}");
            }

            _instance = this;
        }

        private void LateUpdate()
        {
            float deltaTime = GameTimer.DeltaTime;
            _fadeElapsed += deltaTime;
            _soundViewRemaining = Mathf.Max(0f, _soundViewRemaining - deltaTime);

            if (_soundViewCanvasGroup != null)
            {
                float fadeIn = _fadeDuration > 0f
                    ? _fadeElapsed / _fadeDuration
                    : 1f;
                float fadeOut = _fadeDuration > 0f
                    ? _soundViewRemaining / _fadeDuration
                    : 1f;
                _soundViewCanvasGroup.alpha = Mathf.Clamp01(Mathf.Min(fadeIn, fadeOut));
            }
            foreach (var pair in _activeIndicators)
            {
                var indicator = pair.Value;

                // 音源が破棄されたか、表示時間が終了した場合は非表示にします。
                indicator.RemainingDuration -= deltaTime;
                if (pair.Key == null || indicator.RemainingDuration <= 0f)
                {
                    _expiredTargets.Add(pair.Key);
                    continue;
                }

                // カメラの向きが変わっても方向が合うよう、毎フレーム位置を更新します。
                UpdateTransform(indicator);
            }

            // Dictionaryの列挙中は変更できないため、ループ後に削除します。
            foreach (var target in _expiredTargets)
            {
                _activeIndicators[target].PoolObject.Release();
                _activeIndicators.Remove(target);
            }

            _expiredTargets.Clear();
        }

        public static void ShowDirection(Transform target,TeamType team)
        {
            if (_instance == null || target == null || team != _instance._targeTeam)
                return;

            _instance.Show(target);
        }

        /// <summary>
        /// 指定した音源の方向にインジケーターを表示します。
        /// </summary>
        public void Show(Transform target)
        {
            if (!_isValid || target == null)
            {
                return;
            }

            _fadeElapsed = 0f;
            _soundViewRemaining = _displayDuration;
            if (_soundViewCanvasGroup != null)
            {
                _soundViewCanvasGroup.alpha = _fadeDuration > 0f ? 0f : 1f;
            }

            if (_activeIndicators.TryGetValue(target, out ActiveIndicator existingIndicator))
            {
                existingIndicator.RemainingDuration = _displayDuration;
                return;
            }

            var poolObject = _manager.Get(_indicatorPrefab);
            if (poolObject == null)
            {
                Debug.LogError("[DirectionIndicator] インジケーターをプールから取得できませんでした。");
                return;
            }

            poolObject.transform.SetParent(_parent, false);

            var indicator = new ActiveIndicator
            {
                PoolObject = poolObject,
                Rect = (RectTransform)poolObject.transform,
                Target = target,
                RemainingDuration = _displayDuration,
            };

            _activeIndicators.Add(target, indicator);
            UpdateTransform(indicator);

            Debug.Log("Show");
        }

        /// <summary>
        /// 表示中のインジケーターをすべて消します。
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

            // 水平面に投影し、カメラ正面と音源方向の角度を求めます（右回りが正）。
            var forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up);
            var toTarget = Vector3.ProjectOnPlane(indicator.Target.position - cameraTransform.position, Vector3.up);
            var angle = Vector3.SignedAngle(forward, toTarget, Vector3.up);
            var radian = angle * Mathf.Deg2Rad;

            // 正面は画面上方向、右側は画面右方向に対応します。
            indicator.Rect.anchoredPosition = new Vector2(Mathf.Sin(radian), Mathf.Cos(radian)) * _radius;
            indicator.Rect.localRotation = Quaternion.Euler(0f, 0f, -angle);
        }

        private sealed class ActiveIndicator
        {
            public PoolObject PoolObject;
            public RectTransform Rect;
            public Transform Target;
            public float RemainingDuration;
        }
    }
}
