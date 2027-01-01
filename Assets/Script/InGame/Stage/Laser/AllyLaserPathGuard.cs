using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace InGame.Stage
{
    /// <summary>
    /// 味方の経路がレーザーの通過禁止範囲と交差しないように検査します。
    /// </summary>
    public static class AllyLaserPathGuard
    {
        private const float LaserHalfWidth = 0.625f;
        private const float LaserHeight = 3f;
        private const float GroundTolerance = 0.5f;
        private const float DetourStep = 8f;
        private const float MaxDetourOffset = 40f;
        private const float SampleRadius = 3f;

        private static readonly HashSet<SecurityLaser> _lasers = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            _lasers.Clear();
        }

        public static void Register(SecurityLaser laser) => _lasers.Add(laser);

        public static void Unregister(SecurityLaser laser) => _lasers.Remove(laser);

        public static bool TrySetDestination(NavMeshAgent agent, Vector3 destination)
        {
            if (agent == null || !agent.isOnNavMesh)
                return false;

            NavMeshPath path = new();
            if (!agent.CalculatePath(destination, path) || path.status != NavMeshPathStatus.PathComplete ||
                IsPathBlocked(path, agent.radius))
            {
                StopAgent(agent);
                return false;
            }

            if (agent.SetPath(path))
                return true;

            StopAgent(agent);
            return false;
        }

        /// <summary>直行経路の左右から、前後ともレーザーに触れない経由点を探す。</summary>
        public static bool TryFindDetour(NavMeshAgent agent, Vector3 destination, out Vector3 waypoint)
        {
            waypoint = default;
            if (agent == null || !agent.isOnNavMesh)
                return false;

            Vector3 start = agent.nextPosition;
            Vector3 side = Vector3.Cross(Vector3.up, destination - start).normalized;
            var filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };
            NavMeshPath path = new();
            for (float offset = DetourStep; offset <= MaxDetourOffset; offset += DetourStep)
            {
                if (TryWaypoint(destination + side * offset, out waypoint) ||
                    TryWaypoint(destination - side * offset, out waypoint) ||
                    TryWaypoint(start + side * offset, out waypoint) ||
                    TryWaypoint(start - side * offset, out waypoint))
                    return true;
            }

            return false;

            bool TryWaypoint(Vector3 point, out Vector3 result)
            {
                result = default;
                if (!NavMesh.SamplePosition(point, out NavMeshHit hit, SampleRadius, filter))
                    return false;

                result = hit.position;
                return agent.CalculatePath(result, path) && path.status == NavMeshPathStatus.PathComplete &&
                    !IsPathBlocked(path, agent.radius) &&
                    NavMesh.CalculatePath(result, destination, filter, path) &&
                    path.status == NavMeshPathStatus.PathComplete && !IsPathBlocked(path, agent.radius);
            }
        }

        public static bool IsSegmentBlocked(Vector3 start, Vector3 end, float agentRadius)
        {
            foreach (SecurityLaser laser in _lasers)
            {
                if (laser != null && laser.IsLaserEnabled &&
                    Intersects(start, end, laser.BeamStart, laser.BeamEnd, agentRadius))
                    return true;
            }

            return false;
        }

        public static void StopAgent(NavMeshAgent agent)
        {
            if (agent == null || !agent.isOnNavMesh)
                return;

            agent.isStopped = true;
            agent.ResetPath();
        }

        private static bool IsPathBlocked(NavMeshPath path, float radius)
        {
            Vector3[] corners = path.corners;
            for (int index = 1; index < corners.Length; index++)
            {
                if (IsSegmentBlocked(corners[index - 1], corners[index], radius))
                    return true;
            }

            return false;
        }

        private static bool Intersects(Vector3 start, Vector3 end, Vector3 laserStart, Vector3 laserEnd, float radius)
        {
            Vector2 a = new(start.x, start.z);
            Vector2 b = new(end.x, end.z);
            Vector2 c = new(laserStart.x, laserStart.z);
            Vector2 d = new(laserEnd.x, laserEnd.z);
            Vector2 route = b - a;
            Vector2 beam = d - c;
            float cross = Cross(route, beam);
            float width = radius + LaserHalfWidth;

            if (Mathf.Abs(cross) > Mathf.Epsilon)
            {
                float t = Cross(c - a, beam) / cross;
                float u = Cross(c - a, route) / cross;
                if (t >= 0f && t <= 1f && u >= 0f && u <= 1f &&
                    IsAtLaserHeight(start, end, laserStart, laserEnd, t, u))
                    return true;
            }

            return IsNear(start, end, laserStart, laserEnd, 0f, Project(a, c, d), width) ||
                IsNear(start, end, laserStart, laserEnd, 1f, Project(b, c, d), width) ||
                IsNear(start, end, laserStart, laserEnd, Project(c, a, b), 0f, width) ||
                IsNear(start, end, laserStart, laserEnd, Project(d, a, b), 1f, width);
        }

        private static bool IsNear(Vector3 start, Vector3 end, Vector3 laserStart, Vector3 laserEnd,
            float t, float u, float width)
        {
            Vector3 routePoint = Vector3.Lerp(start, end, t);
            Vector3 laserPoint = Vector3.Lerp(laserStart, laserEnd, u);
            Vector2 offset = new(routePoint.x - laserPoint.x, routePoint.z - laserPoint.z);
            return offset.sqrMagnitude <= width * width && IsAtLaserHeight(start, end, laserStart, laserEnd, t, u);
        }

        private static bool IsAtLaserHeight(Vector3 start, Vector3 end, Vector3 laserStart, Vector3 laserEnd, float t, float u)
        {
            float height = Mathf.Lerp(laserStart.y, laserEnd.y, u) - Mathf.Lerp(start.y, end.y, t);
            return height >= -GroundTolerance && height <= LaserHeight;
        }

        private static float Project(Vector2 point, Vector2 start, Vector2 end)
        {
            Vector2 segment = end - start;
            return segment.sqrMagnitude > Mathf.Epsilon
                ? Mathf.Clamp01(Vector2.Dot(point - start, segment) / segment.sqrMagnitude)
                : 0f;
        }

        private static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;
    }
}
