using CoreKit.Demo;
using InGame.Player.Rifle;
using PlayerInput;
using Unity.Cinemachine;
using UnityEngine;

namespace InGame.Player
{
    /// <summary>
    /// プレイヤーの視点操作と追従位置をCinemachineに反映する。
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private Transform _player;
        [SerializeField] private PlayerMovement _playerMovement;
        [SerializeField] private CinemachineCamera _cinemachineCamera;
        [SerializeField] private CinemachineOrbitalFollow _camera;
        [SerializeField] private CinemachineDeoccluder _deoccluder;
        [SerializeField] private RifleRotation _rifleRotation;
        [SerializeField] private AnimationCurve _fieldOfViewCurve;
        [SerializeField] private float _fieldOfViewSpeed;
        [SerializeField] private float _defaultFieldOfView;
        [SerializeField] private float _runFieldOfView;

        private SmoothValue _fieldOfViewValue;
        private CameraShoulderOffset _shoulderOffset;
        private float _currentRotation;

        private void Start()
        {
            _fieldOfViewValue = new(_defaultFieldOfView, _fieldOfViewSpeed, _fieldOfViewCurve);
            if (_deoccluder != null && _cinemachineCamera.Follow != null)
                _shoulderOffset = new CameraShoulderOffset(_cinemachineCamera.Follow.localPosition);
        }

        private void Update()
        {
            var verticalValue = _camera.VerticalAxis.Value;
            var range = _camera.VerticalAxis.Range;
            _rifleRotation.SetCameraValue(range.x, range.y, verticalValue);

            _currentRotation += InputManager.ConsumeMouseLookDeltaX() * InputManager.LookSensitivity;
            _currentRotation += InputManager.Look.x * Time.deltaTime;
            _player.transform.rotation = Quaternion.Euler(0, _currentRotation, 0);
            UpdateShoulderPosition();

            _fieldOfViewValue.Tick(GameTimer.DeltaTime);
            _fieldOfViewValue.SetTarget(_playerMovement.IsRun ? _runFieldOfView : _defaultFieldOfView);

            LensSettings lens = _cinemachineCamera.Lens;
            lens.FieldOfView = _fieldOfViewValue.Current;
            _cinemachineCamera.Lens = lens;
        }

        public void AddRotation(Vector3 amount)
        {
            _camera.VerticalAxis.Value += amount.x;
            _currentRotation += amount.y;
        }

        private void UpdateShoulderPosition()
        {
            Transform target = _cinemachineCamera.Follow;
            if (_shoulderOffset == null || target == null || _deoccluder == null)
                return;

            // Deoccluderの球が判定開始時点で壁に重ならないだけの余白を取る。
            float radius = _deoccluder.AvoidObstacles.CameraRadius;
            float clearance = _deoccluder.MinimumDistanceFromTarget + radius + radius;
            target.localPosition = _shoulderOffset.Resolve(
                _player.position, _player.rotation, clearance, _deoccluder.CollideAgainst);
        }
    }
}
