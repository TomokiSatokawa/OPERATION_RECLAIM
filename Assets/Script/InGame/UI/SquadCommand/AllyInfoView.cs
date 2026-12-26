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
        private const float HoverScale = 1.04f;
        private const float SelectedScale = 1.08f;
        private static readonly Color SelectionColor = new Color32(102, 240, 201, 255);

        [SerializeField] private HoverChecker _hoverChecker;
        [SerializeField] private Button _button;
        [SerializeField] private Image _icon;
        [SerializeField] private TextMeshProUGUI _name;
        [SerializeField] private TextMeshProUGUI _command;
        [SerializeField] private Image _outline;

        private HealthControl _health;
        private Vector3 _iconScale;
        private Tween _iconTween;
        private Tween _outlineTween;
        private bool _selected;

        public event Action<AllyInfoView> OnClick;
        public event Action OnUnavailable;

        private void Start()
        {
            _button.onClick.AddListener(OnClicked);
            _hoverChecker.OnEnter += OnHover;
            _hoverChecker.OnExit += RefreshIcon;
        }

        private void OnDestroy()
        {
            if (_health != null)
                _health.OnDie -= DisableSelection;
        }

        public void Initialize(BotStateMachine character)
        {
            _iconScale = _icon.rectTransform.localScale;
            _outline.color = SelectionColor;
            _outline.raycastTarget = false;
            _outline.gameObject.SetActive(false);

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
            _selected = true;
            _outlineTween?.Kill();
            _outline.gameObject.SetActive(true);
            _outline.color = Color.white;
            _outlineTween = _outline.DOColor(SelectionColor, TransitionTime)
                .SetUpdate(true).SetLink(gameObject);
            RefreshIcon();
        }

        public void OnDeselect()
        {
            if (!_selected)
                return;

            _selected = false;
            _outlineTween?.Kill();
            _outlineTween = _outline.DOFade(0f, TransitionTime)
                .SetUpdate(true).SetLink(gameObject)
                .OnComplete(() => _outline.gameObject.SetActive(false));
            RefreshIcon();
        }

        private void DisableSelection()
        {
            _button.interactable = false;
            OnUnavailable?.Invoke();
            _icon.color = Color.gray;
            _command.text = "選択不可";
            RefreshIcon();
        }

        private void RefreshIcon()
        {
            float scale = 1f;
            if (_button.interactable)
                scale = _selected ? SelectedScale : _hoverChecker.IsHovering ? HoverScale : 1f;

            _iconTween?.Kill();
            _iconTween = _icon.rectTransform.DOScale(_iconScale * scale, TransitionTime)
                .SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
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
            else
                RefreshIcon();
        }
    }
}
