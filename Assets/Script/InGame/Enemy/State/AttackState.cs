using InGame.Bot;
using InGame.Bot.Perception;
using InGame.Bot.StateMachine;
using UnityEngine;

namespace InGame.Enemy.StateMachine
{
    /// <summary>éãîFÇµÇΩëäéËÇ÷à⁄ìÆÇµÇ»Ç™ÇÁéÀåÇÇ∑ÇÈÅB</summary>
    [System.Serializable]
    public class AttackState : BotStateBase
    {
        [SerializeField] private float _lostDuration = 0.5f;
        [SerializeField] private AimRandomizer _aimRandomizer;

        private float _lostTimer;
        private TrackingTarget _target;

        public override bool CanTransition(StateContext context)
        {
            return context.BotController.Perception.IsVisible;
        }

        protected override void OnEnter(StateContext context)
        {
            _target = null;
            _lostTimer = 0f;
            context.BotController.SetIcon(BotIcon.IconType.Battle);
            OnUpdate(context);
        }

        protected override void OnUpdate(StateContext context)
        {
            var bot = context.BotController;
            var rifle = bot.RifleData;
            if (rifle != null && !rifle.Reloading.CurrentValue && rifle.RemainingBulletCount.CurrentValue <= 0)
                bot.Reload();

            if (_target == null || _target.IsDestroyed || !bot.Perception.CheckTargetVisibility(_target))
                _target = bot.Perception.GetNearestVisibleTarget();

            if (_target == null || !bot.Perception.TryGetVisibleAimPosition(_target, out var aimPosition))
            {
                if (_lostTimer == 0f)
                    bot.StopMove();

                _lostTimer += Time.deltaTime * GameTimer.TimeScale;
                if (_lostTimer >= _lostDuration)
                    RequestChangeState = nameof(ChaseState);
                return;
            }

            _lostTimer = 0f;
            if (!bot.ApproachTarget(_target.Position, _target.Target.transform))
                bot.FaceTarget(aimPosition);

            if (rifle != null && !rifle.Reloading.CurrentValue && rifle.RemainingBulletCount.CurrentValue > 0)
            {
                var aim = _aimRandomizer != null ? _aimRandomizer.RandomAim(aimPosition, context.Bot.position) : aimPosition;
                bot.Shot(aim, aimPosition);
            }
        }

        protected override void OnExit(StateContext context)
        {
            context.BotController.StopMove();
        }
    }
}
