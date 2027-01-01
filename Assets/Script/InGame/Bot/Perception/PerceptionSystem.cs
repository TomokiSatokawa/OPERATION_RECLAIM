using System.Collections.Generic;
using System.Linq;
using InGame.Common;
using InGame.Difficulty;
using UnityEngine;

namespace InGame.Bot.Perception
{
    /// <summary>
    /// Maintains character perception, target predictions, and target selection.
    /// </summary>
    public class PerceptionSystem : MonoBehaviour
    {
        [Header("Šî‘bî•ñ")]
        [SerializeField] private PerceptionBaseData _perceptionBaseData;
        [Header("ƒvƒƒpƒeƒB")]
        [SerializeField] private PerceptionData _perceptionData;

        private VisionSensor _visionSensor;
        private SoundSensor _soundSensor;

        //ŠO•”API
        /// <summary> “G‚ğ’¼‹‚µ‚Ä‚¢‚é‚© </summary>
        public bool IsVisible => _visionSensor.VisibleTargets.Any(target => target != null && !target.IsDestroyed);
        public bool HasSoundData => _soundSensor.SoundDataCount > 0;
        public IReadOnlyVisionSensor VisionSensor => _visionSensor;
        //TODO:IReadOnly‚ğg—p‚·‚é
        public IReadOnlyDictionary<ITrackingData, TargetTracker> TargetTracker => _targetTrackerDictionary;

        private readonly Dictionary<ITrackingData, TargetTracker> _targetTrackerDictionary = new();
        private readonly Dictionary<CharacterContext, TrackingTarget> _trackingDictionary = new();
        private readonly List<CharacterContext> _destroyedTargets = new();

        public void Initialize(PerceptionData data)
        {
            _perceptionData = data;
        }

        private void Start()
        {
            _visionSensor = new VisionSensor(_perceptionData.VisionSensorData);
            _soundSensor = new SoundSensor(_perceptionData.SoundSensorData);

            foreach (var target in TeamUnitDatabase.GetUnit(_perceptionBaseData.TargetTeam))
            {
                if (target == null || target.HealthControl == null || target.HealthControl.IsDie)
                    continue;

                _trackingDictionary.Add(target, new() { Target = target });
            }

            _visionSensor.Initialize(_perceptionBaseData, _trackingDictionary.Values);
            _soundSensor.Initialize(_perceptionBaseData);

            foreach (var target in _trackingDictionary.Values)
            {
                if (target != null && !_targetTrackerDictionary.ContainsKey(target))
                {
                    _targetTrackerDictionary.Add(target, new(target, _perceptionBaseData, _perceptionData.TargetTrackerData));
                }
            }
        }

        private void OnDestroy()
        {
            _soundSensor?.Dispose();
        }
        private void Update()
        {
            RemoveDestroyedTargets();

            _visionSensor.Tick(GameTimer.DeltaTime);
            _soundSensor.Tick(GameTimer.DeltaTime);

            foreach (var target in _visionSensor.VisibleTargets)
            {
                if (target == null || target.IsDestroyed)
                {
                    continue;
                }

                if (!_targetTrackerDictionary.TryGetValue(target, out var tracker))
                {
                    // Also register targets that join after startup.
                    tracker = new(target, _perceptionBaseData, _perceptionData.TargetTrackerData);
                    _targetTrackerDictionary.Add(target, tracker);
                }

                tracker.Track(target.Position, GameTimer.DeltaTime);
            }

            foreach (var tracker in _targetTrackerDictionary.Values)
            {
                tracker.Tick(GameTimer.DeltaTime);
            }
        }

        private void OnDrawGizmos()
        {
            if (_visionSensor != null)
            {
                _visionSensor.DrawGizmos();
            }

            foreach (var tracker in _targetTrackerDictionary.Values)
            {
                tracker.DrawGizmos();
            }
        }

        //ŠO•”API

        private void RemoveDestroyedTargets()
        {
            _destroyedTargets.Clear();

            foreach (var entry in _trackingDictionary)
            {
                if (entry.Value == null || entry.Value.IsDestroyed)
                    _destroyedTargets.Add(entry.Key);
            }

            foreach (var target in _destroyedTargets)
            {
                if (_trackingDictionary.TryGetValue(target, out var trackingTarget) && trackingTarget != null)
                    _targetTrackerDictionary.Remove(trackingTarget);

                if (target != null)
                    SoundSensor.ForgetSource(target.transform.GetInstanceID());

                _trackingDictionary.Remove(target);
            }
        }

