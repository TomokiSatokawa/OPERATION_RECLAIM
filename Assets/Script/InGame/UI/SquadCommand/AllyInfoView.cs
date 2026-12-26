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
        private static readonly Color SelectionColor = new Color32(17, 96, 87, 255);

        [SerializeField] private HoverChecker _hoverChecker;
        [SerializeField] private Button _button;
        [SerializeField] private Image _icon;
        [SerializeField] private TextMeshProUGUI _name;
        [SerializeField] private TextMeshProUGUI _command;
        [SerializeField] private Image _background;
        [SerializeField] private RectTransform _selectionBar;

        private HealthControl _health;
        private Color _normalColor;
        private Tween _selectionTween;
        private bool _selected;

        public event Action<AllyInfoView> OnClick;
        public event Action OnUnavailable;

        private void Start()
        {
            _button.onClick.AddListener(OnClicked);
            _hoverChecker.OnEnter += OnHover;
        }

        private void OnDestroy()
        {
            if (_health != null)
                _health.OnDie -= DisableSelection;
        }

        public void Initialize(BotStateMachine character)
        {
            _normalColor = _background.color;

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
            _selectionTween?.Kill();
            Color color = selected ? SelectionColor : _normalColor;
            _selectionTween = DOTween.Sequence()
                .Append(_background.DOColor(color, TransitionTime))
                .Join(_selectionBar.DOScaleY(selected ? 1f : 0f, TransitionTime).SetEase(Ease.OutCubic))
                .SetUpdate(true).SetLink(gameObject);
        }

        private void DisableSelection()
        {
            _button.interactable = false;
            OnUnavailable?.Invoke();
            _icon.color = Color.gray;
            _command.text = "選択不可";
        }

        private void UpdateCommand(CommandSession session)
        {
            if (_button.interactable)
                _command.text = session?.Name ?? string.Empty;
        }

        private void OnClicked()
        {
            if (_button.IsInteractable())
                OnClick?.Invoke(this);
        }

        private void OnHover()
        {
            if (!_selected && InputService.UI.Click.Key && !InputService.UI.Click.Down)
                OnClicked();
        }
    }
}
