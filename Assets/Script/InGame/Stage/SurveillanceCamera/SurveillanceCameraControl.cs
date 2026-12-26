using System;
using System.Collections.Generic;
using CoreKit.ObjectPool;
using InGame.Bot.Perception;
using InGame.Common;
using UnityEngine;

namespace InGame.Stage.SurveillanceCamera
{
    /// <summary>
    /// 監視カメラのスポットライトに対象が入った瞬間に、音データとして通知する
    /// </summary>
    public class SurveillanceCameraControl : MonoBehaviour, IDamageable
    {
        [SerializeField] private SpotlightDetector _spotlightDetector;
        [SerializeField] private PoolManager _poolManager;
        [SerializeField] private PoolObject _breakEffect;
        [SerializeField] private TeamType _targetTeam;
        [SerializeField] private TeamType _myTeam;
        [SerializeField] private float _noticeRadius;

        public event Action OnBreak;

        private HashSet<CharacterContext> _previousInside = new HashSet<CharacterContext>();
        private HashSet<CharacterContext> _currentInside = new HashSet<CharacterContext>();

        public int HP => 1;

        public TeamType Team => _myTeam;

        public void Damage(CharacterContext context, int damageAmount)
        {
            var effect = _poolManager.Get(_breakEffect);
            effect.transform.position = this.transform.position;
            OnBreak?.Invoke();
            Destroy(this.gameObject);
        }

        private void Update()
        {
            _currentInside.Clear();

            foreach (var target in TeamUnitDatabase.GetUnit(_targetTeam))
            {
                if (!_spotlightDetector.IsInSpotlight(target.transform.position))
                {
                    continue;
                }

                _currentInside.Add(target);

                // 前フレームは範囲外 → 今回範囲内 = Enter
                if (!_previousInside.Contains(target))
                {
                    SoundSensor.AddSoundData(target.transform.position, _noticeRadius, _targetTeam);
                }
            }

            // 現在の状態を次フレームの「前回」にする
            (_previousInside, _currentInside) = (_currentInside, _previousInside);
        }
    }
}