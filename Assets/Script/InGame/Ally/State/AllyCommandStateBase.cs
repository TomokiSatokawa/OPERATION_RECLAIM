using InGame.Bot.StateMachine;
using UnityEngine;
using UnityEngine.AI;

/// <summary>味方の指示と、経由点から最終目的地への移動を管理する。</summary>
[System.Serializable]
public abstract class AllyCommandStateBase : BotStateBase
{
    private const float NavMeshSearchDistance = 5f;
    private const float MaxHorizontalCorrection = 0.75f;

    private Vector3? _pendingDestination;

    protected CommandSession _command;

    public void SetCommandSection(CommandSession command)
    {
        _command = command;
    }

    protected bool StartCommandMove(StateContext context, Vector3 destination)
    {
        _pendingDestination = null;
        if (!NavMesh.SamplePosition(destination, out NavMeshHit hit, NavMeshSearchDistance, NavMesh.AllAreas))
            return false;

        Vector3 offset = hit.position - destination;
        offset.y = 0f;
        if (offset.sqrMagnitude > MaxHorizontalCorrection * MaxHorizontalCorrection)
            return false;

        destination = hit.position;
        var controller = context.BotController;
        if (controller.SetMoveTarget(destination, true))
            return true;

        if (!controller.IsMoveBlocked || !controller.TryFindDetour(destination, out Vector3 waypoint) ||
            !controller.SetMoveTarget(waypoint, true))
            return false;

        _pendingDestination = destination;
        return true;
    }

    protected bool TryContinueCommandMove(StateContext context)
    {
        if (!_pendingDestination.HasValue)
            return false;

        Vector3 destination = _pendingDestination.Value;
        _pendingDestination = null;
        return context.BotController.SetMoveTarget(destination, true);
    }
}
