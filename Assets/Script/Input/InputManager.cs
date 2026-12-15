using System;
using R3;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PlayerInput
{
    public class InputManager : MonoBehaviour
    {
        [SerializeField] private CinemachineInputAxisController _cinemachineAxis;
        public static Vector2 Move { get; private set; }
        public static Vector2 Look { get; private set; }
        public static float Dash { get; private set; }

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

        private void Awake()
        {
            Move = Vector2.zero;
            Look = Vector2.zero;
            Dash = 0f;
            _attack.Value = false;
            _interact.Value = false;
            _command.Value = false;

            _camera = _cinemachineAxis;
            _gameInput = new();

            SetAction(_gameInput.Player.Move, OnMove);
            SetAction(_gameInput.Player.Look, OnLook);
            SetAction(_gameInput.Player.Attack, OnAttack);
            SetAction(_gameInput.Player.Interact, OnInteract);
            SetAction(_gameInput.Player.Dash, OnDash);
            SetAction(_gameInput.Player.Reload, OnReload);
            SetAction(_gameInput.Common.Command, OnCommand);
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
            Look = context.ReadValue<Vector2>();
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
