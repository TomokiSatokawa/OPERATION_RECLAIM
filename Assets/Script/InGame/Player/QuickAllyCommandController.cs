using System.Collections.Generic;
using InGame.Bot;
using InGame.Bot.StateMachine;
using UnityEngine;

namespace InGame.Player
{
    /// <summary>
    /// プレイヤーから味方への素早い移動指示を管理するクラス。
    /// </summary>
    public class QuickAllyCommandController : MonoBehaviour
    {
        private const float DefaultFollowRange = 10f;
        private const string FollowCommandName = "追従";

        [SerializeField] private BotController[] _allies;
        [SerializeField] private Transform _player;
        [SerializeField, Min(0f)] private float _followRange = DefaultFollowRange;

        private readonly Dictionary<BotController, BotStateMachine> _stateMachines = new();

        public bool IsPaused { get; private set; }

        private void Awake()
        {
            if (_allies == null)
            {
                return;
            }

            foreach (BotController ally in _allies)
            {
                if (ally == null || _stateMachines.ContainsKey(ally))
                {
                    continue;
                }

                BotStateMachine stateMachine = ally.GetComponent<BotStateMachine>();
                if (stateMachine == null)
                {
                    Debug.LogError($"[QuickAllyCommand] BotStateMachineが見つかりません: {ally.name}", ally);
                    continue;
                }

                _stateMachines.Add(ally, stateMachine);
            }
        }

        private void Update()
        {
            if(InputService.Player.Command1.Down)
                PauseAllyMovement();

            if(InputService.Player.Command2.Down)
                ResumeAllyMovement();

            if(InputService.Player.Command3.Down)
                SetNearbyAlliesToFollow();
        }

        public void PauseAllyMovement()
        {
            if (IsPaused || _allies == null)
            {
                return;
            }

            IsPaused = true;

            foreach (BotController ally in _allies)
            {
                if (ally == null)
                {
                    continue;
                }

                ally.PauseMove();
            }
        }

        public void ResumeAllyMovement()
        {
            if (!IsPaused || _allies == null)
            {
                return;
            }

            IsPaused = false;

            foreach (BotController ally in _allies)
            {
                if (ally == null)
                {
                    continue;
                }

                ally.ResumeMove();
            }
        }

        public void SetNearbyAlliesToFollow()
        {
            if (_player == null)
            {
                Debug.LogError("[QuickAllyCommand] プレイヤー参照が設定されていません。", this);
                return;
            }

            if (_allies == null)
            {
                Debug.LogError("[QuickAllyCommand] 味方のBotControllerが設定されていません。", this);
                return;
            }

            float followRange = Mathf.Max(0f, _followRange);
            float followRangeSquared = followRange * followRange;
            CommandSession command = new(Vector3.one * float.MaxValue, FollowCommandName);

            foreach (BotController ally in _allies)
            {
                if (ally == null)
                {
                    continue;
                }

                Vector3 offset = ally.transform.position - _player.position;
                if (offset.sqrMagnitude > followRangeSquared)
                {
                    continue;
                }

                if (!_stateMachines.TryGetValue(ally, out BotStateMachine stateMachine))
                {
                    Debug.LogError($"[QuickAllyCommand] BotStateMachineが見つかりません: {ally.name}", ally);
                    continue;
                }

                stateMachine.RequestChangeState(typeof(AllyFollowState), command);
                command.AddAlly(ally.transform);
            }
        }
    }
}
