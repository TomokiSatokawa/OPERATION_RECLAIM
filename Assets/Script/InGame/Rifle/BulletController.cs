using CoreKit.ObjectPool;
using CoreKit.Sound;
using Generated.DynamicEnums;
using InGame.Common;
using UnityEngine;

namespace InGame.Player.Rifle
{
    public class BulletController : MonoBehaviour
    {
        [SerializeField] private float _moveSpeed;
        [SerializeField] private float _deleteDistance;
        [SerializeField, Min(1)] private int _damageAmount;
        [SerializeField] private float _rayDistance;
        [SerializeField] private LayerMask _rayMask;
        [SerializeField] private GameObject _bulletHole;
        [SerializeField] private PoolObject _hitEffect;
        [SerializeField] private float _effectOffset;
        [SerializeField] private float _bulletWhizSoundDistance;

        private Vector3 _targetPosition;
        private CharacterContext _context;
        private Transform _ownerRoot;
        private static Sound3DSetting _setting;
        private PoolManager _pool;

        private void Start()
        {
            if (_setting == null)
            {
                _setting = new Sound3DSetting();
                _setting.MaxDistance = _bulletWhizSoundDistance;
            }
        }

        private void FixedUpdate()
        {
            var offset = _targetPosition - transform.position;
            if (offset.sqrMagnitude <= Mathf.Epsilon)
            {
                Destroy(gameObject);
                return;
            }

            var direction = offset.normalized;
            var stepDistance = _moveSpeed * GameTimer.FixedDeltaTime;
            // Sweep this tick's travel before moving; otherwise a fast projectile can cross a close target between checks.
            var hits = Physics.RaycastAll(transform.position, direction, Mathf.Max(stepDistance, _rayDistance),
                _rayMask, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            foreach (var hit in hits)
            {
                if (hit.transform.root == _ownerRoot)
                    continue;

                if (hit.transform.root.TryGetComponent(out IDamageable damageable)
                    && damageable.Team == _context.TeamType)
                    continue;

                HandleHit(hit);
                return;
            }

            transform.up = direction;
            transform.position += direction * stepDistance;
            if ((_targetPosition - transform.position).sqrMagnitude < _deleteDistance * _deleteDistance)
                Destroy(gameObject);
        }

        private void HandleHit(RaycastHit hit)
        {
            if (hit.transform.root.TryGetComponent(out IDamageable damageable))
            {
                if (damageable.Team == _context.TeamType)
                    return;
                damageable.Damage(_context, _damageAmount);
            }

            Sound3DPlayer.Play3D(SEType.BulletWhiz, transform.position, _setting);
            CreateBulletHole(hit);
            Destroy(gameObject);

            var effect = _pool.Get(_hitEffect);
            effect.transform.position = hit.point + hit.normal * _effectOffset;
        }

        private void CreateBulletHole(RaycastHit hit)
        {
            var hole = Instantiate(_bulletHole);
            hole.transform.position = hit.point + hit.normal * 0.25f;
            hole.transform.forward = hit.normal * -1;
            Destroy(hole, 3f);
        }

        public void SetData(Vector3 target, CharacterContext context, PoolManager pool, Transform ownerRoot)
        {
            _targetPosition = target;
            _context = context;
            _pool = pool;
            _ownerRoot = ownerRoot;
        }
    }
}
