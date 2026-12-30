using InGame.Bot.StateMachine;

/// <summary>
/// 移動指示を受けた味方の移動と到着を管理するクラス。
/// </summary>
[System.Serializable]
public class AllyMovementState : AllyCommandStateBase
{
    private const float ArrivalTolerance = 0.1f;
    private const float MoveStopDistance = 0f;

    public override bool CanTransition(StateContext context)
    {
        return true;
    }

    protected override void OnEnter(StateContext context)
    {
        context.BotController.SetStopDistance(MoveStopDistance);
        context.BotController.SetMoveTarget(_command.GetTargetPosition(context.Bot), true);
    }

    protected override void OnExit(StateContext context)
    {

    }

    protected override void OnUpdate(StateContext context)
    {
        if (context.BotController.HasArrivedWithinDistance(ArrivalTolerance))
        {
            _command.RemoveAlly(context.Bot);
        }
    }
}
