using System;
using CoreKit.UI;
using CoreKit.UI.Selector;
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
        [SerializeField] private HoverChecker _hoverChecker;
        [SerializeField] private Button _button;
        [SerializeField] private Image _icon;
        [SerializeField] private TextMeshProUGUI _name;
        [SerializeField] private TextMeshProUGUI _command;
        [SerializeField] private Image _outline;

        private HealthControl _health;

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
            _outline.gameObject.SetActive(true);
        }

        public void OnDeselect()
        {
            _outline.gameObject.SetActive(false);
        }

        private void DisableSelection()
        {
            _button.interactable = false;
            OnUnavailable?.Invoke();
        }

        private void UpdateCommand(CommandSession session)
        {
            _command.text = session?.Name ?? string.Empty;
        }

        private void OnClicked()
        {
            if (_button.IsInteractable())
                OnClick?.Invoke(this);
        }

        private void OnHover()
        {
            if (!_outline.gameObject.activeSelf && InputService.UI.Click.Key && !InputService.UI.Click.Down)
                OnClicked();
        }
    }
}
