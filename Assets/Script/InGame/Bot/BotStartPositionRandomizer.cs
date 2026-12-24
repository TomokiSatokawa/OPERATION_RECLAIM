using System.Collections.Generic;
using InGame.Bot.StateMachine;
using InGame.Enemy.StateMachine;
using UnityEngine;
using UnityEngine.AI;

namespace InGame.Bot
{
    /// <summary>
    /// Places a bot at a reachable waypoint from its patrol group.
    /// </summary>
    public static class BotStartPositionRandomizer
    {
        private const float NavMeshSampleDistance = 2f;

        public static bool TryRandomize(Transform bot, WaypointGroup patrolGroup, float minimumDistance)
        {
            if (bot == null || patrolGroup == null)
                return false;

            NavMeshAgent agent = bot.GetComponent<NavMeshAgent>();
            if (agent == null)
            {
                Debug.LogWarning($"[BotStartPositionRandomizer] NavMeshAgent is missing on {bot.name}.", bot);
                return false;
            }

            patrolGroup.RefreshPatrolGroups(agent.areaMask);
            IReadOnlyList<Transform> points = patrolGroup.GetLargestPatrolGroup(bot.position);
            if (points == null || points.Count == 0)
            {
                Debug.LogWarning(
                    $"[BotStartPositionRandomizer] No valid connected patrol route was found for {bot.name}.",
                    patrolGroup);
                return false;
            }

            List<Vector3> candidates = GetNavMeshCandidates(points, agent.areaMask);
            if (candidates.Count == 0)
            {
                Debug.LogWarning(
                    $"[BotStartPositionRandomizer] No reachable patrol waypoint found for {bot.name} in {patrolGroup.name}.",
                    patrolGroup);
                return false;
            }

            List<Vector3> occupiedPositions = GetRandomizedBotPositions(bot);
            if (occupiedPositions.Count > 0)
                candidates = FilterBySpacing(candidates, occupiedPositions, minimumDistance);

            Vector3 startPosition = candidates[Random.Range(0, candidates.Count)];
            if (agent.Warp(startPosition))
                return true;

            Debug.LogWarning($"[BotStartPositionRandomizer] Could not move {bot.name} to its start position.", bot);
            return false;
        }

        private static List<Vector3> GetNavMeshCandidates(
            IReadOnlyList<Transform> points,
            int areaMask)
        {
            List<Vector3> candidates = new List<Vector3>(points.Count);

            for (int i = 0; i < points.Count; i++)
            {
                Transform point = points[i];
                if (point == null)
                    continue;

                if (NavMesh.SamplePosition(
                        point.position,
                        out NavMeshHit hit,
                        NavMeshSampleDistance,
                        areaMask))
                {
                    candidates.Add(hit.position);
                }
            }

            return candidates;
        }

        private static List<Vector3> GetRandomizedBotPositions(Transform bot)
        {
            List<Vector3> positions = new List<Vector3>();
            BotStateMachine[] bots = Object.FindObjectsOfType<BotStateMachine>();

            foreach (BotStateMachine otherBot in bots)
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
            float minimumDistanceSquared = minimumDistance * minimumDistance;
            List<Vector3> spacedCandidates = new List<Vector3>();

            foreach (Vector3 candidate in candidates)
            {
                bool isFarEnough = true;
                foreach (Vector3 occupiedPosition in occupiedPositions)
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

            List<Vector3> bestCandidates = new List<Vector3>();
            float bestNearestDistanceSquared = -1f;

            foreach (Vector3 candidate in candidates)
            {
                float nearestDistanceSquared = float.MaxValue;
                foreach (Vector3 occupiedPosition in occupiedPositions)
                {
                    float distanceSquared = (candidate - occupiedPosition).sqrMagnitude;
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
