using System;
using Common.Motion;
using InGame.Player;
using PlayerInput;
using UnityEngine;

public class PlayerMovement : MovementStateProvider
{
    [SerializeField] private Transform _camera;
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private AnimationPlayer _animationPlayer;
    [SerializeField] private LayerMask _groundMask;
    [SerializeField] private Vector3 _groundRayOffset;
    [SerializeField] private float _groundRayDistance;
    [SerializeField] private float _maxStepHeight = 0.35f;
    [SerializeField] private float _stepProbeExtraDistance = 0.1f;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _dashSpeed;
    [SerializeField] private float _gravityPower;
    public bool IgnoreInput;
    private Vector3 _velocity;
    private CapsuleCollider _capsuleCollider;
    private int _movementQueryMask;
    private bool _isCrouching = false;
    private readonly ForwardDoubleTapDash _doubleTapDash = new();
    public Vector2 MoveAmount { get; private set; }
    public bool IsRun { get; private set; }
    public event Action OnCrouched;

    private MovementState _movementState;

    private void Awake()
    {
        _capsuleCollider = GetComponentInChildren<CapsuleCollider>();
        _movementQueryMask = _groundMask & ~(1 << gameObject.layer);
    }

    private void Update()
    {
        if (IgnoreInput || !InputManager.IsMoveEnabled)
        {
            _doubleTapDash.Reset();
        }
        else
        {
            _doubleTapDash.Update(InputService.Player.Move.Value.y, Time.unscaledTimeAsDouble);
        }

        if (InputService.Player.Crouching.Down)
        {
            _isCrouching = !_isCrouching;
            _animationPlayer.SetCrouching(_isCrouching);
            if (_isCrouching)
                OnCrouched?.Invoke();
        }
    }

    private void OnDisable()
    {
        _doubleTapDash.Reset();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        Vector2 moveInput = InputManager.IsMoveEnabled ? InputService.Player.Move.Value : Vector2.zero;

        if (IgnoreInput)
            moveInput = Vector2.zero;

        float dashAmount = _doubleTapDash.IsDashing ? 1f : InputManager.Dash;

        //æi‚Ì“ü—Í‚ª‚È‚¢A‰¡Ž²‚ÌˆÚ“®‚ª‹­‚·‚¬‚éê‡‘–‚ç‚È‚¢
        if (moveInput.y < 1f || Mathf.Abs(moveInput.x) > 0.9f)
            dashAmount = 0f;

        float moveSpeed = dashAmount > 0f ? _dashSpeed : _moveSpeed;

        Vector3 cameraInput = GetCameraDirection(moveInput);

        var hit = GroundRayHit();
        if (hit.HasValue && cameraInput.sqrMagnitude > 0f && TryStepUp(cameraInput, hit.Value, out RaycastHit stepGroundHit))
        {
            hit = stepGroundHit;
        }

        Vector3 moveDirection = cameraInput;
        if (hit.HasValue && cameraInput.sqrMagnitude > 0f)
        {
            Vector3 slopeDirection = Vector3.ProjectOnPlane(cameraInput, hit.Value.normal);
            Vector3 slopeHorizontalDirection = Vector3.ProjectOnPlane(slopeDirection, Vector3.up);
            moveDirection = slopeHorizontalDirection.sqrMagnitude > 0.0001f
                ? slopeDirection * (cameraInput.magnitude / slopeHorizontalDirection.magnitude)
                : Vector3.zero;
        }

        Vector3 desiredVelocity = moveDirection * moveSpeed * GameTimer.TimeScale;
        if (!hit.HasValue)
        {
            desiredVelocity.y = _rigidbody.linearVelocity.y;
        }

        _velocity = desiredVelocity;

        MoveAmount = moveInput + Vector2.up * dashAmount;
        _rigidbody.linearVelocity = _velocity;

        IsRun = dashAmount > 0f;
    }

    private RaycastHit? GroundRayHit()
    {
        Ray ray = new Ray(_rigidbody.position + _groundRayOffset, Vector3.down);
        Debug.DrawRay(ray.origin, ray.direction * _groundRayDistance);

        if (Physics.Raycast(ray, out var hit, _groundRayDistance, _movementQueryMask, QueryTriggerInteraction.Ignore))
        {
            return hit;
        }

        return null;
    }

