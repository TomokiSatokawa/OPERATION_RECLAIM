using System;
using System.Collections.Generic;
using CoreKit.ObjectPool;
using InGame.Common;
using UnityEngine;

namespace InGame.UI.Map
{
    /// <summary>
    /// Displays registered map pins and removes unit pins when their owners die.
    /// </summary>
    public class MapPinManager : MonoBehaviour
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private RectTransform _mapRect;
        [SerializeField] private PoolManager _poolManager;
        [SerializeField] private PoolObject _pinPrefab;
        [SerializeField] private Transform[] _trackingDatas;
        [SerializeField] private PinData _pinData;

        private readonly Dictionary<MapPinBase, PoolObject> _poolDic = new();
        private readonly Dictionary<MapPinBase, (HealthControl HealthControl, Action Callback)> _deathCallbacks = new();

        private void Start()
        {
            MapPinRegistry.OnCreate += CreatePin;
            MapPinRegistry.OnDelete += DeletePin;

            foreach (MapPinBase pin in MapPinRegistry.Pins)
                CreatePin(pin);

            if (_trackingDatas == null)
                return;

            foreach (var target in _trackingDatas)
                RegisterTrackingTarget(target);
        }

        private void OnDestroy()
        {
            MapPinRegistry.OnCreate -= CreatePin;
            MapPinRegistry.OnDelete -= DeletePin;

            foreach (var registration in _deathCallbacks.Values)
            {
                if (registration.HealthControl != null)
                    registration.HealthControl.OnDie -= registration.Callback;
            }

            _deathCallbacks.Clear();
            foreach (var poolObject in _poolDic.Values)
            {
                if (poolObject == null)
                    continue;

                if (_poolManager != null)
                    _poolManager.Release(poolObject);
                else
                    poolObject.Release();
            }

            _poolDic.Clear();
        }

        public void RegisterTrackingTarget(Transform target, string pinInfo = null)
        {
            if (target == null)
                return;

            PinData data = pinInfo == null ? _pinData : _pinData.CopyWithInfo(pinInfo);
            MapPinBase tracking = MapPinRegistry.RegisterPin(data, target);
            HealthControl healthControl = target.GetComponentInParent<HealthControl>();
            if (healthControl == null)
                return;

            Action onDeath = () => UnregisterTrackingTarget(tracking);
            _deathCallbacks.Add(tracking, (healthControl, onDeath));
            healthControl.OnDie += onDeath;

            if (healthControl.IsDie)
                onDeath();
        }

        private void UnregisterTrackingTarget(MapPinBase tracking)
        {
            RemoveDeathCallback(tracking);
            MapPinRegistry.TryUnregisterPin(tracking);
        }

        private void RemoveDeathCallback(MapPinBase tracking)
        {
            if (!_deathCallbacks.TryGetValue(tracking, out var registration))
                return;

            if (registration.HealthControl != null)
                registration.HealthControl.OnDie -= registration.Callback;

            _deathCallbacks.Remove(tracking);
        }

        private void CreatePin(MapPinBase data)
        {
            if (_poolDic.ContainsKey(data))
                return;

            var poolObject = _poolManager.Get(_pinPrefab);
            var pin = poolObject.GetCustomComponent<MapPinTracker>();
            pin.transform.SetParent(_mapRect, false);
            pin.Initialize(_camera, data, _mapRect, data.PinData);

            _poolDic.Add(data, poolObject);
        }

        private void DeletePin(MapPinBase data)
        {
            RemoveDeathCallback(data);
            if (!_poolDic.TryGetValue(data, out var poolObject))
                return;

            _poolManager.Release(poolObject);
            _poolDic.Remove(data);
        }
    }
}