        /// <summary>
        /// —LŒø‚È—\‘ª‚Í‚ ‚é‚©
        /// </summary>
        public bool HasTracking()
        {
            foreach (var tracker in _targetTrackerDictionary.Values)
            {
                if (tracker.HasPrediction())
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Å“K‚È“G‚ğæ“¾
        /// </summary>
        public ITrackingData GetBestTarget()
        {
            //‹”F‚µ‚Ä‚¢‚é‚à‚Ì‚©‚ç’T‚·
            if (IsVisible)
            {
                return GetNearestVisibleTarget();
            }
            //—\‘ª‚©‚ç’T‚·
            else if (HasTracking())
            {
                float nearestSqr = float.MaxValue;
                ITrackingData nearestTarget = null;

                //ˆê”Ô‹ß‚¢“G‚·
                foreach (var kv in _targetTrackerDictionary)
                {
                    if (!kv.Value.HasPrediction())
                        continue;

                    var sqr = (_perceptionBaseData.BotTransform.position - kv.Value.GetPositionAtTime()).sqrMagnitude;
                    if (sqr < nearestSqr)
                    {
                        nearestTarget = kv.Key;
                        nearestSqr = sqr;
                    }
                }
                return nearestTarget;
            }
            //’®Šoî•ñ‚©‚ç’T‚·
            else if (HasSoundData)
            {
                if (_soundSensor.TryGetNearestPosition(out var position))
                {
                    return new TrackingPosition() { TargetPosition = position };
                }
            }

            //“Gî•ñ‚È‚µ
            return null;
        }

        public TrackingTarget GetNearestVisibleTarget()
        {
            TrackingTarget nearest = null;
            float nearestSqr = float.MaxValue;
            foreach (var target in _visionSensor.VisibleTargets)
            {
                if (target == null || target.IsDestroyed)
                    continue;

                float sqr = (_perceptionBaseData.BotTransform.position - target.Position).sqrMagnitude;
                if (sqr < nearestSqr)
                {
                    nearest = target;
                    nearestSqr = sqr;
                }
            }
            return nearest;
        }

        /// <summary>
        /// ‘ÎÛ‚Ì“G‚ğ‹”F‚µ‚Ä‚¢‚é‚©
        /// </summary>
        public bool CheckTargetVisibility(ITrackingData target)
        {
            return target != null
                && !target.IsDestroyed
                && _visionSensor.VisibleTargets.Contains(target);
        }
        public bool TryGetNearestSoundPosition(out Vector3 position)
        {
            return _soundSensor.TryGetNearestPosition(out position);
        }

        /// <summary>Returns the position of the part currently visible to the VisionSensor.</summary>
        public bool TryGetVisibleAimPosition(ITrackingData target, out Vector3 position)
        {
            if (target is TrackingTarget trackingTarget)
                return _visionSensor.TryGetAimPosition(trackingTarget, out position);

            position = target != null ? target.Position : Vector3.zero;
            return false;
        }

        /// <summary>
        /// ‘ÎÛ‚Ì“G‚Ì—\‘ªˆÊ’u‚ğæ“¾
        /// </summary>
        public bool TryGetTargetPredictedPosition(ITrackingData target, out Vector3 position)
        {
            position = Vector3.zero;

            if (target == null || target.IsDestroyed)
                return false;

            if (target is TrackingPosition pos)
            {
                position = pos.TargetPosition;
                return true;
            }

            if (!_targetTrackerDictionary.TryGetValue(target, out var tracker))
                return false;

            if (!tracker.HasPrediction())
                return false;

            position = tracker.GetPositionAtTime();
            return true;
        }

        /// <summary>
        /// ‘ÎÛ‚Ì“G‚É‘Î‚·‚éÅ“K‚ÈˆÊ’u‚ğ•Ô‚·
        /// </summary>
        public bool TryGetTargetCurrentPosition(ITrackingData target, out Vector3 position)
        {
            //‹”F‚µ‚Ä‚¢‚é‚È‚ç‚»‚Ì‚Ü‚Ü‚ÌˆÊ’u
            if (CheckTargetVisibility(target))
            {
                position = target.Position;
                return true;
            }

            //—\‘zŸ‘æ
            return TryGetTargetPredictedPosition(target, out position);
        }
    }
}
