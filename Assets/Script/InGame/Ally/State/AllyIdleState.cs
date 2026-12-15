using InGame.Bot.StateMachine;

[System.Serializable]
public class AllyIdleState : AllyCommandStateBase
{
    public override bool CanTransition(StateContext context)
    {
        return true;
    }

    protected override void OnEnter(StateContext context)
    {
        context.BotController.StopMove();
        _command?.RemoveAlly(context.Bot);
    }

    protected override void OnExit(StateContext context)
    {
        context.BotController.ClearFacingTarget();
    }

    protected override void OnUpdate(StateContext context)
    {
        var bot = context.BotController;
        var perception = bot.Perception;
        if (perception == null)
            return;

        if (perception.IsVisible)
        {
            var target = perception.GetNearestVisibleTarget();
            if (target != null)
            {
                perception.TryGetVisibleAimPosition(target, out var aimPosition);
                bot.SetFacingTarget(aimPosition);

                var rifle = bot.RifleData;
                if (rifle != null && !rifle.Reloading.CurrentValue)
                {
                    if (rifle.RemainingBulletCount.CurrentValue <= 0)
                        bot.Reload();
                    else
                        bot.Shot(aimPosition, aimPosition);
                }

                return;
            }
        }

        if (perception.HasSoundData && perception.TryGetNearestSoundPosition(out var soundPosition))
        {
            bot.SetFacingTarget(soundPosition);
            return;
        }

        bot.ClearFacingTarget();
    }
}
