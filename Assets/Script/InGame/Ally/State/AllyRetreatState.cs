using System.Collections.Generic;
using InGame.Bot.StateMachine;
using InGame.Common;
using UnityEngine;

[System.Serializable]
public class AllyRetreatState : AllyCommandStateBase
{
    private const float DirectionEpsilon = 0.0001f;

    [SerializeField, Min(0f)] private float _retreatDistance = 6f;

    private bool _hasMoveTarget;

    public override bool CanTransition(StateContext context)
    {
        return true;
    }

    protected override void OnEnter(StateContext context)
    {
        Debug.Log("Œã‘Þ");
        _hasMoveTarget = false;
        if (_command == null)
        {
            RequestChangeState = nameof(AllyIdleState);
            return;
        }

        var playerPositions = GetAliveTeamPositions(TeamType.Player);
        var enemyPositions = GetAliveTeamPositions(TeamType.Enemy);
        if (!TryFindFrontLine(playerPositions, enemyPositions, out var frontLine, out var retreatDirection))
            return;

        float signedDistanceFromFrontLine = Vector3.Dot(context.Bot.position - frontLine, retreatDirection);
        float retreatDistance = Mathf.Max(0f, _retreatDistance);
        if (signedDistanceFromFrontLine >= retreatDistance)
            return;

        float moveDistance = retreatDistance - signedDistanceFromFrontLine;

        var retreatTarget = context.Bot.position + retreatDirection * moveDistance;
        _hasMoveTarget = context.BotController.ApproachTarget(retreatTarget);
    }

    protected override void OnUpdate(StateContext context)
    {
        if (_command == null)
            return;

        if (!_hasMoveTarget || context.BotController.HasArrived)
            _command.RemoveAlly(context.Bot);
    }

    protected override void OnExit(StateContext context)
    {
        context.BotController.StopMove();
    }

    private static List<Vector3> GetAliveTeamPositions(TeamType team)
    {
        var positions = new List<Vector3>();
        var units = TeamUnitDatabase.GetUnit(team);

        foreach (var unit in units)
        {
            if (unit == null || (unit.HealthControl != null && unit.HealthControl.IsDie))
                continue;

            positions.Add(unit.transform.position);
        }

        return positions;
    }

    private static bool TryFindFrontLine(
        List<Vector3> playerPositions,
        List<Vector3> enemyPositions,
        out Vector3 frontLine,
        out Vector3 retreatDirection)
    {
        frontLine = default;
        retreatDirection = default;

        if (playerPositions.Count == 0 || enemyPositions.Count == 0)
            return false;

        var playerCenter = GetCenter(playerPositions);
        var enemyCenter = GetCenter(enemyPositions);
        retreatDirection = Vector3.ProjectOnPlane(playerCenter - enemyCenter, Vector3.up);

        if (retreatDirection.sqrMagnitude <= DirectionEpsilon)
        {
            retreatDirection = FindFallbackRetreatDirection(playerPositions, enemyPositions);
            if (retreatDirection.sqrMagnitude <= DirectionEpsilon)
                return false;
        }

        retreatDirection.Normalize();

        var frontPlayer = playerPositions[0];
        var frontEnemy = enemyPositions[0];
        float frontPlayerProjection = Vector3.Dot(frontPlayer, retreatDirection);
        float frontEnemyProjection = Vector3.Dot(frontEnemy, retreatDirection);

        for (var i = 1; i < playerPositions.Count; i++)
        {
            float projection = Vector3.Dot(playerPositions[i], retreatDirection);
            if (projection < frontPlayerProjection)
            {
                frontPlayer = playerPositions[i];
                frontPlayerProjection = projection;
            }
        }

        for (var i = 1; i < enemyPositions.Count; i++)
        {
            float projection = Vector3.Dot(enemyPositions[i], retreatDirection);
            if (projection > frontEnemyProjection)
            {
                frontEnemy = enemyPositions[i];
                frontEnemyProjection = projection;
            }
        }

        frontLine = (frontPlayer + frontEnemy) * 0.5f;
        return true;
    }

    private static Vector3 FindFallbackRetreatDirection(
        List<Vector3> playerPositions,
        List<Vector3> enemyPositions)
    {
        var direction = Vector3.zero;
        var nearestPairDistanceSquared = float.MaxValue;

        foreach (var playerPosition in playerPositions)
        {
            foreach (var enemyPosition in enemyPositions)
            {
                var candidate = Vector3.ProjectOnPlane(playerPosition - enemyPosition, Vector3.up);
                if (candidate.sqrMagnitude <= DirectionEpsilon)
                    continue;

                float distanceSquared = (playerPosition - enemyPosition).sqrMagnitude;
                if (distanceSquared >= nearestPairDistanceSquared)
                    continue;

                direction = candidate;
                nearestPairDistanceSquared = distanceSquared;
            }
        }

        return direction;
    }

    private static Vector3 GetCenter(List<Vector3> positions)
    {
        var center = Vector3.zero;
        foreach (var position in positions)
            center += position;

        return center / positions.Count;
    }
}
