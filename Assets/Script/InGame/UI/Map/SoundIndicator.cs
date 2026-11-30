using System.Collections.Generic;
using CoreKit.ObjectPool;
using InGame.Bot.Perception;
using UnityEngine;
using UnityEngine.UI;

namespace InGame.UI.Map
{
    /// <summary>
    /// SoundSensorで追加された音の聞こえる範囲を、マップ上に円のUIで可視化する
    /// </summary>
    public class SoundIndicator : MonoBehaviour
    {
        [SerializeField] private PoolObject _prefab;
        [SerializeField] private PoolManager _poolManager;
        [SerializeField] private RectTransform _content;
        [SerializeField] private RectTransform _mapRect;
        [SerializeField] private Camera _mapCamera;
        [SerializeField] private PinData _pinData;

        private readonly List<MapTarget> _mapTargets = new();

        private void Awake()
        {
            if (_mapCamera != null && _mapRect != null)
                _mapTargets.Add(new MapTarget(_mapCamera, _mapRect));

            var cameras = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var images = UnityEngine.Object.FindObjectsByType<RawImage>(FindObjectsInactive.Include, FindObjectsSortMode.None);

            foreach (var camera in cameras)
            {
                if (camera == _mapCamera || camera.targetTexture == null)
                    continue;

                foreach (var image in images)
                {
                    if (image.texture != camera.targetTexture)
                        continue;

                    _mapTargets.Add(new MapTarget(camera, image.rectTransform));
                    break;
                }
            }
        }

        private void OnEnable()
        {
            SoundSensor.OnAddSound += OnAddSound;
        }

        private void OnDisable()
        {
            SoundSensor.OnAddSound -= OnAddSound;
        }

        private static Vector2 WorldToMapPosition(Camera mapCamera, RectTransform mapRect, Vector3 worldPosition)
        {
            Vector3 viewport = mapCamera.WorldToViewportPoint(worldPosition);
            var size = mapRect.rect.size;
            return new Vector2((viewport.x - 0.5f) * size.x, (viewport.y - 0.5f) * size.y);
        }

        private static float WorldToMapRadius(Camera mapCamera, RectTransform mapRect, Vector3 worldCenter, float worldRadius)
        {
            var edge = worldCenter + mapCamera.transform.right * worldRadius;
            return Vector2.Distance(
                WorldToMapPosition(mapCamera, mapRect, worldCenter),
                WorldToMapPosition(mapCamera, mapRect, edge));
        }

        private void OnAddSound(SoundSensor.SoundData sound)
        {
            foreach (var mapTarget in _mapTargets)
                DisplaySound(sound, mapTarget);
        }

        private void DisplaySound(SoundSensor.SoundData sound, MapTarget mapTarget)
        {
            var indicator = _poolManager.Get(_prefab);
            if (indicator == null)
            {
                Debug.LogError("[SoundIndicator] PoolからIndicatorを取得できませんでした");
                return;
            }

            var rect = indicator.transform as RectTransform;
            rect.SetParent(mapTarget.Camera == _mapCamera ? _content : mapTarget.Rect, false);

            var radius = WorldToMapRadius(mapTarget.Camera, mapTarget.Rect, sound.Position, sound.Radius);
            rect.anchoredPosition = WorldToMapPosition(mapTarget.Camera, mapTarget.Rect, sound.Position);
            rect.sizeDelta = Vector2.one * radius * 2f;

            var tracker = indicator.GetCustomComponent<MapPinTracker>();
            tracker.Initialize(mapTarget.Camera, new FixedPositionMapPin(_pinData, sound.Position), mapTarget.Rect, _pinData);
        }

        private readonly struct MapTarget
        {
            public readonly Camera Camera;
            public readonly RectTransform Rect;

            public MapTarget(Camera camera, RectTransform rect)
            {
                Camera = camera;
                Rect = rect;
            }
        }
    }
}