    private bool TryStepUp(Vector3 movementInput, RaycastHit groundHit, out RaycastHit stepGroundHit)
    {
        stepGroundHit = default;

        Vector3 stepDirection = Vector3.ProjectOnPlane(movementInput, Vector3.up);
        if (stepDirection.sqrMagnitude < 0.0001f)
        {
            return false;
        }

        stepDirection.Normalize();
        if (_capsuleCollider != null && _capsuleCollider.bounds.min.y - groundHit.point.y > 0.1f)
        {
            return false;
        }

        float probeDistance = GetCapsuleRadius() + _stepProbeExtraDistance;
        Vector3 obstacleRayOrigin = groundHit.point + Vector3.up * 0.05f;
        if (!Physics.Raycast(obstacleRayOrigin, stepDirection, out RaycastHit obstacleHit, probeDistance, _movementQueryMask, QueryTriggerInteraction.Ignore))
        {
            return false;
        }

        if (obstacleHit.normal.y > 0.2f)
        {
            return false;
        }

        Vector3 topRayOrigin = obstacleHit.point + stepDirection * 0.03f + Vector3.up * (_maxStepHeight + 0.05f);
        if (!Physics.Raycast(topRayOrigin, Vector3.down, out stepGroundHit, _maxStepHeight + 0.1f, _movementQueryMask, QueryTriggerInteraction.Ignore))
        {
            return false;
        }

        float stepRise = stepGroundHit.point.y - groundHit.point.y;
        if (stepRise < 0.02f || stepRise > _maxStepHeight)
        {
            return false;
        }

        Vector3 stepOffset = Vector3.up * stepRise;
        if (!HasStepClearance(stepOffset))
        {
            return false;
        }

        _rigidbody.position += stepOffset;
        return true;
    }

    private float GetCapsuleRadius()
    {
        if (_capsuleCollider == null)
        {
            return 0.27f;
        }

        Vector3 scale = _capsuleCollider.transform.lossyScale;
        float radiusScale = _capsuleCollider.direction == 0
            ? Mathf.Max(Mathf.Abs(scale.y), Mathf.Abs(scale.z))
            : _capsuleCollider.direction == 1
                ? Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z))
                : Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y));
        return _capsuleCollider.radius * radiusScale;
    }

    private bool HasStepClearance(Vector3 bodyOffset)
    {
        if (_capsuleCollider == null)
        {
            return true;
        }

        Transform capsuleTransform = _capsuleCollider.transform;
        Vector3 scale = capsuleTransform.lossyScale;
        Vector3 localAxis = _capsuleCollider.direction == 0
            ? Vector3.right
            : _capsuleCollider.direction == 1
                ? Vector3.up
                : Vector3.forward;
        Vector3 axis = capsuleTransform.TransformDirection(localAxis).normalized;
        float radius = GetCapsuleRadius();
        float axisScale = _capsuleCollider.direction == 0
            ? Mathf.Abs(scale.x)
            : _capsuleCollider.direction == 1
                ? Mathf.Abs(scale.y)
                : Mathf.Abs(scale.z);
        float height = Mathf.Max(_capsuleCollider.height * axisScale, radius * 2f);
        Vector3 center = capsuleTransform.TransformPoint(_capsuleCollider.center) + bodyOffset + Vector3.up * 0.02f;
        float halfSegment = height * 0.5f - radius;

        return !Physics.CheckCapsule(
            center - axis * halfSegment,
            center + axis * halfSegment,
            radius,
            _movementQueryMask,
            QueryTriggerInteraction.Ignore);
    }

    private Vector3 GetCameraDirection(Vector2 input)
    {
        Vector3 forward = _camera.forward;
        Vector3 right = _camera.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        return (forward * input.y) + (right * input.x);
    }

    public override MovementState GetState()
    {
        if (MoveAmount.magnitude <= 0.01f)
        {
            return MovementState.Idle;
        }

        if (_isCrouching)
        {
            if (IsRun)
                return MovementState.CrouchRun;
            else
                return MovementState.CrouchWalk;
        }

        if (IsRun)
            return MovementState.Run;

        return MovementState.Walk;
    }
}
