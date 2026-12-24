using System.Collections.Generic;
using InGame.Bot.StateMachine;
using UnityEngine;

namespace InGame.Enemy.StateMachine
{
    /// <summary>
    /// Moves an enemy along the reachable route in its assigned waypoint group.
    /// </summary>
    [System.Serializable]
    public class PatrolState : BotStateBase
    {
        private const float PatrolGroupRefreshInterval = 1f;

        [SerializeField] private WaypointGroup _waypointGroup;
        [SerializeField] private bool _isReverseDirection;

        private IReadOnlyList<Transform> _patrolPoints;
        private int _currentIndex = -1;
        private int _direction = 1;
        private float _refreshTimer;
        private bool _isClosedRoute;

        public WaypointGroup WaypointGroup => _waypointGroup;

        protected override void OnEnter(StateContext context)
        {
            if (_waypointGroup == null)
            {
                Debug.LogError("[PatrolState] WaypointGroup is not assigned.");
                return;
            }

            _waypointGroup.RefreshPatrolGroups();
            _patrolPoints = _waypointGroup.GetNearestPatrolGroup(context.Bot.position);
            _isClosedRoute = _waypointGroup.IsClosedPatrolGroup(_patrolPoints);
            _currentIndex = FindNearestPointIndex(context.Bot.position);
            _direction = _isReverseDirection ? -1 : 1;
            _refreshTimer = 0f;

            if (_currentIndex < 0)
            {
                Debug.LogError($"[PatrolState] No reachable waypoint group was found. group={_waypointGroup.name}");
                return;
            }

            context.Icon.UpdateType(BotIcon.IconType.None);
            MoveToCurrentPoint(context);
        }

        protected override void OnUpdate(StateContext context)
        {
            var perception = context.BotController.Perception;
            if (perception.IsVisible)
            {
                RequestChangeState = nameof(AttackState);
                return;
            }

            if (perception.HasSoundData)
            {
                RequestChangeState = nameof(ChaseState);
                return;
            }

            if (RefreshPatrolGroup(context))
                MoveToCurrentPoint(context);

            if (_patrolPoints == null || _currentIndex < 0)
                return;

            if (context.BotController.HasArrived)
                AdvanceToNextPoint();

            MoveToCurrentPoint(context);
        }

        protected override void OnExit(StateContext context)
        {
            context.BotController.StopMove();
        }

        public override bool CanTransition(StateContext context)
        {
            return true;
        }

        private bool RefreshPatrolGroup(StateContext context)
        {
            _refreshTimer += Time.deltaTime;
            if (_refreshTimer < PatrolGroupRefreshInterval)
                return false;

            _refreshTimer = 0f;
            _waypointGroup.RefreshPatrolGroups();
            IReadOnlyList<Transform> refreshedGroup =
                _waypointGroup.GetNearestPatrolGroup(context.Bot.position);
            bool isClosedRoute = _waypointGroup.IsClosedPatrolGroup(refreshedGroup);

            if (AreSameGroup(_patrolPoints, refreshedGroup) && _isClosedRoute == isClosedRoute)
                return false;

            _patrolPoints = refreshedGroup;
            _isClosedRoute = isClosedRoute;
            _currentIndex = FindNearestPointIndex(context.Bot.position);
            if (_currentIndex < 0)
                context.BotController.StopMove();

            return true;
        }

        private void AdvanceToNextPoint()
        {
            if (_patrolPoints == null || _patrolPoints.Count <= 1)
                return;

            if (_isClosedRoute)
            {
                _currentIndex = (_currentIndex + _direction + _patrolPoints.Count) % _patrolPoints.Count;
                return;
            }

            int nextIndex = _currentIndex + _direction;
            if (nextIndex < 0 || nextIndex >= _patrolPoints.Count)
            {
                _direction *= -1;
                nextIndex = _currentIndex + _direction;
            }

            _currentIndex = nextIndex;
        }

        private void MoveToCurrentPoint(StateContext context)
        {
            if (_patrolPoints == null ||
                _currentIndex < 0 ||
                _currentIndex >= _patrolPoints.Count ||
                _patrolPoints[_currentIndex] == null)
            {
                return;
            }

            context.BotController.SetMoveTarget(_patrolPoints[_currentIndex].position);
        }

        private int FindNearestPointIndex(Vector3 position)
        {
            if (_patrolPoints == null)
                return -1;

            int nearestIndex = -1;
            float nearestDistance = float.MaxValue;

            for (int i = 0; i < _patrolPoints.Count; i++)
            {
                Transform point = _patrolPoints[i];
                if (point == null)
                    continue;

                float distance = (point.position - position).sqrMagnitude;
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestIndex = i;
                }
            }

            return nearestIndex;
        }

        private static bool AreSameGroup(
            IReadOnlyList<Transform> first,
            IReadOnlyList<Transform> second)
        {
            if (first == null || second == null)
                return first == second;

            if (first.Count != second.Count)
                return false;

            for (int i = 0; i < first.Count; i++)
            {
                if (first[i] != second[i])
                    return false;
            }

            return true;
        }
    }
}
