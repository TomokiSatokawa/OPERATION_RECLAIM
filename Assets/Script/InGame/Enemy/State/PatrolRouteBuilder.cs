using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace InGame.Enemy.StateMachine
{
    /// <summary>
    /// Builds ordered waypoint routes from adjacent points connected by complete NavMesh paths.
    /// </summary>
    internal static class PatrolRouteBuilder
    {
        private const float NavMeshSampleDistance = 2f;

        public static List<List<Transform>> Build(
            IReadOnlyList<Transform> points,
            int areaMask,
            out List<Transform> closedGroup)
        {
            List<List<Transform>> groups = new List<List<Transform>>();
            closedGroup = null;
            if (points == null || points.Count == 0)
                return groups;

            bool[] validPoints = GetValidPoints(points, areaMask, out Vector3[] positions);
            if (points.Count == 1)
            {
                if (validPoints[0])
                    groups.Add(new List<Transform> { points[0] });
                return groups;
            }

            bool[] connectedEdges = GetConnectedEdges(validPoints, positions, areaMask);
            if (AreAllEdgesConnected(connectedEdges))
            {
                closedGroup = new List<Transform>(points);
                groups.Add(closedGroup);
                return groups;
            }

            AddConnectedRoutes(points, validPoints, connectedEdges, groups);
            return groups;
        }

        private static bool[] GetValidPoints(
            IReadOnlyList<Transform> points,
            int areaMask,
            out Vector3[] positions)
        {
            bool[] validPoints = new bool[points.Count];
            positions = new Vector3[points.Count];

            for (int i = 0; i < points.Count; i++)
            {
                Transform point = points[i];
                if (point == null)
                    continue;

                validPoints[i] = NavMesh.SamplePosition(
                    point.position,
                    out NavMeshHit hit,
                    NavMeshSampleDistance,
                    areaMask);

                if (validPoints[i])
                    positions[i] = hit.position;
            }

            return validPoints;
        }

        private static bool[] GetConnectedEdges(bool[] validPoints, Vector3[] positions, int areaMask)
        {
            bool[] connectedEdges = new bool[validPoints.Length];

            for (int i = 0; i < validPoints.Length; i++)
            {
                int nextIndex = (i + 1) % validPoints.Length;
                connectedEdges[i] = validPoints[i] &&
                    validPoints[nextIndex] &&
                    AreMutuallyReachable(positions[i], positions[nextIndex], areaMask);
            }

            return connectedEdges;
        }

        private static bool AreAllEdgesConnected(bool[] connectedEdges)
        {
            for (int i = 0; i < connectedEdges.Length; i++)
            {
                if (!connectedEdges[i])
                    return false;
            }

            return true;
        }

        private static void AddConnectedRoutes(
            IReadOnlyList<Transform> points,
            bool[] validPoints,
            bool[] connectedEdges,
            List<List<Transform>> groups)
        {
            bool[] visitedPoints = new bool[points.Count];

            for (int i = 0; i < points.Count; i++)
            {
                if (!validPoints[i] || visitedPoints[i])
                    continue;

                int previousIndex = (i - 1 + points.Count) % points.Count;
                if (!connectedEdges[previousIndex])
                    AddRouteStartingAt(i, points, validPoints, connectedEdges, visitedPoints, groups);
            }

            for (int i = 0; i < points.Count; i++)
            {
                if (validPoints[i] && !visitedPoints[i])
                    AddRouteStartingAt(i, points, validPoints, connectedEdges, visitedPoints, groups);
            }
        }

        private static void AddRouteStartingAt(
            int startIndex,
            IReadOnlyList<Transform> points,
            bool[] validPoints,
            bool[] connectedEdges,
            bool[] visitedPoints,
            List<List<Transform>> groups)
        {
            List<Transform> group = new List<Transform>();
            int currentIndex = startIndex;

            while (validPoints[currentIndex] && !visitedPoints[currentIndex])
            {
                group.Add(points[currentIndex]);
                visitedPoints[currentIndex] = true;

                int nextIndex = (currentIndex + 1) % points.Count;
                if (!connectedEdges[currentIndex] || visitedPoints[nextIndex])
                    break;

                currentIndex = nextIndex;
            }

            if (group.Count > 0)
                groups.Add(group);
        }

        private static bool AreMutuallyReachable(Vector3 start, Vector3 end, int areaMask)
        {
            NavMeshPath path = new NavMeshPath();
            return IsPathComplete(start, end, areaMask, path) &&
                   IsPathComplete(end, start, areaMask, path);
        }

        private static bool IsPathComplete(Vector3 start, Vector3 end, int areaMask, NavMeshPath path)
        {
            return NavMesh.CalculatePath(start, end, areaMask, path) &&
                   path.status == NavMeshPathStatus.PathComplete;
        }
    }
}
