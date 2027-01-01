using System;
using CoreKit.UI;
using CoreKit.UI.Selector;
using DG.Tweening;
using InGame.Bot.StateMachine;
using InGame.Common;
using R3;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InGame.UI.SquadCommand
{
    /// <summary>
    /// 味方の情報と選択状態を表示し、クリックとドラッグ選択を通知する。
    /// </summary>
    public class AllyInfoView : MonoBehaviour, ISelectable<AllyInfoView>
    {
        private const float TransitionTime = 0.16f;
        private const float HoverTransitionTime = 0.06f;
        private const float HoverScale = 1.2f;
        private const float SelectedScale = 1.08f;
        private const string NoCommand = "指示なし";
        private static readonly Color SelectionColor = new Color32(255, 199, 31, 255);
        private static readonly Color DisabledColor = new Color32(101, 113, 126, 255);
        private static readonly Color IdleFill = new Color32(28, 35, 45, 255);
        private static readonly Color CommandFill = new Color32(64, 205, 193, 255);
        private static readonly Color IdleHover = new Color32(53, 66, 82, 255);
        private static readonly Color CommandHover = new Color32(109, 237, 218, 255);
        private static readonly Color CommandText = new Color32(12, 36, 40, 255);
        private static readonly Color IdleText = new Color32(169, 183, 199, 255);

        [SerializeField] private HoverChecker _hoverChecker;
        [SerializeField] private Button _button;
        [SerializeField] private Graphic _icon;
        [SerializeField] private TextMeshProUGUI _name;
        [SerializeField] private TextMeshProUGUI _command;
        [SerializeField] private Image _background;
        [SerializeField] private RectTransform _selectionBar;
        [SerializeField] private Image _cardFill;

        private HealthControl _health;
        private Color _normalColor;
        private Tween _selectionTween;
        private Tween _iconTween;
        private Vector3 _iconScale = Vector3.one;
        private bool _selected;
        private bool _hasCommand;
        private Tween _fillTween;

        public event Action<AllyInfoView> OnClick;
        public event Action OnUnavailable;

        private void OnEnable()
        {
            if (_hoverChecker == null)
                return;

            _hoverChecker.OnEnter += OnHoverEnter;
            _hoverChecker.OnExit += RefreshIcon;
            _hoverChecker.OnExit += RefreshFill;
        }

        private void Start()
        {
            _button.onClick.AddListener(OnClicked);
            RefreshVisuals();
        }

        private void OnDisable()
        {
            if (_hoverChecker != null)
            {
                _hoverChecker.OnEnter -= OnHoverEnter;
                _hoverChecker.OnExit -= RefreshIcon;
                _hoverChecker.OnExit -= RefreshFill;
            }

            _selectionTween?.Kill();
            _iconTween?.Kill();
            _fillTween?.Kill();
            if (_icon != null)
                _icon.rectTransform.localScale = _iconScale;
        }

        private void OnDestroy()
        {
            _button.onClick.RemoveListener(OnClicked);
            if (_health != null)
                _health.OnDie -= DisableSelection;
        }

        public void Initialize(BotStateMachine character)
        {
            _normalColor = _background.color;
            _iconScale = _icon.rectTransform.localScale;
            _button.transition = Selectable.Transition.None;
            Navigation navigation = _button.navigation;
            navigation.mode = Navigation.Mode.None;
            _button.navigation = navigation;
            Vector3 selectionBarScale = _selectionBar.localScale;
            selectionBarScale.y = 0f;
            _selectionBar.localScale = selectionBarScale;

            if (character == null || character.CharacterContext == null)
            {
                Debug.LogError($"[AllySelector] 味方の参照が不正です: {character}", this);
                DisableSelection();
                return;
            }

            _name.text = character.CharacterContext.Name;
            _health = character.CharacterContext.HealthControl;
            if (_health != null)
                _health.OnDie += DisableSelection;

            if (!AllySelector.CanSelect(character))
                DisableSelection();

            character.CurrentCommand.Subscribe(UpdateCommand).RegisterTo(destroyCancellationToken);
            RefreshVisuals();
            RefreshFill();
        }

        public void OnSelect()
        {
            SetSelected(true);
        }

        public void OnDeselect()
        {
            SetSelected(false);
        }

        private void SetSelected(bool selected)
        {
            if (_selected == selected)
                return;

            _selected = selected;
            RefreshVisuals();
            RefreshIcon();
        }

        private void DisableSelection()
        {
            _button.interactable = false;
            OnUnavailable?.Invoke();
            _icon.color = Color.gray;
            _command.text = "選択不可";
            RefreshVisuals();
            RefreshFill();
            RefreshIcon();
        }

        private void UpdateCommand(CommandSession session)
        {
            _hasCommand = session != null;
            RefreshFill();
            if (_button.interactable)
                _command.text = _hasCommand ? $"指示中  {session.Name}" : NoCommand;
        }

        private void OnClicked()
        {
            if (_button.IsInteractable())
                OnClick?.Invoke(this);
        }

        private void OnHoverEnter()
        {
            RefreshFill();
            if (!_selected && InputService.UI.Click.Key && !InputService.UI.Click.Down)
                OnClicked();
            else
                RefreshIcon();
        }

        private void RefreshFill()
        {
            if (_cardFill == null)
                return;

            bool enabled = _button.interactable;
            _name.color = enabled && _hasCommand ? CommandText : Color.white;
            _command.color = enabled && _hasCommand ? CommandText : IdleText;
            _icon.color = !enabled ? Color.gray : _hasCommand ? CommandText : Color.white;
            bool hovered = _hoverChecker != null && _hoverChecker.IsHovering;
            Color color = !_button.interactable ? DisabledColor : _hasCommand
                ? hovered ? CommandHover : CommandFill
                : hovered ? IdleHover : IdleFill;
            _fillTween?.Kill();
            _fillTween = _cardFill.DOColor(color, HoverTransitionTime)
                .SetUpdate(true).SetLink(gameObject);
        }

        private void RefreshIcon()
        {
            if (_icon == null || _button == null)
                return;

            float scale = 1f;
            if (_button.interactable)
            {
                bool hovered = _hoverChecker != null && _hoverChecker.IsHovering;
                scale = hovered ? HoverScale : _selected ? SelectedScale : 1f;
            }

            _iconTween?.Kill();
            _iconTween = _icon.rectTransform.DOScale(_iconScale * scale, HoverTransitionTime)
                .SetEase(Ease.OutCubic).SetUpdate(true).SetLink(gameObject);
        }

        private void RefreshVisuals()
        {
            if (_background == null || _selectionBar == null)
                return;

            Color color = !_button.interactable
                ? DisabledColor
                : _selected ? SelectionColor : _normalColor;
            _selectionTween?.Kill();
            _selectionTween = DOTween.Sequence()
                .Append(_background.DOColor(color, TransitionTime))
                .Join(_selectionBar.DOScaleY(_selected && _button.interactable ? 1f : 0f, TransitionTime)
                    .SetEase(Ease.OutCubic))
                .SetUpdate(true).SetLink(gameObject);
        }
    }
}
