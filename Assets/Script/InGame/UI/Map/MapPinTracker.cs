using CoreKit.ObjectPool;
using CoreKit.UI;
using DG.Tweening;
using InGame.Command;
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
        private const float LabelGap = 4f;

        [SerializeField] private float _pinZoomWeight = 0.85f;

        [SerializeField] private RectTransform _rect;
        [SerializeField] private Image _image;
        [SerializeField] private HoverChecker _hoverChecker;
        [SerializeField] private TextMeshProUGUI _infoText;
        [SerializeField] private float _range;
        [SerializeField] private bool _useRectangularBounds;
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
        private Vector2 _baseIconSize;
        private CommandCameraControl _commandCamera;

        private void Awake()
        {
            _poolObject = GetComponent<PoolObject>();
            if (_image != null)
            {
                _imageScale = _image.rectTransform.localScale;
                _baseIconSize = _image.rectTransform.sizeDelta;
            }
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

        private void LateUpdate()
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

            _commandCamera = null;
            if (_useRectangularBounds && _mapCamera != null)
                _mapCamera.TryGetComponent(out _commandCamera);

            if (!_ignorePinDataSize)
                _baseIconSize = Vector2.one * pinData.Size;
            _image.rectTransform.sizeDelta = _baseIconSize;

            if (_rect == null)
                _rect = transform as RectTransform;

            if (_infoText != null)
            {
                _infoText.text = pinData.PinInfo;
                _infoText.raycastTarget = false;
            }

            _appearTween?.Kill();
            _image.rectTransform.localScale = _imageScale;
            if (_mapCamera != null && _mapRect != null && _rect != null && _target != null)
                UpdatePosition();

            if (pinData.PlayAppearAnimation)
            {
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
            if (!_useRectangularBounds)
            {
                _rect.anchoredPosition = ClampToCircle(position, Vector2.zero, _range);
                return;
            }

            RectTransform icon = _image.rectTransform;
            // 出現演出の localScale と独立して、元のサイズからズーム倍率を反映する。
            if (_commandCamera != null)
            {
                float zoomWeight = _pinZoomWeight * _target.PinData.ZoomWeightMultiplier;
                float pinScale = Mathf.Lerp(1f, _commandCamera.ZoomFactor, zoomWeight);
                Vector2 zoomedSize = _baseIconSize * pinScale;
                if (icon.sizeDelta != zoomedSize)
                    icon.sizeDelta = zoomedSize;
            }

            // 指示ピンはズームや出現演出でサイズが変わっても中心を指定地点に保つ。
            Vector2 displaySize = Vector2.Scale(icon.rect.size, icon.localScale);
            Vector2 iconSize = _target.PinData.ClampCenterOnly
                ? Vector2.zero
                : displaySize;
            _rect.anchoredPosition = MapPinBounds.ClampToRectangle(position, size, iconSize);

            if (_infoText != null && _infoText.gameObject.activeSelf)
                UpdateLabelPosition(size, displaySize.y);
        }

        private void UpdateLabelPosition(Vector2 mapSize, float iconHeight)
        {
            RectTransform label = _infoText.rectTransform;
            Vector2 pin = _rect.anchoredPosition;
            float halfHeight = Mathf.Max(label.rect.height, _infoText.preferredHeight) * 0.5f;
            float offset = iconHeight * 0.5f + LabelGap + halfHeight;
            float limitX = Mathf.Max(0f, (mapSize.x - label.rect.width) * 0.5f);
            float x = Mathf.Clamp(pin.x, -limitX, limitX) - pin.x;
            float y = pin.y + offset + halfHeight <= mapSize.y * 0.5f ? offset : -offset;
            label.anchoredPosition = new Vector2(x, y);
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

    /// <summary>
    /// マップ中心から対象への方向を保ち、ピン全体が矩形内に収まる表示位置を求める。
    /// </summary>
    internal static class MapPinBounds
    {
        public static Vector2 ClampToRectangle(Vector2 position, Vector2 mapSize, Vector2 iconSize)
        {
            Vector2 halfExtent = (mapSize - iconSize) * 0.5f;
            if (halfExtent.x <= 0f || halfExtent.y <= 0f)
                return Vector2.zero;

            float ratio = Mathf.Max(Mathf.Abs(position.x) / halfExtent.x, Mathf.Abs(position.y) / halfExtent.y);
            return ratio > 1f ? position / ratio : position;
        }
    }
}
