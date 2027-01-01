using InGame.Bot.StateMachine;
using UnityEngine;

namespace InGame.Enemy.StateMachine
{
    /// <summary>
    /// ウェイポイントを順番に巡回するState
    /// </summary>
    [System.Serializable]
    public class PatrolState : BotStateBase
    {
        [SerializeField] private WaypointGroup _waypointGroup;
        [SerializeField] private bool _isAnnular = false; //環状
        [SerializeField] private bool _isReverse = false; //逆

        private int _currentIndex;
        private int _nextIndexAddAmount;

        public void SetWaypoint(WaypointGroup waypointGroup)
        {
            _waypointGroup = waypointGroup;
        }

        public override bool CanTransition(StateContext context)
        {
            return HasWayPoint();
        }

        protected override void OnEnter(StateContext context)
        {
            if (!HasWayPoint())
            {
                Debug.LogError("[PatrolState] ウェイポイントが設定されていません");
                return;
            }

            _currentIndex = _waypointGroup.GetNearestIndex(context.Bot.position);
            _nextIndexAddAmount = _isReverse ? -1 : 1;
            MoveWayPoint(context);
        }

        protected override void OnExit(StateContext context)
        {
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

            if (!HasWayPoint() || !context.BotController.HasArrived)
            {
                return;
            }

            NextIndex();
            MoveWayPoint(context);
        }

        private bool HasWayPoint()
        {
            return _waypointGroup != null && _waypointGroup.Points.Count > 0;
        }

        private void NextIndex()
        {
            int lastIndex = _waypointGroup.Points.Count - 1;
            int nextIndex = _currentIndex + _nextIndexAddAmount;

            if (nextIndex < 0 || nextIndex > lastIndex)
            {
                if (_isAnnular)
                {
                    //反対側の端へ
                    nextIndex = nextIndex < 0 ? lastIndex : 0;
                }
                else
                {
                    //折り返す
                    _nextIndexAddAmount *= -1;
                    nextIndex = _currentIndex + _nextIndexAddAmount;
                }
            }

            //ポイントが1つだけの場合の対策
            _currentIndex = Mathf.Clamp(nextIndex, 0, lastIndex);
        }

        private void MoveWayPoint(StateContext context)
        {
            Vector3 position = _waypointGroup.Points[_currentIndex].position;
            context.BotController.SetMoveTarget(position);
        }
    }
}