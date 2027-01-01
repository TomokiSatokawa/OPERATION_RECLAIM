using System;
using System.Collections.Generic;
using CoreKit.UI;
using InGame.Ally;
using InGame.Bot.StateMachine;
using InGame.UI.SquadCommand;
using UnityEngine;

namespace InGame.Player
{
    /// <summary>
    /// プレイヤーから味方への指示入力とコマンドの割り当てを管理する。
    /// </summary>
    public class AllyCommandController : MonoBehaviour
    {
        [SerializeField] private BotStateMachine[] _state;
        [SerializeField] private PanelControl _commandSelectPanel;
        [SerializeField] private CommandSelector _commandSelector;
        [SerializeField] private AllySelector _allySelector;

        private readonly Dictionary<Transform, BotStateMachine> _stateMap = new();
        private readonly List<CommandSession> _activeCommand = new();

        private void Awake()
        {
            if (_state != null)
            {
                foreach (BotStateMachine state in _state)
                {
                    if (state != null)
                        _stateMap[state.transform] = state;
                }
            }

            _commandSelector.OnSelect += OnSelectCommand;
        }

        private void Update()
        {
            bool toggleRequested = InputService.Player.Interact.Down;

            if (toggleRequested)
                ToggleCommandPanel();
        }

        private void ToggleCommandPanel()
        {
            if (_commandSelectPanel.IsActive)
            {
                _commandSelector.CancelPositionSelection();
                PlayerManager.Instance.SetPlayerStatus(PlayerManager.PlayerStatus.Normal);
                MousePointerControl.Locked();
                _commandSelectPanel.OnHidden();
                GameTimer.TimeScale = 1f;
                return;
            }

            MousePointerControl.Free();
            PlayerManager.Instance.SetPlayerStatus(
                PlayerManager.PlayerStatus.UIOperation | PlayerManager.PlayerStatus.Interact);
            _commandSelectPanel.OnActive();
            GameTimer.TimeScale = 0.2f;
        }

        private void OnSelectCommand(Type commandType, CommandSession command)
        {
            var targetStates = new List<BotStateMachine>();
            IReadOnlyList<Transform> allies = _allySelector.GetCurrentSelectAlly();
            if (allies.Count == 0)
            {
                command.Cancel();
                return;
            }

            foreach (Transform ally in allies)
            {
                if (!_stateMap.TryGetValue(ally, out BotStateMachine state) || state == null)
                {
                    if (!ally.TryGetComponent(out state))
                        continue;

                    _stateMap[ally] = state;
                }

                // 味方の実行中コマンドを新しい指示へ引き継ぐ。
                for (int i = _activeCommand.Count - 1; i >= 0; i--)
                    _activeCommand[i].RemoveAlly(ally);

                state.RequestChangeState(commandType, command);
                command.AddAlly(ally);
                targetStates.Add(state);
            }

            if (targetStates.Count == 0)
            {
                command.Cancel();
                return;
            }

            _activeCommand.Add(command);
            _allySelector.Clear();
            command.OnFinish += () =>
            {
                // 別の指示へ移った味方の状態を、古いコマンドで上書きしない。
                foreach (BotStateMachine state in targetStates)
                {
                    if (state == null)
                        continue;

                    CommandSession current = state.CurrentCommand.CurrentValue;
                    if (current != null && current != command)
                        continue;

                    state.RequestChangeState(typeof(AllyIdleState));
                }

                _activeCommand.Remove(command);
            };
        }
    }
}
