using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using System.Collections;
using Common.Motion;
using InGame.Common;
using InGame.Enemy;
using InGame.Enemy.StateMachine;
using R3;
using UnityEngine;

namespace InGame.Bot.StateMachine
{
    /// <summary>
    /// Initializes a bot's state machine and exposes its assigned patrol group.
    /// </summary>
    public class BotStateMachine : MonoBehaviour
    {
        [SerializeReference, SubclassSelector] private BotStateBase[] _enemyState;
        [SerializeField] private BotController _controller;
        [SerializeField] private CharacterContext _characterContext;
        [SerializeField] private AnimationPlayer _animation;
        [SerializeField] private BotRifleControl _rifleControl;
        [SerializeField] private HealthControl _healthControl;
        [SerializeField] private BotIcon _icon;
        [SerializeField, Min(0f)] private float _minimumStartDistance = 5f;

        private StateMachineBase<BotStateBase, StateContext> _stateMachine;
        private ReactiveProperty<CommandSession> _currentCommand = new();

        public CharacterContext CharacterContext => _characterContext;
        public ReadOnlyReactiveProperty<CommandSession> CurrentCommand => _currentCommand;
        public bool HasRandomizedStartPosition { get; private set; }

        public void SetWaypoint(WaypointGroup waypoint)
        {
            foreach(var state in _enemyState)
            {
                if(state.GetType() != typeof(PatrolState))
                    continue;

                var patrolState = (PatrolState)state;
                patrolState.SetWaypoint(waypoint);
                return;
            }

            Debug.LogError("ウェイポイントを設定出来ませんでした");
        }

        private void Start()
        {
            InitializeAsync(destroyCancellationToken).Forget();
        }

        private async UniTask InitializeAsync(CancellationToken cancellationToken)
        {
            try
            {
                // NavMeshObstacle carving changes are visible to NavMesh queries on the next frame.
                await UniTask.NextFrame(cancellationToken: cancellationToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            var context = new StateContext()
            {
                TargetTeam = TeamType.Player,
                Bot = this.transform,
                AnimationPlayer = _animation,
                RifleControl = _rifleControl,
                Icon = _icon,
                BotController = _controller,
            };

            _stateMachine = new(_enemyState, context);
            _healthControl.OnDie += OnDie;
            if (_healthControl.IsDie)
                OnDie();
        }

        private void Update()
        {
            if (_stateMachine == null)
                return;

            _stateMachine.Update();
        }

        private void OnDestroy()
        {
            if (_healthControl != null)
                _healthControl.OnDie -= OnDie;
        }

        public void RequestChangeState(Type type)
        {
            if (_stateMachine == null || _healthControl.IsDie)
                return;

            _stateMachine.RequestChangeState(type);
        }

        public void RequestChangeState(Type type, CommandSession command)
        {
            if (_stateMachine == null || _healthControl.IsDie)
                return;

            _currentCommand.Value = command;
            command.OnFinish += () =>
            {
                if (_currentCommand.Value == command)
                    _currentCommand.Value = null;
            };
            _stateMachine.RequestChangeState(type, command);
        }

        private void OnDie()
        {
            _stateMachine?.StopState();
            _controller.StopForDeath();

            CommandSession command = _currentCommand.Value;
            if (command == null)
                return;

            command.RemoveAlly(transform);
            if (_currentCommand.Value == command)
                _currentCommand.Value = null;
        }

        private void Reset()
        {
            SetComponent();
        }

        [ContextMenu("SetComponent")]
        private void SetComponent()
        {
            _controller = GetComponent<BotController>();
            _characterContext = GetComponent<CharacterContext>();
            _animation = GetComponentInChildren<AnimationPlayer>();
            _rifleControl = GetComponent<BotRifleControl>();
            _healthControl = GetComponent<HealthControl>();
        }
    }
}
