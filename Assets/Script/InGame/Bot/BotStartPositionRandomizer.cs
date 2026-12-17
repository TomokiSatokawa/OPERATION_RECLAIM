using System.Collections.Generic;
using InGame.Bot.StateMachine;
using InGame.Enemy.StateMachine;
using UnityEngine;
using UnityEngine.AI;

namespace InGame.Bot
{
    /// <summary>
    /// Uses the Transform points in an enemy's patrol group as possible start positions.
    /// </summary>
    public static class BotStartPositionRandomizer
    {
        private const float NavMeshSampleDistance = 2f;

        public static bool TryRandomize(Transform bot, WaypointGroup patrolGroup, float minimumDistance)
        {
            if (bot == null || patrolGroup == null)
                return false;

            var points = patrolGroup.Points;
            if (points == null || points.Count == 0)
                return false;

            var agent = bot.GetComponent<NavMeshAgent>();
            if (agent == null)
            {
                Debug.LogWarning($"[BotStartPositionRandomizer] NavMeshAgent is missing on {bot.name}.", bot);
                return false;
            }

            var candidates = new List<Vector3>(points.Count);
            for (var i = 0; i < points.Count; i++)
            {
                var point = points[i];
                if (point == null)
                    continue;

                if (NavMesh.SamplePosition(point.position, out var hit, NavMeshSampleDistance, agent.areaMask))
                    candidates.Add(hit.position);
            }

            if (candidates.Count == 0)
            {
                Debug.LogWarning($"[BotStartPositionRandomizer] No NavMesh near patrol group {patrolGroup.name}.", patrolGroup);
                return false;
            }

            var occupiedPositions = GetRandomizedBotPositions(bot);
            if (occupiedPositions.Count > 0)
                candidates = FilterBySpacing(candidates, occupiedPositions, minimumDistance);

            var startPosition = candidates[Random.Range(0, candidates.Count)];
            if (agent.Warp(startPosition))
                return true;

            Debug.LogWarning($"[BotStartPositionRandomizer] Could not move {bot.name} to its start position.", bot);
            return false;
        }

        private static List<Vector3> GetRandomizedBotPositions(Transform bot)
        {
            var positions = new List<Vector3>();
            var bots = Object.FindObjectsOfType<BotStateMachine>();
            foreach (var otherBot in bots)
            {
                if (otherBot == null || otherBot.transform == bot || !otherBot.HasRandomizedStartPosition)
                    continue;

                positions.Add(otherBot.transform.position);
            }

            return positions;
        }

        private static List<Vector3> FilterBySpacing(
            List<Vector3> candidates,
            List<Vector3> occupiedPositions,
            float minimumDistance)
        {
            minimumDistance = Mathf.Max(0f, minimumDistance);
            var minimumDistanceSquared = minimumDistance * minimumDistance;
            var spacedCandidates = new List<Vector3>();

            foreach (var candidate in candidates)
            {
                var isFarEnough = true;
                foreach (var occupiedPosition in occupiedPositions)
                {
                    if ((candidate - occupiedPosition).sqrMagnitude < minimumDistanceSquared)
                    {
                        isFarEnough = false;
                        break;
                    }
                }

                if (isFarEnough)
                    spacedCandidates.Add(candidate);
            }

            if (spacedCandidates.Count > 0)
                return spacedCandidates;

            var bestCandidates = new List<Vector3>();
            var bestNearestDistanceSquared = -1f;
            foreach (var candidate in candidates)
            {
                var nearestDistanceSquared = float.MaxValue;
                foreach (var occupiedPosition in occupiedPositions)
                {
                    var distanceSquared = (candidate - occupiedPosition).sqrMagnitude;
                    if (distanceSquared < nearestDistanceSquared)
                        nearestDistanceSquared = distanceSquared;
                }

                if (nearestDistanceSquared > bestNearestDistanceSquared)
                {
                    bestNearestDistanceSquared = nearestDistanceSquared;
                    bestCandidates.Clear();
                    bestCandidates.Add(candidate);
                }
                else if (Mathf.Approximately(nearestDistanceSquared, bestNearestDistanceSquared))
                {
                    bestCandidates.Add(candidate);
                }
            }

            if (bestNearestDistanceSquared < minimumDistanceSquared)
            {
                Debug.LogWarning(
                    "[BotStartPositionRandomizer] Not enough separated patrol points to meet the minimum start distance. " +
                    "Using the position with the greatest available spacing.");
            }

            return bestCandidates;
        }
    }
}
