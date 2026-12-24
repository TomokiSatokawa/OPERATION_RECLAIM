using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace InGame.Enemy.StateMachine
{
    /// <summary>
    /// Stores patrol waypoints and exposes route groups connected on the current NavMesh.
    /// </summary>
    public class WaypointGroup : MonoBehaviour
    {
        [SerializeField] private List<Transform> _points = new List<Transform>();

        [System.NonSerialized] private List<List<Transform>> _patrolGroups = new List<List<Transform>>();
        [System.NonSerialized] private List<Transform> _closedPatrolGroup;

        public IReadOnlyList<Transform> Points => _points;

        public void RefreshPatrolGroups(int areaMask = NavMesh.AllAreas)
        {
            _patrolGroups = PatrolRouteBuilder.Build(_points, areaMask, out _closedPatrolGroup);
        }

        public IReadOnlyList<Transform> GetLargestPatrolGroup(Vector3 position)
        {
            if (_patrolGroups == null || _patrolGroups.Count == 0)
                return null;

            List<Transform> bestGroup = null;
            float nearestDistance = float.MaxValue;

            foreach (List<Transform> group in _patrolGroups)
            {
                if (!CanUseGroup(group))
                    continue;

                float distance = GetNearestPointDistanceSquared(group, position);
                if (bestGroup == null ||
                    group.Count > bestGroup.Count ||
                    (group.Count == bestGroup.Count && distance < nearestDistance))
                {
                    bestGroup = group;
                    nearestDistance = distance;
                }
            }

            return bestGroup;
        }

        public IReadOnlyList<Transform> GetNearestPatrolGroup(Vector3 position)
        {
            if (_patrolGroups == null || _patrolGroups.Count == 0)
                return null;

            List<Transform> bestGroup = null;
            float nearestDistance = float.MaxValue;

            foreach (List<Transform> group in _patrolGroups)
            {
                if (!CanUseGroup(group))
                    continue;

                float distance = GetNearestPointDistanceSquared(group, position);
                if (distance < nearestDistance ||
                    (Mathf.Approximately(distance, nearestDistance) &&
                     (bestGroup == null || group.Count > bestGroup.Count)))
                {
                    bestGroup = group;
                    nearestDistance = distance;
                }
            }

            return bestGroup;
        }

        public bool IsClosedPatrolGroup(IReadOnlyList<Transform> group)
        {
            return group != null && object.ReferenceEquals(group, _closedPatrolGroup);
        }

        public int GetNearestPointIndex(Vector3 position)
        {
            if (_points == null || _points.Count == 0)
            {
                Debug.LogError($"[WaypointGroup] Points are empty. name={name}", this);
                return -1;
            }

            int nearestIndex = -1;
            float nearestDistance = float.MaxValue;

            for (int i = 0; i < _points.Count; i++)
            {
                Transform point = _points[i];
                if (point == null)
                    continue;

                float distance = (point.position - position).sqrMagnitude;
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestIndex = i;
                }
            }

            return nearestIndex;
        }

        [ContextMenu("Refresh Points From Children")]
        private void RefreshPointsFromChildren()
        {
#if UNITY_EDITOR
            UnityEditor.Undo.RecordObject(this, "Refresh Patrol Waypoints");
#endif
            if (_points == null)
                _points = new List<Transform>();
            else
                _points.Clear();

            for (int i = 0; i < transform.childCount; i++)
                _points.Add(transform.GetChild(i));

            if (_patrolGroups == null)
                _patrolGroups = new List<List<Transform>>();
            else
                _patrolGroups.Clear();
            _closedPatrolGroup = null;
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }

        private bool CanUseGroup(List<Transform> group)
        {
            return group.Count > 1 || (_points != null && _points.Count == 1);
        }

        private static float GetNearestPointDistanceSquared(List<Transform> group, Vector3 position)
        {
            float nearestDistance = float.MaxValue;

            foreach (Transform point in group)
            {
                if (point == null)
                    continue;

                float distance = (point.position - position).sqrMagnitude;
                if (distance < nearestDistance)
                    nearestDistance = distance;
            }

            return nearestDistance;
        }
    }
}
