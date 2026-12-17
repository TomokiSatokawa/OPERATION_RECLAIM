using System;
using CoreKit.UI;
using InGame.UI.Map;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InGame.UI.SquadCommand
{
    public class CommandSelector : MonoBehaviour
    {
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

        public event Action<Type, CommandSession> OnSelect;

        private Action<Vector3> _onSelectPosition;

        private SelectState _state = SelectState.Idle;

        private void Start()
        {
            Canvas canvas = _rect.GetComponentInParent<Canvas>().rootCanvas;
            _uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        }

        private void Update()
        {
            if (_state != SelectState.Position)
                return;

            if (TryGetSelectPosition(out var position))
            {
                _onSelectPosition?.Invoke(position);
                _state = SelectState.Idle;
                _onSelectPosition = null;
                MousePointerControl.SetTexture(null);
                return;
            }
        }

        private bool TryGetSelectPosition(out Vector3 pos)
        {
            pos = Vector3.zero;

            //Map上がクリックされた
            if (InputService.UI.Click.Down && _hoverChecker.IsHovering)
            {
                var _hasSelectPoint = false;
                Vector2 screenPoint = Mouse.current.position.ReadValue();

                if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_rect, screenPoint, _uiCamera, out Vector2 localPoint))
                {
                    return false;
                }

                // Map画像内の座標をカメラのビューポート座標に変換する
                if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_mapRect, screenPoint, _uiCamera, out Vector2 mapLocalPoint))
                {
                    return false;
                }

                // クリックした瞬間にワールド座標を確定させる
                Vector2 viewport = Rect.PointToNormalized(_mapRect.rect, mapLocalPoint);
                Ray ray = _mapCamera.ViewportPointToRay(new Vector3(viewport.x, viewport.y, 0f));
                Plane plane = new Plane(Vector3.up, new Vector3(0f, _depth, 0f));

                _hasSelectPoint = plane.Raycast(ray, out float distance);
                if (_hasSelectPoint)
                {
                    pos = ray.GetPoint(distance);
                    return true;
                }
            }

            return false;
        }

        public void MoveCommand()
        {
            if (!TrySelectCommand())
                return;

            ChangeState(typeof(AllyMovementState));
        }

        public void FollowCommand()
        {
            if (!TrySelectCommand())
                return;

            OnSelectPosition(typeof(AllyFollowState), Vector3.zero);
        }

        public void SoundCommand()
        {
            if (!TrySelectCommand())
                return;

            ChangeState(typeof(AllySoundState));
        }

        public void OnRetreatCommand()
        {
            if (!TrySelectCommand())
                return;

            OnSelectPosition(typeof(AllyRetreatState),Vector3.zero);
        }

        private void OnSelectPosition(Type type, Vector3 pos)
        {
            var trackingData = MapPinRegistry.RegisterPin(_pinData, pos);
            var commandSession = new CommandSession(pos);
            commandSession.OnFinish += () => MapPinRegistry.TryUnregisterPin(trackingData);
            OnSelect?.Invoke(type, commandSession);
        }

        private void ChangeState(Type type)
        {
            _onSelectPosition = pos => OnSelectPosition(type, pos);

            MousePointerControl.SetTexture(_pinPointer, _pointerColor, new Vector2(_pinPointer.width / 2f, _pinPointer.height));
            _state = SelectState.Position;
        }

        private bool TrySelectCommand()
        {
            if (_state != SelectState.Idle)
                return false;

            if (_allySelector.GetCurrentSelectAlly().Count <= 0)
                return false;

            return true;
        }

        private enum SelectState
        {
            Idle, Position
        }
    }
}
