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
        private readonly Dictionary<int, PoolObject> _soundIndicators = new();
        private readonly List<int> _inactiveSourceIds = new();

        private void Awake()
        {
            var cameras = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var images = UnityEngine.Object.FindObjectsByType<RawImage>(FindObjectsInactive.Include, FindObjectsSortMode.None);

            foreach (var camera in cameras)
            {
                if (camera.name != "FullMapCamera" || camera.targetTexture == null)
                    continue;

                foreach (var image in images)
                {
                    if (image.texture != camera.targetTexture)
                        continue;

                    _mapTargets.Add(new MapTarget(camera, image.rectTransform));
                    break;
                }

                if (_mapTargets.Count > 0)
                    break;
            }

            if (_mapTargets.Count == 0 && _mapCamera != null && _mapRect != null)
                _mapTargets.Add(new MapTarget(_mapCamera, _mapRect));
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
            RemoveInactiveIndicators();

            foreach (var mapTarget in _mapTargets)
                DisplaySound(sound, mapTarget);
        }

        private void DisplaySound(SoundSensor.SoundData sound, MapTarget mapTarget)
        {
            PoolObject indicator = null;
            if (sound.SourceId != 0
                && _soundIndicators.TryGetValue(sound.SourceId, out var existing)
                && existing != null
                && existing.IsActive)
            {
                indicator = existing;
                indicator.Activate();
            }
            else
            {
                indicator = _poolManager.Get(_prefab);
                if (indicator == null)
                {
                    Debug.LogError("[SoundIndicator] Failed to get an indicator from the pool.");
                    return;
                }

                if (sound.SourceId != 0)
                    _soundIndicators[sound.SourceId] = indicator;
            }

            var rect = indicator.transform as RectTransform;
            rect.SetParent(mapTarget.Camera == _mapCamera ? _content : mapTarget.Rect, false);

            var radius = WorldToMapRadius(mapTarget.Camera, mapTarget.Rect, sound.Position, sound.Radius);
            rect.anchoredPosition = WorldToMapPosition(mapTarget.Camera, mapTarget.Rect, sound.Position);
            rect.sizeDelta = Vector2.one * radius * 2f;

            var tracker = indicator.GetCustomComponent<MapPinTracker>();
            tracker.Initialize(mapTarget.Camera, new FixedPositionMapPin(_pinData, sound.Position), mapTarget.Rect, _pinData);
        }

        private void RemoveInactiveIndicators()
        {
            _inactiveSourceIds.Clear();
            foreach (var pair in _soundIndicators)
            {
                if (pair.Value == null || !pair.Value.IsActive)
                    _inactiveSourceIds.Add(pair.Key);
            }

            foreach (int sourceId in _inactiveSourceIds)
                _soundIndicators.Remove(sourceId);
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