using Common;
using InGame.Common;
using UnityEngine;


namespace InGame.Stage
{
    /// <summary>
    /// 接触した対象にダメージを与えるセキュリティレーザー。
    /// </summary>
    public class SecurityLaser : LaserBase
    {
        [SerializeField] private CharacterContext _damageSource;
        [SerializeField] private LineRenderer[] _laserRenderer;
        [SerializeField] private float _maxDistance;
        [SerializeField] private LayerMask _targetLayerMask;
        [SerializeField] private bool _isLaserEnabled = true;
        [Tooltip("敵が NavMesh の停止距離に達する前に解除できる距離")]
        [SerializeField, Min(0f)] private float _enemyDeactivationDistance = 5.5f;
        [Header("Light")]
        [SerializeField] private float _offsetPos;
        [SerializeField] private Transform _hitPointLightStart;
        [SerializeField] private Transform _hitPointLightEnd;

        public bool IsLaserEnabled => _isLaserEnabled;
        public Vector3 BeamStart => transform.position;
        public Vector3 BeamEnd => transform.position + transform.forward * _maxDistance;

        private const float EnemyReleaseDistanceOffset = 0.5f;

        private readonly ObjectFlagRegistry _deactivationRegistry = new();

        // エディタで壁までの距離を測るときの探索距離（int.MaxValue だと値が壊れるため有限値にする）
        private const float EditorProbeDistance = 1000f;


        private bool _isDeactivatedByEnemy;

        private void OnEnable()
        {
            AllyLaserPathGuard.Register(this);
            _deactivationRegistry.Reset();
            _isDeactivatedByEnemy = false;
            _isLaserEnabled = true;

            // エディタ上でしか更新されない LineRenderer の位置を、実行時にも _maxDistance に合わせる
            UpdateLaserVisual();

            SetLaserEnabled(true);
        }

        private void OnDisable()
        {
            if (_isDeactivatedByEnemy)
            {
                _deactivationRegistry.UnregisterFlag(this);
                _isDeactivatedByEnemy = false;
                _isLaserEnabled = !_deactivationRegistry.Flag;
            }

            foreach (var laser in _laserRenderer)
                laser.enabled = false;

            AllyLaserPathGuard.Unregister(this);
        }

        public override void RegisterDeactivation(object owner)
        {
            _deactivationRegistry.RegisterFlag(owner);
            SetLaserEnabled(!_deactivationRegistry.Flag);
        }

        public override void UnregisterDeactivation(object owner)
        {
            _deactivationRegistry.UnregisterFlag(owner);
            SetLaserEnabled(!_deactivationRegistry.Flag);
        }

        private void SetLaserEnabled(bool isEnabled)
        {
            _isLaserEnabled = isEnabled;
            if (!isActiveAndEnabled)
                return;

            foreach (var laser in _laserRenderer)
                laser.enabled = isEnabled;

            if (_hitPointLightStart != null)
                _hitPointLightStart.gameObject.SetActive(isEnabled);

            if (_hitPointLightEnd != null)
                _hitPointLightEnd.gameObject.SetActive(isEnabled);


        }

        private void Update()
        {
            UpdateEnemyDeactivation();

            if (!_isLaserEnabled)
                return;

            if (TryGetLaserHit(_maxDistance, out var hitInfo) &&
                hitInfo.transform.root.TryGetComponent(out IDamageable target))
            {
                target.Damage(_damageSource, int.MaxValue);
            }
        }

        private void UpdateEnemyDeactivation()
        {
            float distance = _enemyDeactivationDistance;
            if (_isDeactivatedByEnemy)
                distance += EnemyReleaseDistanceOffset;

            Vector3 start = transform.position;
            Vector3 end = start + transform.forward * _maxDistance;
            bool isEnemyNear = EnemyLaserProximity.IsEnemyNear(start, end, distance);
            if (isEnemyNear == _isDeactivatedByEnemy)
                return;

            _isDeactivatedByEnemy = isEnemyNear;
            if (isEnemyNear)
                RegisterDeactivation(this);
            else
                UnregisterDeactivation(this);
        }

        private bool TryGetLaserHit(float distance, out RaycastHit hitInfo)
        {
            var ray = new Ray(transform.position, transform.forward);

            if (Physics.Raycast(ray, out hitInfo, distance, _targetLayerMask))
            {
                return true;
            }

            hitInfo = default;
            return false;
        }

        private void OnDrawGizmosSelected()
        {
            // 実行中に _maxDistance を書き換えない
            if (Application.isPlaying)
                return;

            ClampLaserLength();
        }

        /// <summary>
        /// レーザーの先にある壁までの距離を測り、_maxDistance とラインの表示に反映する。
        /// 何にも当たらなかった場合は _maxDistance を変更しない。
        /// </summary>
        private void ClampLaserLength()
        {
            if (TryGetLaserHit(EditorProbeDistance, out var hitInfo) &&
                !Mathf.Approximately(_maxDistance, hitInfo.distance))
            {
                _maxDistance = hitInfo.distance;
#if UNITY_EDITOR
                // Gizmo 内でのフィールド変更はそのままだと保存されないため
                UnityEditor.EditorUtility.SetDirty(this);
#endif
            }

            UpdateLaserVisual();
        }

        private void UpdateLaserVisual()
        {
            if (_laserRenderer == null)
                return;

            Vector3 start = transform.position;
            Vector3 end = start + transform.forward * _maxDistance;

            foreach (var laser in _laserRenderer)
            {
                // LineRenderer がローカル座標設定の場合はローカルに変換する
                if (!laser.useWorldSpace)
                {
                    var rendererTransform = laser.transform;
                    start = rendererTransform.InverseTransformPoint(start);
                    end = rendererTransform.InverseTransformPoint(end);
                }

                laser.positionCount = 2;
                laser.SetPosition(0, start);
                laser.SetPosition(1, end);
            }
        }

        [ContextMenu("SetHitPointLightPos")]
        private void SetHitPointLightPos()
        {
            if (_hitPointLightEnd != null)
            {
#if UNITY_EDITOR
                UnityEditor.Undo.RecordObject(_hitPointLightEnd, "Set Hit Point Light Pos");
#endif
                // レーザーの原点からの距離で配置する
                _hitPointLightEnd.position = transform.position + transform.forward * (_maxDistance - _offsetPos);
            }

            if (_hitPointLightStart != null)
            {
#if UNITY_EDITOR
                UnityEditor.Undo.RecordObject(_hitPointLightStart, "Set Hit Point Light Pos");
#endif
                // レーザーの原点からの距離で配置する
                _hitPointLightStart.position = transform.position + transform.forward * _offsetPos;
            }
        }
    }
}
