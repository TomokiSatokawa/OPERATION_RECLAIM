using InGame.Bot.StateMachine;
using UnityEngine;

namespace InGame.Enemy.StateMachine
{
    /// <summary>âπåπÇ‚å©é∏Ç¡ÇΩëäéËÇÃó\ë™à íuÇ÷å¸Ç©Ç§ÅB</summary>
    [System.Serializable]
    public class ChaseState : BotStateBase
    {
        [SerializeField] private float _lostDuration;

        private float _lostTimer;

        protected override void OnEnter(StateContext context)
        {
            _lostTimer = _lostDuration;
            context.BotController.SetIcon(BotIcon.IconType.Vigilance);
        }

        protected override void OnUpdate(StateContext context)
        {
            var bot = context.BotController;
            var perception = bot.Perception;
            if (perception.IsVisible)
            {
                RequestChangeState = nameof(AttackState);
                return;
            }

            var target = perception.GetBestTarget();
            if (perception.TryGetTargetPredictedPosition(target, out var position))
            {
                _lostTimer = _lostDuration;
                bot.ApproachTarget(position);
                return;
            }

            _lostTimer -= Time.deltaTime * GameTimer.TimeScale;
            if (_lostTimer <= 0f)
                RequestChangeState = nameof(PatrolState);
        }

        public override bool CanTransition(StateContext context)
        {
            var perception = context.BotController.Perception;
            return perception.HasTracking() || perception.HasSoundData;
        }

        protected override void OnExit(StateContext context)
        {
            context.BotController.StopMove();
            context.BotController.SetIcon(BotIcon.IconType.None);
        }
    }
}
