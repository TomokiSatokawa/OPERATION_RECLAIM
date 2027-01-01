using System;
using System.Collections.Generic;
using InGame.Bot;
using InGame.Common;
using UnityEngine;

namespace InGame.Stage
{
    /// <summary>
    /// 入場時にレーザーを解除し、対象者全員の退場から一定時間後に再起動します。
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class LaserDeactivationZone : MonoBehaviour
    {
        [SerializeField] private LaserBase[] _targetLasers;
        [Tooltip("対象者全員が退場してからレーザーを再起動するまでの秒数")]
        [SerializeField, Min(0f)] private float _reactivationDelay = 3f;
        [SerializeField] private bool _requireAlly;
        [Tooltip("味方Bot限定のエリアでプレイヤー本人の解除も許可する")]
        [SerializeField] private bool _allowPlayer;

        private readonly HashSet<Collider> _collidersInZone = new();
        private bool _isDeactivated;

        public event Action OnDeactivated;

        private void Awake()
        {
            // 既存のシーンにも Trigger イベントを受け取れる Rigidbody を用意します。
            if (!TryGetComponent(out Rigidbody body))
                body = gameObject.AddComponent<Rigidbody>();

            body.isKinematic = true;
            body.useGravity = false;
        }

        private void FixedUpdate()
        {
            if (_collidersInZone.Count == 0)
                return;

            _collidersInZone.RemoveWhere(IsInactiveCollider);
            if (_collidersInZone.Count == 0)
                ScheduleReactivation();
        }

        private void OnDisable()
        {
            CancelInvoke(nameof(Reactivate));
            _collidersInZone.Clear();
            Reactivate();
        }

        private void OnTriggerEnter(Collider other)
        {
            CharacterContext character = other.GetComponentInParent<CharacterContext>();
            if (character == null)
                return;

            if (_requireAlly && (character.TeamType != TeamType.Player ||
                (!_allowPlayer && !character.TryGetComponent<BotController>(out _))))
                return;

            if (_collidersInZone.Add(other) && _collidersInZone.Count == 1)
                BeginDeactivation();
        }

        private void OnTriggerExit(Collider other)
        {
            if (_collidersInZone.Remove(other) && _collidersInZone.Count == 0)
                ScheduleReactivation();
        }

        private void BeginDeactivation()
        {
            CancelInvoke(nameof(Reactivate));
            if (_isDeactivated)
                return;

            _isDeactivated = true;
            SetDeactivation(true);
            OnDeactivated?.Invoke();
        }

        private void ScheduleReactivation()
        {
            if (_reactivationDelay <= 0f)
                Reactivate();
            else
                Invoke(nameof(Reactivate), _reactivationDelay);
        }

        private void Reactivate()
        {
            if (!_isDeactivated || _collidersInZone.Count > 0)
                return;

            _isDeactivated = false;
            SetDeactivation(false);
        }

        private void SetDeactivation(bool isDeactivated)
        {
            if (_targetLasers == null)
                return;

            foreach (LaserBase laser in _targetLasers)
            {
                if (laser == null)
                    continue;

                if (isDeactivated)
                    laser.RegisterDeactivation(this);
                else
                    laser.UnregisterDeactivation(this);
            }
        }

        private static bool IsInactiveCollider(Collider collider)
        {
            return collider == null || !collider.enabled || !collider.gameObject.activeInHierarchy;
        }
    }
}
