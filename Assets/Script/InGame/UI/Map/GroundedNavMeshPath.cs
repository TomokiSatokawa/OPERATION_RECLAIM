using System;
using UnityEngine;
using UnityEngine.AI;

namespace InGame.UI.Map
{
    /// <summary>
    /// NavMesh の経路を細分化し、歩行面の高さに沿った描画用の頂点列を作る。
    /// </summary>
    internal sealed class GroundedNavMeshPath
    {
        private const int InitialCornerCapacity = 32;
        private const int InitialPointCapacity = 128;
        private const float PointSpacing = 0.5f;
        private const float SampleRadius = 1f;
        private const float GroundProbeHeight = 0.5f;
        private const float GroundOffset = 0.06f;

        private readonly int _groundLayers;
        private Vector3[] _corners = new Vector3[InitialCornerCapacity];
        private Vector3[] _points = new Vector3[InitialPointCapacity];

        public Vector3[] Points => _points;

        public GroundedNavMeshPath(LayerMask groundLayers)
        {
            _groundLayers = groundLayers;
        }

        public int Build(NavMeshAgent agent)
        {
            int cornerCount = ReadCorners(agent.path);
            if (cornerCount < 2)
                return 0;

            var filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };
            // Tile の原点を目的地に固定し、移動に合わせて味方側の末尾だけを縮める。
            _points[0] = GetGroundPoint(_corners[cornerCount - 1], filter);
            int count = 1;
            for (int i = cornerCount - 1; i > 0; i--)
            {
                Vector3 start = _corners[i];
                Vector3 end = _corners[i - 1];
                Vector3 offset = end - start;
                float distance = offset.magnitude;
                int steps = Mathf.CeilToInt(distance / PointSpacing);
                if (count + steps > _points.Length)
                    Array.Resize(ref _points, Mathf.NextPowerOfTwo(count + steps));

                // 区間の長さが変わっても、段差を拾う位置がずれないよう固定間隔でサンプリングする。
                Vector3 stepOffset = offset.normalized * PointSpacing;
                for (int step = 1; step <= steps; step++)
                {
                    Vector3 point = step == steps ? end : start + stepOffset * step;
                    // 長い坂や起伏では、直前の歩行面から次の高さを探す。
                    if (step < steps)
                        point.y = _points[count - 1].y - GroundOffset;

                    _points[count] = GetGroundPoint(point, filter);
                    count++;
                }
            }

            return count;
        }

        private int ReadCorners(NavMeshPath path)
        {
            int count = path.GetCornersNonAlloc(_corners);
            while (count == _corners.Length)
            {
                Array.Resize(ref _corners, _corners.Length * 2);
                count = path.GetCornersNonAlloc(_corners);
            }

            return count;
        }

        private Vector3 GetGroundPoint(Vector3 point, NavMeshQueryFilter filter)
        {
            // 経路の XZ は変えず、階段などで簡略化された NavMesh の高さを床面で補正する。
            if (NavMesh.SamplePosition(point, out NavMeshHit sample, SampleRadius, filter))
                point.y = sample.position.y;

            Vector3 origin = point + Vector3.up * GroundProbeHeight;
            if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, GroundProbeHeight * 2f,
                    _groundLayers, QueryTriggerInteraction.Ignore))
                point.y = hit.point.y;

            point.y += GroundOffset;
            return point;
        }
    }
}
