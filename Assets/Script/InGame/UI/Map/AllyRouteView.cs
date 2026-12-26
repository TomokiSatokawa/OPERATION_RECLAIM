using InGame.Bot;
using InGame.Bot.StateMachine;
using InGame.Common;
using UnityEngine;
using UnityEngine.AI;

namespace InGame.UI.Map
{
    /// <summary>
    /// 味方が指示で移動している間、残りの経路をマップ用の LineRenderer に表示する。
    /// </summary>
    [DefaultExecutionOrder(BeforeStateUpdate)]
    public sealed class AllyRouteView : MonoBehaviour
    {
        // 追従中は毎フレーム行き先を更新するため、State が再計算を依頼する前に確定済みの経路を読む。
        private const int BeforeStateUpdate = -100;
        private const float RefreshInterval = 0.1f;

        [SerializeField] private BotController _controller;
        [SerializeField] private BotStateMachine _stateMachine;
        [SerializeField] private HealthControl _healthControl;
        [SerializeField] private LineRenderer _line;
        [SerializeField] private LayerMask _groundLayers;

        private GroundedNavMeshPath _path;
        private CommandSession _command;
        private NavMeshAgent _agent;
        private float _nextRefreshTime;

        private void Awake()
        {
            if (_controller == null || _stateMachine == null || _healthControl == null || _line == null)
            {
                Debug.LogError($"[AllyRouteView] 参照が未設定です: {name}", this);
                enabled = false;
                return;
            }

            _path = new GroundedNavMeshPath(_groundLayers);
            ClearRoute();
        }

        private void OnEnable()
        {
            _controller.MoveTargetSet += OnMoveTargetSet;
            _controller.MoveEnded += ClearRoute;
            _healthControl.OnDie += ClearRoute;
        }

        private void Update()
        {
            if (_command == null)
                return;

            if (!_stateMachine.isActiveAndEnabled || _command != _stateMachine.CurrentCommand.CurrentValue
                || !_controller.isActiveAndEnabled
                || _agent == null || !_agent.isActiveAndEnabled || !_agent.isOnNavMesh)
            {
                ClearRoute();
                return;
            }

            if (_agent.pathPending)
                return;

            if (!_agent.hasPath || _agent.pathStatus == NavMeshPathStatus.PathInvalid || _controller.HasArrived)
            {
                HideLine();
                return;
            }

            if (Time.unscaledTime < _nextRefreshTime)
                return;

            _nextRefreshTime = Time.unscaledTime + RefreshInterval;
            int count = _path.Build(_agent);
            _line.positionCount = count;
            _line.enabled = count >= 2;
            if (_line.enabled)
                _line.SetPositions(_path.Points);
        }

        private void OnDisable()
        {
            if (_controller != null)
            {
                _controller.MoveTargetSet -= OnMoveTargetSet;
                _controller.MoveEnded -= ClearRoute;
            }

            if (_healthControl != null)
                _healthControl.OnDie -= ClearRoute;

            ClearRoute();
        }

        private void ClearRoute()
        {
            _command = null;
            _agent = null;
            HideLine();
        }

        private void HideLine()
        {
            _nextRefreshTime = 0f;
            if (_line == null)
                return;

            _line.enabled = false;
            _line.positionCount = 0;
        }

        private void OnMoveTargetSet(NavMeshAgent agent)
        {
            CommandSession command = _stateMachine.CurrentCommand.CurrentValue;
            if (command == null || _healthControl.IsDie || _command == command)
                return;

            HideLine();
            _command = command;
            _agent = agent;
        }
    }
}
