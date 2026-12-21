using CoreKit.ObjectPool;
using CoreKit.UI;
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
        private Camera _mapCamera;
        private MapPinBase _target;
        private RectTransform _mapRect;
        private PoolObject _poolObject;

        private void Awake()
        {
            _poolObject = GetComponent<PoolObject>();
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

            Vector3 viewport = _mapCamera.WorldToViewportPoint(_target.GetPosition());

            Vector2 size = _mapRect.rect.size;
            Vector2 position = new Vector2((viewport.x - 0.5f) * size.x, (viewport.y - 0.5f) * size.y);
            position = ClampToCircle(position, Vector2.zero, _range);

            _rect.anchoredPosition = position;
        }

        private void OnDisable()
        {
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
