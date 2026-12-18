using InGame.Common;
using UnityEngine;
using UnityEngine.AI;

namespace InGame.Stage
{
    /// <summary>
    /// 接触した対象にダメージを与えるセキュリティレーザー。
    /// </summary>
    public class SecurityLaser : MonoBehaviour
    {
        [SerializeField] private CharacterContext _damageSource;
        [SerializeField] private LineRenderer[] _laserRenderer;
        [SerializeField] private float _maxDistance;
        [SerializeField] private LayerMask _targetLayerMask;
        [SerializeField] private bool _isLaserEnabled = true;
        [Header("Light")]
        [SerializeField] private float _offsetPos;
        [SerializeField] private Transform _hitPointLightStart;
        [SerializeField] private Transform _hitPointLightEnd;

        public bool IsLaserEnabled => _isLaserEnabled;

        private const float NavMeshBlockerWidth = 1.25f;
        private const float NavMeshBlockerHeight = 3f;
        private const float NavMeshSampleDistance = 3f;

        // エディタで壁までの距離を測るときの探索距離（int.MaxValue だと値が壊れるため有限値にする）
        private const float EditorProbeDistance = 1000f;

        private GameObject _navMeshBlocker;

        private void OnEnable()
        {
            // エディタ上でしか更新されない LineRenderer の位置を、実行時にも _maxDistance に合わせる
            UpdateLaserVisual();

            foreach (var laser in _laserRenderer) 
                laser.enabled = _isLaserEnabled;

            if (_isLaserEnabled)
                CreateNavigationBlocker();
        }

        private void OnDisable()
        {
            foreach (var laser in _laserRenderer)
                laser.enabled = false;

            RemoveNavigationBlocker();
        }

        public void SetLaserEnabled(bool isEnabled)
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

            if (isEnabled)
                CreateNavigationBlocker();
            else
                RemoveNavigationBlocker();
        }

        private void RemoveNavigationBlocker()
        {
            if (_navMeshBlocker == null)
                return;

            Destroy(_navMeshBlocker);
            _navMeshBlocker = null;
        }

        private void CreateNavigationBlocker()
        {
            if (_navMeshBlocker != null || !isActiveAndEnabled || !_isLaserEnabled)
                return;
            Vector3 origin = transform.position;
            Vector3 endpoint = origin + transform.forward * _maxDistance;
            Vector3 horizontalDirection = Vector3.ProjectOnPlane(endpoint - origin, Vector3.up);
            float horizontalLength = horizontalDirection.magnitude;
            Vector3 center = (origin + endpoint) * 0.5f;

            if (NavMesh.SamplePosition(center, out var floor, NavMeshSampleDistance, NavMesh.AllAreas))
                center.y = floor.position.y + NavMeshBlockerHeight * 0.5f;

            if (horizontalLength <= Mathf.Epsilon)
            {
                horizontalDirection = Vector3.forward;
                horizontalLength = 0f;
            }
            else
            {
                horizontalDirection /= horizontalLength;
            }

            _navMeshBlocker = new GameObject($"{name} NavMesh Blocker");
            _navMeshBlocker.transform.SetPositionAndRotation(center, Quaternion.LookRotation(horizontalDirection, Vector3.up));
            var obstacle = _navMeshBlocker.AddComponent<NavMeshObstacle>();
            obstacle.shape = NavMeshObstacleShape.Box;
            obstacle.size = new Vector3(NavMeshBlockerWidth, NavMeshBlockerHeight, horizontalLength + NavMeshBlockerWidth);
            obstacle.carving = true;
            obstacle.carveOnlyStationary = false;
        }

        private void Update()
        {
            if (!_isLaserEnabled)
                return;

            if (TryGetLaserHit(_maxDistance, out var hitInfo) &&
                hitInfo.transform.root.TryGetComponent(out IDamageable target))
            {
                target.Damage(_damageSource, int.MaxValue);
            }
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