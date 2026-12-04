using System;
using Common;
using Common.Motion;
using UnityEngine;

namespace InGame.Common
{
    public class HealthControl : MonoBehaviour, IDamageable
    {
        [SerializeField] private int _maxHp;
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
        }

        public void Damage(int damageAmount)
        {
            _hp -= damageAmount;

            if(_hp <= 0)
            {
                Die();
            } 
        }

        private void Die()
        {
            _animationPlayer.PlayDie();
            OnDie?.Invoke();
            IsDie = true;
        }
    }

    public interface IDamageable
    {
        public int HP { get; }
        public TeamType Team { get; }
        public void Damage(int damageAmount);
    }
}
