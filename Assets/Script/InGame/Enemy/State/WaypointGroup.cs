using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace InGame.Enemy.StateMachine
{
    /// <summary>
    /// Stores patrol waypoints and draws their NavMesh paths in the Scene view.
    /// </summary>
    public class WaypointGroup : MonoBehaviour
    {
        private const float RaycastOriginHeight = 5f;
        private const float RaycastDistance = 10f;
        private const float PathGizmoHeightOffset = 0.15f;
        private const float PathGizmoLineWidth = 6f;

        [SerializeField] private string _patrolPosId;
        [SerializeField] private List<Transform> _points = new List<Transform>();
        [SerializeField] private LayerMask _groundLayerMask = Physics.DefaultRaycastLayers;

        private static Dictionary<string, WaypointGroup> _waypointGroupDataBase = new();
        public static IReadOnlyDictionary<string, WaypointGroup> WaypointGroupDataBase => _waypointGroupDataBase;

        public IReadOnlyList<Transform> Points => _points;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _waypointGroupDataBase.Clear();
        }

        private void Awake()
        {
            if (_waypointGroupDataBase.ContainsKey(_patrolPosId))
            {
                Debug.LogError("IDÇ™èdï°ÇµÇƒÇ¢Ç‹Ç∑",this);
                return;
            }

            _waypointGroupDataBase.Add(_patrolPosId, this);
        }

        public int GetNearestIndex(Vector3 position)
        {
            int nearestIndex = 0;
            float nearestSqr = float.MaxValue;

            for (int i = 0; i < _points.Count; i++)
            {
                if (_points[i] == null) continue;

                float sqr = (position - _points[i].position).sqrMagnitude;
                if (sqr < nearestSqr)
                {
                    nearestSqr = sqr;
                    nearestIndex = i;
                }
            }

            return nearestIndex;
        }

        private void OnDrawGizmosSelected()
        {
            if (_points == null)
                return;

            for (int i = 0; i < _points.Count; i++)
            {
                if (_points[i] == null) continue;

                Vector3 pos = _points[i].position;
                Gizmos.color = Color.red;
                Gizmos.DrawSphere(pos, 0.6f);

                if (i + 1 < _points.Count && _points[i + 1] != null)
                {
                    DrawNavMeshPath(pos, _points[i + 1].position);
                }

#if UNITY_EDITOR
                Handles.Label(pos + Vector3.up * 0.6f, i.ToString());
#endif
            }
        }

        private void DrawNavMeshPath(Vector3 from, Vector3 to)
        {
            NavMeshPath path = new NavMeshPath();

            bool isConnected =
                NavMesh.SamplePosition(from, out NavMeshHit fromHit, 2f, NavMesh.AllAreas) &&
                NavMesh.SamplePosition(to, out NavMeshHit toHit, 2f, NavMesh.AllAreas) &&
                NavMesh.CalculatePath(fromHit.position, toHit.position, NavMesh.AllAreas, path) &&
                path.status == NavMeshPathStatus.PathComplete;

            if (!isConnected)
            {
                Gizmos.color = Color.yellow;
                DrawPathLine(new[]
                {
                    from + Vector3.up * PathGizmoHeightOffset,
                    to + Vector3.up * PathGizmoHeightOffset,
                });
                return;
            }

            Gizmos.color = Color.red;
            Vector3[] corners = path.corners;
            Vector3[] liftedCorners = new Vector3[corners.Length];
            for (int i = 0; i < corners.Length; i++)
            {
                liftedCorners[i] = corners[i] + Vector3.up * PathGizmoHeightOffset;
            }

            DrawPathLine(liftedCorners);
        }

        private void DrawPathLine(Vector3[] points)
        {
#if UNITY_EDITOR
            if (points.Length >= 2)
            {
                Color previousColor = Handles.color;
                Handles.color = Gizmos.color;
                Handles.DrawAAPolyLine(PathGizmoLineWidth, points);
                Handles.color = previousColor;
            }
#else
            for (int i = 0; i + 1 < points.Length; i++)
                Gizmos.DrawLine(points[i], points[i + 1]);
#endif
        }

        [ContextMenu("SetChild")]
        private void SetChild()
        {
            _points.Clear();
            foreach(Transform tr in this.transform)
            {
                _points.Add(tr);
            }
        }

        [ContextMenu("Snap Waypoints To Ground")]
        private void SnapWaypointsToGround()
        {
            if (_points == null)
                return;

#if UNITY_EDITOR
            Undo.RecordObject(this, "Snap Waypoints To Ground");
#endif
            for (int i = 0; i < _points.Count; i++)
            {
                Transform point = _points[i];
                if (point == null)
                    continue;

                Vector3 rayOrigin = point.position + Vector3.up * RaycastOriginHeight;
                if (!Physics.Raycast(
                        rayOrigin,
                        Vector3.down,
                        out RaycastHit hit,
                        RaycastDistance,
                        _groundLayerMask,
                        QueryTriggerInteraction.Ignore))
                {
                    Debug.LogError($"[WaypointGroup] Ground was not found below waypoint. point={point.name}", point);
                    continue;
                }

#if UNITY_EDITOR
                Undo.RecordObject(point, "Snap Waypoints To Ground");
#endif
                point.position = hit.point;
            }

#if UNITY_EDITOR
            EditorUtility.SetDirty(this);
#endif
        }
    }
}
