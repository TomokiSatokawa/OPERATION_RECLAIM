using System;
using System.Collections.Generic;
using CoreKit.UI;
using DG.Tweening;
using InGame.UI.Map;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InGame.UI.SquadCommand
{
    /// <summary>
    /// 指揮ウィンドウの選択状態に応じてコマンドと地図上の地点指定を受け付ける。
    /// </summary>
    public class CommandSelector : MonoBehaviour
    {
        private const float CommandPinZoomMultiplier = 0.1f;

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

        private CommandButtonView[] _buttons;
        private CanvasGroup _panelGroup;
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

            _panelGroup = _panel.GetComponent<CanvasGroup>();
            Canvas canvas = _rect.GetComponentInParent<Canvas>().rootCanvas;
            _uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            _buttons = new[]
            {
                new CommandButtonView(_moveButton),
                new CommandButtonView(_followButton),
                new CommandButtonView(_soundButton),
                new CommandButtonView(_retreatButton)
            };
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
            if (_buttons != null)
                RefreshButtons();
        }

        public bool TryGetMapViewport(Vector2 screenPoint, out Vector2 viewport)
        {
            viewport = default;
            if (_rect == null || _mapRect == null)
                return false;

            if (!RectTransformUtility.RectangleContainsScreenPoint(_rect, screenPoint, _uiCamera) ||
                !RectTransformUtility.ScreenPointToLocalPointInRectangle(_mapRect, screenPoint, _uiCamera, out Vector2 localPoint) ||
                !_mapRect.rect.Contains(localPoint))
                return false;

            viewport = Rect.PointToNormalized(_mapRect.rect, localPoint);
            return true;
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

        public void CancelPositionSelection()
        {
            if (_pendingButton == null)
                return;

            CancelPosition();
        }

        private void RefreshButtons()
        {
            bool visible = isActiveAndEnabled && _panel.IsActive;
            if (_panelGroup != null && _panelGroup.interactable != visible)
                _panelGroup.interactable = visible;

            bool available = CanSelect;
            foreach (CommandButtonView button in _buttons)
                button.Refresh(available, _pendingButton, visible);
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
            Vector2 screenPoint = InputService.UI.Point.Value;
            if (!InputService.UI.Click.Down || !_hoverChecker.IsHovering)
                return false;

            if (!TryGetMapViewport(screenPoint, out Vector2 viewport))
                return false;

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
                    PlayAppearAnimation = true,
                    ClampCenterOnly = true,
                    ZoomWeightMultiplier = CommandPinZoomMultiplier,
                    PinInfo = $"{string.Join(",", names)}-{commandName}"
                };
                MapPinBase pin = MapPinRegistry.RegisterPin(data, position);
                session.OnFinish += () => MapPinRegistry.TryUnregisterPin(pin);
            }

            OnSelect.Invoke(isMove ? typeof(AllyMovementState) : typeof(AllySoundState), session);
            OnPositionSelect?.Invoke();
        }
    }

    /// <summary>
    /// コマンドボタンの操作可否に合わせて色、案内文、強調演出を更新する。
    /// </summary>
    internal sealed class CommandButtonView
    {
        private const float Duration = 0.14f;
        private const float EmphasisScale = 1.06f;
        private const float PressScale = 0.91f;
        private const float ShakeDuration = 0.28f;
        private const float ShakeDistance = 10f;
        private const int ShakeVibrato = 20;
        private static readonly Color DisabledColor = new Color32(155, 166, 174, 195);
        private static readonly Color PromptColor = new Color32(255, 222, 120, 255);
        private static readonly Color ActiveColor = new Color32(255, 199, 31, 255);

        private readonly Button _button;
        private readonly HoverChecker _hover;
        private readonly TMP_Text _label;
        private readonly string _caption;
        private readonly Vector3 _baseScale;
        private Tween _scaleTween;
        private Tween _shakeTween;
        private float _targetScale = 1f;

        public CommandButtonView(Button button)
        {
            _button = button;
            _hover = button.gameObject.AddComponent<HoverChecker>();
            _label = button.GetComponentInChildren<TMP_Text>();
            _caption = _label != null ? _label.text : string.Empty;
            _baseScale = _label != null ? _label.transform.localScale : Vector3.one;
            ColorBlock colors = button.colors;
            colors.highlightedColor = ActiveColor;
            colors.pressedColor = PromptColor;
            colors.fadeDuration = Duration;
            button.colors = colors;
        }

        public void Refresh(bool available, Button pending, bool visible)
        {
            if (_button == null)
                return;

            bool hovered = visible && _hover.IsHovering;
            bool selected = pending == _button;
            if (!visible || available || selected)
                _shakeTween?.Kill(true);
            else if (hovered && InputService.UI.Click.Down)
                ShakeButton();

            _button.interactable = available;
            ColorBlock colors = _button.colors;
            Color tint = selected ? ActiveColor : DisabledColor;
            if (colors.disabledColor != tint)
            {
                colors.disabledColor = tint;
                _button.colors = colors;
            }

            if (_label == null)
                return;

            string caption = GetCaption(hovered, selected);
            if (_label.text != caption)
                _label.text = caption;

            bool pressed = available && hovered && InputService.UI.Click.Key;
            float scale = pressed ? PressScale : selected || hovered && available ? EmphasisScale : 1f;
            AnimateScale(scale);
        }

        private string GetCaption(bool hovered, bool selected)
        {
            if (selected)
                return hovered ? "右クリックで取消" : "地点を選択";

            return _caption;
        }

        private void ShakeButton()
        {
            // 連打時も元の位置から揺らす。
            _shakeTween?.Kill(true);
            var rect = (RectTransform)_button.transform;
            _shakeTween = rect.DOPunchAnchorPos(Vector2.right * ShakeDistance, ShakeDuration, ShakeVibrato)
                .SetUpdate(true).SetLink(_button.gameObject)
                .OnKill(() => _shakeTween = null);
        }

        private void AnimateScale(float scale)
        {
            if (Mathf.Approximately(_targetScale, scale))
                return;

            _targetScale = scale;
            _scaleTween?.Kill();
            _scaleTween = _label.transform.DOScale(_baseScale * scale, Duration)
                .SetEase(Ease.OutQuad).SetUpdate(true).SetLink(_button.gameObject);
        }
    }
}
