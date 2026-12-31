using System;
using System.Collections.Generic;
using InGame.UI;
using UnityEngine;
using InGame.Common;
using InGame.Enemy;
using InGame.Difficulty;

namespace InGame.Bot.Perception
{
    /// <summary>
    /// Botが聞いた音の位置を保持し、時間経過・接近で破棄する聴覚センサー
    /// </summary>
    [System.Serializable]
    public class SoundSensor
    {
        private static readonly List<SoundSensor> _sensors = new();

        [SerializeField] private float _validDuration;
        [SerializeField] private float _cancelDistance;

        private readonly List<SoundData> _soundDatas = new();
        private PerceptionBaseData _baseData;
        private bool _isInitialized;

        public static event Action<SoundData> OnAddSound;
        public static event Action<int> OnRemoveSource;

        public SoundSensor(SoundSensorData data)
        {
            _validDuration = data.ValidDuration;
            _cancelDistance = data.CancelDistance;
        }


        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _sensors.Clear();
            OnAddSound = null;
            OnRemoveSource = null;
        }

        /// <summary>
        /// Removes retained sound positions for a unit after it dies.
        /// </summary>
        public static void ForgetSource(int sourceId)
        {
            if (sourceId == 0)
                return;

            foreach (var sensor in _sensors)
            {
                for (int i = sensor._soundDatas.Count - 1; i >= 0; i--)
                {
                    if (sensor._soundDatas[i].SourceId == sourceId)
                        sensor._soundDatas.RemoveAt(i);
                }
            }

            OnRemoveSource?.Invoke(sourceId);
        }

        public int SoundDataCount => _soundDatas.Count;

        public void Initialize(PerceptionBaseData baseData)
        {
            _baseData = baseData;

            if (_isInitialized)
                return;

            _isInitialized = true;
            _sensors.Add(this);
        }

        /// <summary>
        /// Botが破棄・無効化されるときに必ず呼ぶ（static listからの登録解除）
        /// </summary>
        public void Dispose()
        {
            _sensors.Remove(this);
            _soundDatas.Clear();
            _isInitialized = false;
        }

        public void Tick(float deltaTime)
        {
            Vector3 botPosition = _baseData.BotTransform.position;
            float cancelSqr = _cancelDistance * _cancelDistance;

            // 後ろから回すので、ループ中にRemoveAtしてもindexがずれない
            for (int i = _soundDatas.Count - 1; i >= 0; i--)
            {
                SoundData data = _soundDatas[i];

                // タイムアウト
                data.ElapsedTime += deltaTime;
                if (data.ElapsedTime > _validDuration)
                {
                    _soundDatas.RemoveAt(i);
                    continue;
                }

                _soundDatas[i] = data;

                // 近づいた
                // Keep ongoing, moving sounds while the listener is close to the source.
                if (data.SourceId == 0 && (data.Position - botPosition).sqrMagnitude < cancelSqr)
                {
                    _soundDatas.RemoveAt(i);
                }
            }
        }

        /// <summary>
        /// 音を発生させる。radius内にいるセンサーだけが聞き取る
        /// </summary>
        public static void AddSoundData(Vector3 position, float radius, TeamType team, int sourceId = 0)
        {
            var soundData = new SoundData()
            {
                Position = position,
                Time = Time.time,
                ElapsedTime = 0f,
                Radius = radius,
                Team = team,
                SourceId = sourceId,
            };

            float radiusSqr = radius * radius;

            foreach (var sensor in _sensors)
            {
                //無効
                if (sensor._baseData.CharacterContext.HealthControl.IsDie)
                    continue;

                Vector3 botPosition = sensor._baseData.BotTransform.position;

                //対象チームではない
                if (sensor._baseData.TargetTeam != team)
                    continue;

                //聞こえない範囲
                if ((botPosition - position).sqrMagnitude > radiusSqr)
                    continue;
                if (team == TeamType.Enemy && sensor._baseData.TargetTeam == TeamType.Enemy)
                {
                    CharacterContext heardEnemy = null;
                    float nearestSqr = float.MaxValue;

                    foreach (var enemy in TeamUnitDatabase.GetUnit(TeamType.Enemy))
                    {
                        if (enemy == null)
                            continue;

                        if (sourceId != 0 && enemy.transform.GetInstanceID() == sourceId)
                        {
                            heardEnemy = enemy;
                            break;
                        }

                        float distanceSqr = (enemy.transform.position - position).sqrMagnitude;
                        if (distanceSqr < nearestSqr)
                        {
                            nearestSqr = distanceSqr;
                            heardEnemy = enemy;
                        }
                    }

                    heardEnemy?.GetComponent<EnemyOutline>()?.ShowWhenHeard();
                }

                if (sourceId == 0)
                {
                    sensor._soundDatas.Add(soundData);
                }
                else
                {
                    int existingIndex = sensor._soundDatas.FindIndex(data => data.SourceId == sourceId);
                    if (existingIndex >= 0)
                        sensor._soundDatas[existingIndex] = soundData;
                    else
                        sensor._soundDatas.Add(soundData);
                }

                DirectionIndicator.ShowDirection(sensor._baseData.BotTransform, sensor._baseData.TargetTeam);
            }

            OnAddSound?.Invoke(soundData);
        }

        public bool TryGetNearestPosition(out Vector3 position)
        {
            position = Vector3.zero;
            float nearestSqr = float.MaxValue;
            Vector3 botPosition = _baseData.BotTransform.position;

            foreach (var soundData in _soundDatas)
            {
                float sqr = (botPosition - soundData.Position).sqrMagnitude;
                if (sqr < nearestSqr)
                {
                    nearestSqr = sqr;
                    position = soundData.Position;
                }
            }

            return nearestSqr != float.MaxValue;
        }
    }
}