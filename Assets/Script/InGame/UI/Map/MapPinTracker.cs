using CoreKit.ObjectPool;
using CoreKit.UI;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InGame.UI.Map
{
    /// <summary>
    /// Updates a map pin's position and display.
    /// </summary>
    public class MapPinTracker : MonoBehaviour
    {
        [SerializeField] private RectTransform _rect;
        [SerializeField] private Image _image;
        [SerializeField] private HoverChecker _hoverChecker;
        [SerializeField] private TextMeshProUGUI _infoText;
        [SerializeField] private float _range;
        [SerializeField] private bool _ignorePinDataSize;
        [Header("Pin出現演出")]
        [SerializeField, Min(0f), Tooltip("Pinが元の大きさになるまでの時間（秒）")]
        private float _appearDuration = 0.2f;
        [SerializeField, Range(0f, 1f), Tooltip("出現開始時のPinの拡大率")]
        private float _appearScale = 0.65f;
        private Camera _mapCamera;
        private MapPinBase _target;
        private RectTransform _mapRect;
        private PoolObject _poolObject;
        private Tween _appearTween;
        private Vector3 _imageScale;

        private void Awake()
        {
            _poolObject = GetComponent<PoolObject>();
            if (_image != null) _imageScale = _image.rectTransform.localScale;
        }

        private void OnEnable()
        {
            if (_hoverChecker != null)
            {
                _hoverChecker.OnEnter += ShowInfo;
                _hoverChecker.OnExit += HideInfo;
            }

            HideInfo();
        }

        private void FixedUpdate()
        {
            if (_mapCamera == null || _mapRect == null || _rect == null || _target == null)
            {
                ReturnToPool();
                return;
            }

            if (_target is TransformMapPin transformPin && transformPin.Target == null)
            {
                ReturnToPool();
                return;
            }

            UpdatePosition();
        }

        private void OnDisable()
        {
            _appearTween?.Kill();
            _appearTween = null;
            if (_image != null) _image.rectTransform.localScale = _imageScale;

            if (_hoverChecker == null)
                return;

            _hoverChecker.OnEnter -= ShowInfo;
            _hoverChecker.OnExit -= HideInfo;
        }

        public void Initialize(Camera mapCamera, MapPinBase tracking, RectTransform mapRect, PinData pinData)
        {
            _mapCamera = mapCamera;
            _target = tracking;
            _mapRect = mapRect;
            _image.sprite = pinData.Image;
            _image.color = pinData.Color;

            if (!_ignorePinDataSize)
                _image.rectTransform.sizeDelta = Vector2.one * pinData.Size;

            if (_rect == null)
                _rect = transform as RectTransform;

            if (_infoText != null)
                _infoText.text = pinData.PinInfo;

            _appearTween?.Kill();
            _image.rectTransform.localScale = _imageScale;
            if (pinData.PlayAppearAnimation)
            {
                // プール再利用時も最初の描画から指示地点で演出を開始する。
                if (_mapCamera != null && _mapRect != null && _rect != null && _target != null)
                    UpdatePosition();

                _image.rectTransform.localScale = _imageScale * _appearScale;
                _appearTween = _image.rectTransform.DOScale(_imageScale, _appearDuration)
                    .SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
            }
        }

        private void UpdatePosition()
        {
            Vector3 viewport = _mapCamera.WorldToViewportPoint(_target.GetPosition());
            Vector2 size = _mapRect.rect.size;
            var position = new Vector2((viewport.x - 0.5f) * size.x, (viewport.y - 0.5f) * size.y);
            _rect.anchoredPosition = ClampToCircle(position, Vector2.zero, _range);
        }

        private void ReturnToPool()
        {
            if (_poolObject != null)
                _poolObject.Release();
            else
                gameObject.SetActive(false);
        }

        private Vector2 ClampToCircle(Vector2 position, Vector2 center, float radius)
        {
            Vector2 direction = position - center;

            if (direction.sqrMagnitude <= radius * radius)
                return position;

            return center + direction.normalized * radius;
        }

        private void ShowInfo()
        {
            if (_infoText != null)
                _infoText.gameObject.SetActive(true);
        }

        private void HideInfo()
        {
            if (_infoText != null)
                _infoText.gameObject.SetActive(false);
        }
    }
}
