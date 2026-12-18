using System;
using Common;
using Common.Motion;
using InGame.UI;
using UnityEngine;

namespace InGame.Common
{
    public class HealthControl : MonoBehaviour, IDamageable
    {
        [SerializeField] private CharacterContext _characterContext;
        [SerializeField] private int _maxHp;
        [SerializeField] private bool _isKillCount;
        [SerializeField] private AnimationPlayer _animationPlayer;
        [SerializeField] private TeamType _teamType;

        public TeamType Team => _teamType;
        public event Action OnDie;
        public bool IsDie = false;
        private int _hp;
        public int HP => _hp;

        private void Start()
        {
            _hp = _maxHp;
            if(_characterContext == null)
                _characterContext = GetComponent<CharacterContext>();
        }

        public void Damage(CharacterContext context, int damageAmount)
        {
            _hp -= damageAmount;

            if(_hp <= 0)
            {
                Die();
                LogMessage.KillMessage(_characterContext, context);
            } 
        }

        private void Die()
        {
            _animationPlayer.PlayDie();
            OnDie?.Invoke();
            IsDie = true;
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
