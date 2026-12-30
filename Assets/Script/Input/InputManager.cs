using System;
using R3;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PlayerInput
{
    /// <summary>
    /// ゲーム入力を受け取り、各機能へ入力値を提供するクラス
    /// </summary>
    public class InputManager : MonoBehaviour
    {



        private const string VerticalLookControllerName = "Look Orbit Y";

        [SerializeField] private CinemachineInputAxisController _cinemachineAxis;
        [SerializeField] private CinemachineOrbitalFollow _verticalCamera;
        [SerializeField, Min(0f), Tooltip("マウス1ピクセルあたりの縦横共通の視点回転角度")]
        private float _lookSensitivity = 0.1f;
        public static Vector2 Move { get; private set; }
        public static Vector2 Look { get; private set; }
        public static float Dash { get; private set; }
        public static bool IsMoveEnabled { get; private set; } = true;
        public static float LookSensitivity { get; private set; }

        private static ReactiveProperty<bool> _attack = new();
        private static ReactiveProperty<bool> _interact = new();
        private static ReactiveProperty<bool> _command = new();
        private static Subject<Unit> _reload = new();
        private static Subject<Unit> _inventory = new();
        private static Subject<Unit> _nextTab = new();
        private static Subject<Unit> _previousTab = new();

        public static ReadOnlyReactiveProperty<bool> Attack => _attack;
        public static ReadOnlyReactiveProperty<bool> Interact => _interact;
        public static ReadOnlyReactiveProperty <bool> Command => _command;
        public static Observable<Unit> Reload => _reload;
        public static Observable<Unit> Inventory => _inventory;
        public static Observable<Unit> NextTab => _nextTab;
        public static Observable<Unit> PreviousTab => _previousTab;

        private static @InputSystem_Actions _gameInput;
        private static CinemachineInputAxisController _camera;
        private static float _mouseLookDeltaX;

        private void Awake()
        {
            IsMoveEnabled = true;
            Move = Vector2.zero;
            Look = Vector2.zero;
            _mouseLookDeltaX = 0f;
            Dash = 0f;
            LookSensitivity = _lookSensitivity;
            _attack.Value = false;
            _interact.Value = false;
            _command.Value = false;

            _camera = _cinemachineAxis;
            if (_cinemachineAxis != null)
            {
                _cinemachineAxis.ReadControlValueOverride = ReadCinemachineLookInput;
            }
            else
            {
                Debug.LogError("[Input] CinemachineInputAxisControllerが設定されていません");
            }

            if (_verticalCamera == null)
            {
                Debug.LogError("[Input] CinemachineOrbitalFollowが設定されていません");
            }

            _gameInput = new();

            SetAction(_gameInput.Player.Move, OnMove);
            SetAction(_gameInput.Player.Look, OnLook);
            SetAction(_gameInput.Player.Attack, OnAttack);
            SetAction(_gameInput.Player.Interact, OnInteract);
            SetAction(_gameInput.Player.Dash, OnDash);
            SetAction(_gameInput.Player.Reload, OnReload);
            SetAction(_gameInput.Common.Command, OnCommand);
        }

        private float ReadCinemachineLookInput(
            InputAction action,
            IInputAxisOwner.AxisDescriptor.Hints hint,
            UnityEngine.Object context,
            CinemachineInputAxisController.Reader.ControlValueReader defaultReader)
        {
            float inputValue = defaultReader(action, hint, context, null);

            if (action.id != _gameInput.Player.Look.id)
            {
                return inputValue;
            }

            if (action.activeControl?.device is Pointer
                && hint == IInputAxisOwner.AxisDescriptor.Hints.Y)
            {
                float deltaTime = Time.deltaTime;
                var verticalController = _cinemachineAxis.GetController(VerticalLookControllerName);
                if (deltaTime <= 0f
                    || _verticalCamera == null
                    || verticalController == null
                    || verticalController.Input == null
                    || Mathf.Approximately(verticalController.Input.Gain, 0f))
                {
                    return 0f;
                }

                float axisDelta = CalculateVerticalMouseAxisDelta(inputValue, verticalController.Input.Gain);
                return axisDelta / (deltaTime * verticalController.Input.Gain);
            }

            return inputValue;
        }

        private float CalculateVerticalMouseAxisDelta(float mouseDelta, float inputGain)
        {
            return VerticalLookSensitivity.CalculateAxisDelta(
                mouseDelta, inputGain, _verticalCamera.VerticalAxis.Range,
                _verticalCamera.VerticalAxis.Value, LookSensitivity);
        }
        private void SetAction(InputAction action, Action<InputAction.CallbackContext> callback)
        {
            action.performed += callback;
            action.canceled += callback;
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            Move = context.ReadValue<Vector2>();
        }

        public void OnLook(InputAction.CallbackContext context)
        {
            Vector2 lookValue = context.ReadValue<Vector2>();
            if (context.control?.device is Pointer)
            {
                _mouseLookDeltaX += lookValue.x;
                Look = Vector2.zero;
                return;
            }

            Look = lookValue;
        }

        /// <summary>蓄積したマウス横移動量を取得して消費する</summary>
        public static float ConsumeMouseLookDeltaX()
        {
            float mouseLookDeltaX = _mouseLookDeltaX;
            _mouseLookDeltaX = 0f;
            return mouseLookDeltaX;
        }

        public void OnDash(InputAction.CallbackContext context)
        {
            Dash = context.ReadValue<float>();
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            _attack.Value = context.ReadValueAsButton();
        }

        public void OnInteract(InputAction.CallbackContext context)
        {
            _interact.Value = context.ReadValueAsButton();
        }

        public void OnCommand(InputAction.CallbackContext context)
        {
            _command.Value = context.ReadValueAsButton();
        }

        public void OnReload(InputAction.CallbackContext context)
        {
            if (context.ReadValueAsButton())
                _reload.OnNext(Unit.Default);
        }

        public void OnNextTab(InputAction.CallbackContext context)
        {
            if (context.ReadValueAsButton())
                _nextTab.OnNext(Unit.Default);
        }

        public void OnPreviousTab(InputAction.CallbackContext context)
        {
            if (context.ReadValueAsButton())
                _previousTab.OnNext(Unit.Default);
        }
        public void OnInventory(InputAction.CallbackContext context)
        {
            if (context.ReadValueAsButton())
                _inventory.OnNext(Unit.Default);
        }

        public static void SetMoveEnabled(bool enabled)
        {
            IsMoveEnabled = enabled;
            SetEnabled(_gameInput.Player.Move,enabled);
            SetEnabled(_gameInput.Player.Dash,enabled);
            SetEnabled(_gameInput.Player.Jump,enabled);
        }

        public static void SetLookEnabled(bool enabled)
        {
            SetEnabled(_gameInput.Player.Look, enabled);
            _camera.enabled = enabled;
        }

        public static void SetActionEnabled(bool enabled)
        {
            SetEnabled(_gameInput.Player.Attack, enabled);
            SetEnabled(_gameInput.Player.Reload, enabled);
        }

        public static void SetInteractEnabled(bool enabled)
        {
            SetEnabled(_gameInput.Player.Interact, enabled);
        }

        public static void SetUIEnabled(bool enabled)
        {

        }

        private static void SetEnabled(InputAction action, bool enabled)
        {
            if (enabled)
                action.Enable();
            else
                action.Disable();
        }

        private void OnEnable()
        {
            _gameInput.Player.Enable();
            _gameInput.UI.Enable();
            _gameInput.Common.Enable();
        }

        private void OnDisable()
        {
            _gameInput.Player.Disable();
            _gameInput.UI.Disable();
            _gameInput.Common.Disable();
        }
    }
}
