using CoreKit;
using CoreKit.ObjectPool;
using UnityEngine;
using UnityEngine.UI;

namespace InGame.UI.Map
{
    public class MapPinTracker : MonoBehaviour
    {
        [SerializeField] private RectTransform _rect;
        [SerializeField] private Image _image;
        [SerializeField] private float _range;
        private Camera _mapCamera;
        private MapPinBase _target;
        private RectTransform _mapRect;
        private PoolObject _poolObject;

        private void Awake()
        {
            _poolObject = GetComponent<PoolObject>();
        }

        public void Initialize(Camera mapCamera, MapPinBase tracking, RectTransform mapRect,PinData pinData)
        {
            _mapCamera = mapCamera;
            _target = tracking;
            _mapRect = mapRect;
            _image.sprite = pinData.Image;
            _image.color = pinData.Color;

            if (_rect == null)
                _rect = this.transform as RectTransform;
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

            var size = _mapRect.rect.size;
            var pos = new Vector2((viewport.x - 0.5f) * size.x, (viewport.y - 0.5f) * size.y);
            pos = ClampToCircle(pos, Vector2.zero, _range);

            _rect.anchoredPosition = pos;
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
    }
}
