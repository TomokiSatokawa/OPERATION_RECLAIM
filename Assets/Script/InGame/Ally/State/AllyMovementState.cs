using InGame.Bot.StateMachine;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// 移動指示を受けた味方の移動と到着を管理するクラス。
/// </summary>
[System.Serializable]
public class AllyMovementState : AllyCommandStateBase
{
    private const float ArrivalTolerance = 0.1f;
    private const float MoveStopDistance = 0f;
    private const float NavMeshSearchDistance = 5f;
    private const float MaxHorizontalCorrection = 0.75f;

    private bool _hasMoveTarget;

    public override bool CanTransition(StateContext context)
    {
        return true;
    }

    protected override void OnEnter(StateContext context)
    {
        context.BotController.SetStopDistance(MoveStopDistance);
        _hasMoveTarget = false;
        if (_command == null)
            return;

        Vector3 target = _command.GetTargetPosition(context.Bot);
        if (NavMesh.SamplePosition(target, out NavMeshHit hit, NavMeshSearchDistance, NavMesh.AllAreas))
        {
            Vector3 offset = hit.position - target;
            offset.y = 0f;
            if (offset.sqrMagnitude <= MaxHorizontalCorrection * MaxHorizontalCorrection)
                _hasMoveTarget = context.BotController.SetMoveTarget(hit.position, true);
        }
        if (!_hasMoveTarget)
        {
            context.BotController.StopMove();
            Debug.LogWarning($"[AllyMovement] 目的地への経路を設定できません: {context.Bot.name} / {target}", context.Bot);
        }
    }

    protected override void OnExit(StateContext context)
    {

    }

    protected override void OnUpdate(StateContext context)
    {
        if (_hasMoveTarget && !context.BotController.IsMoveBlocked &&
            !context.BotController.HasArrivedWithinDistance(ArrivalTolerance))
            return;

        _command?.RemoveAlly(context.Bot);
        RequestChangeState = nameof(AllyIdleState);
    }
}
