using System;
using System.Collections.Generic;
using CoreKit.UI;
using InGame.UI.Map;
using UnityEngine;
using UnityEngine.UI;

namespace InGame.UI.SquadCommand
{
    /// <summary>
    /// 指揮ウィンドウの選択状態に応じてコマンドと地図上の地点指定を受け付ける。
    /// </summary>
    public class CommandSelector : MonoBehaviour
    {
        [SerializeField] private PanelControl _panel;
        [SerializeField] private Button _moveButton;
        [SerializeField] private Button _followButton;
        [SerializeField] private Button _soundButton;
        [SerializeField] private Button _retreatButton;
        [SerializeField] private RectTransform _rect;
        [SerializeField] private RectTransform _mapRect;
        [SerializeField] private HoverChecker _hoverChecker;
        [SerializeField] private AllySelector _allySelector;
        [SerializeField] private Texture2D _pinPointer;
        [SerializeField] private Color _pointerColor;
        [SerializeField] private Camera _mapCamera;
        [SerializeField] private Camera _uiCamera;
        [SerializeField] private PinData _pinData;
        [SerializeField] private float _depth;

        [Header("ピン横に表示するコマンド名")]
        [SerializeField] private string _moveCommandName = "移動";
        [SerializeField] private string _followCommandName = "追従";
        [SerializeField] private string _soundCommandName = "音を出す";
        [SerializeField] private string _retreatCommandName = "撤退";

        private Button _pendingButton;

        private bool HasTarget => _panel.IsActive && _allySelector.HasSelection();
        private bool CanSelect => isActiveAndEnabled && HasTarget && _pendingButton == null;

        public event Action<Type, CommandSession> OnSelect;
        public event Action OnPositionSelect;

        private void Start()
        {
            if (_panel == null || _allySelector == null || _moveButton == null || _followButton == null ||
                _soundButton == null || _retreatButton == null || _rect == null || _mapRect == null ||
                _hoverChecker == null || _mapCamera == null)
            {
                Debug.LogError("[CommandSelector] 指揮パネル、味方一覧、ボタン、地図の参照を確認してください。", this);
                enabled = false;
                return;
            }

            Canvas canvas = _rect.GetComponentInParent<Canvas>().rootCanvas;
            _uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            RefreshButtons();
        }

        private void LateUpdate()
        {
            if (_pendingButton != null)
            {
                if (!HasTarget || InputService.UI.RightClick.Down)
                    CancelPosition();
                else if (TryGetSelectPosition(out Vector3 position))
                    ConfirmPosition(position);
            }

            RefreshButtons();
        }

        private void OnDisable()
        {
            CancelPosition();
        }

        public void MoveCommand()
        {
            BeginPosition(_moveButton);
        }

        public void FollowCommand()
        {
            if (CanSelect)
                OnSelect?.Invoke(typeof(AllyFollowState), new CommandSession(Vector3.one * float.MaxValue, _followCommandName));
        }

        public void SoundCommand()
        {
            BeginPosition(_soundButton);
        }

        public void OnRetreatCommand()
        {
            if (CanSelect)
                OnSelect?.Invoke(typeof(AllyRetreatState), new CommandSession(Vector3.one * float.MaxValue, _retreatCommandName));
        }

        private void RefreshButtons()
        {
            bool available = CanSelect;
            _moveButton.interactable = available;
            _followButton.interactable = available;
            _soundButton.interactable = available;
            _retreatButton.interactable = available;
        }

        private void BeginPosition(Button button)
        {
            if (!CanSelect)
                return;

            _pendingButton = button;
            if (_pinPointer != null && _pinPointer.isReadable)
                MousePointerControl.SetTexture(_pinPointer, _pointerColor, new Vector2(_pinPointer.width / 2f, _pinPointer.height));
        }

        private void CancelPosition()
        {
            if (_pendingButton == null)
                return;

            _pendingButton = null;
            MousePointerControl.SetTexture(null);
        }

        private bool TryGetSelectPosition(out Vector3 position)
        {
            position = default;
            if (!InputService.UI.Click.Down || !_hoverChecker.IsHovering)
                return false;

            Vector2 screenPoint = InputService.UI.Point.Value;
            if (!RectTransformUtility.RectangleContainsScreenPoint(_rect, screenPoint, _uiCamera) ||
                !RectTransformUtility.ScreenPointToLocalPointInRectangle(_mapRect, screenPoint, _uiCamera, out Vector2 localPoint) ||
                !_mapRect.rect.Contains(localPoint))
                return false;

            Vector2 viewport = Rect.PointToNormalized(_mapRect.rect, localPoint);
            Ray ray = _mapCamera.ViewportPointToRay(viewport);
            var plane = new Plane(Vector3.up, Vector3.up * _depth);
            if (!plane.Raycast(ray, out float distance))
                return false;

            position = ray.GetPoint(distance);
            return true;
        }

        private void ConfirmPosition(Vector3 position)
        {
            bool isMove = _pendingButton == _moveButton;
            CancelPosition();
            IReadOnlyList<Transform> allies = _allySelector.GetCurrentSelectAlly();
            if (allies.Count == 0 || OnSelect == null)
                return;

            string commandName = isMove ? _moveCommandName : _soundCommandName;
            var session = new CommandSession(position, commandName);
            if (_pinData == null)
                Debug.LogError("[CommandSelector] 指示ピンのPinDataが未設定です。", this);
            else
            {
                var names = new List<string>(allies.Count);
                foreach (Transform ally in allies)
                    names.Add(ally.name);

                var data = new PinData
                {
                    Image = _pinData.Image,
                    Color = _pinData.Color,
                    Size = _pinData.Size,
                    PinInfo = $"{string.Join(",", names)}-{commandName}"
                };
                MapPinBase pin = MapPinRegistry.RegisterPin(data, position);
                session.OnFinish += () => MapPinRegistry.TryUnregisterPin(pin);
            }

            OnSelect.Invoke(isMove ? typeof(AllyMovementState) : typeof(AllySoundState), session);
            OnPositionSelect?.Invoke();
        }
    }
}
