using Common;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace InGame.Player.Rifle
{
    /// <summary>
    /// カメラの上下角度に合わせてライフルの向きを調整するクラス
    /// </summary>
    [DefaultExecutionOrder(1500)]
    [RequireComponent(typeof(RigTransform))]
    public class RifleRotation : MonoBehaviour
    {
        [SerializeField] private Transform _riflePivot;
        [SerializeField] private Vector3 _rotationOffset;
        [SerializeField] private Vector3 _rotationRangeMin;
        [SerializeField] private Vector3 _rotationRangeMax;
        [SerializeField] private FloatRange _rotationRange;
        [SerializeField] private RifleEquipper _rifleEquipper;
        [SerializeField] private RifleShooter _shooter;
        [SerializeField] private CinemachineOrbitalFollow _camera;

        [Header("銃口の照準追従")]
        [SerializeField] private bool _muzzleTrackingEnabled = true;
        [SerializeField, Min(0f), Tooltip("銃のピボットから照準点までがこの距離(m)以下なら、銃口の照準補正を停止します。")]
        private float _minimumTrackingDistance = 1.5f;
        [SerializeField, Min(0.01f), Tooltip("補正停止距離から、銃口の照準補正を完全に有効にするまでの距離(m)です。")]
        private float _trackingBlendDistance = 0.75f;
        [SerializeField, Range(0f, 180f), Tooltip("通常の構えからこの角度(度)を超える補正が必要なら、照準補正を停止します。")]
        private float _maximumTrackingAngle = 180f;

        private float _cameraValue = 0.5f;
        private Quaternion _aimLocalRotation;

        private void Update()
        {
            var rotation = new Vector3(
                Mathf.LerpAngle(_rotationRangeMax.x, _rotationRangeMin.x, _cameraValue),
                Mathf.LerpAngle(_rotationRangeMax.y, _rotationRangeMin.y, _cameraValue),
                Mathf.LerpAngle(_rotationRangeMax.z, _rotationRangeMin.z, _cameraValue)
            );

            _riflePivot.transform.localRotation =
                Quaternion.Euler(rotation) * Quaternion.Euler(_rotationOffset);

            AlignMuzzleToTarget();
            _aimLocalRotation = _riflePivot.localRotation;
        }

        private void LateUpdate()
        {
            // Animatorの通常評価による姿勢リセット後、手動Rig評価の直前に照準姿勢を戻す。
            _riflePivot.localRotation = _aimLocalRotation;
        }

        public void SetCameraValue(float min, float max, float value)
        {
            _cameraValue = Mathf.InverseLerp(min, max, value);
        }

        /// <summary>Set the same vertical aim input used by the player camera.</summary>
        public void SetAimAngle(float angle)
        {
            SetCameraValue(_rotationRange.Min, _rotationRange.Max, angle);
        }

        private void AlignMuzzleToTarget()
        {
            if (!_muzzleTrackingEnabled || _rifleEquipper == null || _shooter == null
                || _rifleEquipper.CurrentRifle == null
                || _rifleEquipper.CurrentRifle.ShotPosition == null)
                return;

            Vector3 target = _shooter.GetAimPosition();
            Transform muzzle = _rifleEquipper.CurrentRifle.ShotPosition;
            _riflePivot.rotation = MuzzleAimRotation.Calculate(
                _riflePivot.position, _riflePivot.rotation, muzzle.position, muzzle.up, target,
                _minimumTrackingDistance, _maximumTrackingAngle, _trackingBlendDistance);
        }
    }
}
