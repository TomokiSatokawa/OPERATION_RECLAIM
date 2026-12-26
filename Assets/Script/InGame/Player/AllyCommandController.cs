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
    /// プレイヤーから味方Botへのコマンド指示(UI表示切替、コマンド割り当て、終了時の復帰)を管理する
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
            foreach (var state in _state)
            {
                if (state == null)
                    continue;

                _stateMap[state.transform] = state;
            }

            _commandSelector.OnSelect += OnSelectCommand;
        }

        private void Update()
        {
            if (InputService.Player.Interact.Down)
            {
                ToggleCommandPanel();
            }
        }

        private void ToggleCommandPanel()
        {
            if (_commandSelectPanel.IsActive)
            {
                PlayerManager.Instance.SetPlayerStatus(PlayerManager.PlayerStatus.Normal);
                MousePointerControl.Locked();
                _commandSelectPanel.OnHidden();
                GameTimer.TimeScale = 1f;
            }
            else
            {
                MousePointerControl.Free();
                PlayerManager.Instance.SetPlayerStatus(PlayerManager.PlayerStatus.UIOperation| PlayerManager.PlayerStatus.Move);
                _commandSelectPanel.OnActive();
                GameTimer.TimeScale = 0.2f;
            }
        }

        private void OnSelectCommand(Type commandType, CommandSession command)
        {
            var targetStates = new List<BotStateMachine>();

            var allies = _allySelector.GetCurrentSelectAlly();

            if(allies.Count == 0)
            {
                command.Cancel();
                return;
            }

            foreach (var ally in allies)
            {
                if (!_stateMap.TryGetValue(ally.transform, out var state) || state == null)
                    continue;

                // 既存コマンドから外してから新しいコマンドに追加する
                for (var i = _activeCommand.Count - 1; i >= 0; i--)
                {
                    _activeCommand[i].RemoveAlly(ally);
                }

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

            // 購読はコマンドにつき1回だけ
            command.OnFinish += () =>
            {
                foreach (var state in targetStates)
                {
                    if (state == null)
                        continue;

                    // 一部の味方だけ別の指示に切り替わった場合は、新しい移動を止めない。
                    CommandSession current = state.CurrentCommand.CurrentValue;
                    if (current != null && current != command)
                        continue;

                    state.RequestChangeState(typeof(AllyIdleState));
                }

                _activeCommand.Remove(command);
            };

            _allySelector.Clear();
        }
    }
}