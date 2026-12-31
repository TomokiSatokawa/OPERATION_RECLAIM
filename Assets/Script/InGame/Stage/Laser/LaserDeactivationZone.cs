using System;
using System.Collections;
using System.Collections.Generic;
using InGame.Bot;
using InGame.Common;
using UnityEngine;

namespace InGame.Stage
{
    /// <summary>
    /// キャラクターがエリアに入ってから一定時間後に指定されたレーザーを一斉に解除します。
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class LaserDeactivationZone : MonoBehaviour
    {
        [SerializeField] private LaserBase[] _targetLasers;
        [Tooltip("エリアに入ってからレーザーを一斉に解除するまでの秒数")]
        [SerializeField, Min(0f)] private float _deactivationDelay = 3f;
        [SerializeField] private bool _requireAlly;

        private readonly HashSet<Collider> _collidersInZone = new();
        private Coroutine _deactivationCoroutine;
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
                EndDeactivation();
        }

        private void OnDisable()
        {
            _collidersInZone.Clear();
            EndDeactivation();
        }

        private void OnTriggerEnter(Collider other)
        {
            CharacterContext character = other.GetComponentInParent<CharacterContext>();
            if (character == null)
                return;

            if (_requireAlly && (character.TeamType != TeamType.Player ||
                !character.TryGetComponent<BotController>(out _)))
                return;

            if (_collidersInZone.Add(other) && _collidersInZone.Count == 1)
                BeginDeactivation();
        }

        private void OnTriggerExit(Collider other)
        {
            if (_collidersInZone.Remove(other) && _collidersInZone.Count == 0)
                EndDeactivation();
        }

        private void BeginDeactivation()
        {
            if (_deactivationDelay <= 0f)
            {
                _isDeactivated = true;
                SetDeactivation(true);
                OnDeactivated?.Invoke();
                return;
            }

            _deactivationCoroutine = StartCoroutine(DeactivateAfterDelay());
        }

        private void EndDeactivation()
        {
            if (_deactivationCoroutine != null)
            {
                StopCoroutine(_deactivationCoroutine);
                _deactivationCoroutine = null;
            }

            if (!_isDeactivated)
                return;

            _isDeactivated = false;
            SetDeactivation(false);
        }

        private IEnumerator DeactivateAfterDelay()
        {
            yield return new WaitForSeconds(_deactivationDelay);

            _deactivationCoroutine = null;
            _isDeactivated = true;
            SetDeactivation(true);
            OnDeactivated?.Invoke();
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
