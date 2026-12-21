using System;
using Common;
using Common.Motion;
using InGame.UI;
using UnityEngine;

namespace InGame.Common
{
    /// <summary>
    /// キャラクターのHPと実行中の死亡状態を管理します。
    /// </summary>
    public class HealthControl : MonoBehaviour, IDamageable
    {
        [SerializeField] private CharacterContext _characterContext;
        [SerializeField] private int _maxHp;
        [SerializeField] private bool _isKillCount;
        [SerializeField] private AnimationPlayer _animationPlayer;
        [SerializeField] private TeamType _teamType;

        private int _hp;

        public TeamType Team => _teamType;
        public int HP => _hp;
        public bool IsDie { get; private set; }

        public event Action OnDie;

        private void Start()
        {
            _hp = _maxHp;
            if(_characterContext == null)
                _characterContext = GetComponent<CharacterContext>();
        }

        public void Damage(CharacterContext context, int damageAmount)
        {
            if (IsDie)
                return;

            _hp -= damageAmount;

            if (_hp <= 0)
            {
                Die();
                LogMessage.KillMessage(_characterContext, context);
            }
        }

        private void Die()
        {
            if (IsDie)
                return;

            IsDie = true;
            _animationPlayer.PlayDie();
            OnDie?.Invoke();
            if (_isKillCount)
                ScoreManager.Instance.AddKillCount();
        }
    }

    public interface IDamageable
    {
        public int HP { get; }
        public TeamType Team { get; }
        public void Damage(CharacterContext context, int damageAmount);
    }
}
