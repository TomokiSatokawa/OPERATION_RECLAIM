using UnityEngine;
using UnityEngine.Rendering;

namespace InGame.Item
{
    /// <summary>
    /// 投擲と同じ飛行計算を使い、予測軌道と着弾位置を青い線で表示する。
    /// </summary>
    internal sealed class ItemTrajectoryPreview
    {
        private const int MaxSamples = 240;
        private const int RingSegments = 32;
        private const float SampleInterval = 1f / 30f;
        private const float RefreshInterval = 0.05f;
        private const float LineWidth = 0.035f;
        private const float RingRadius = 0.25f;
        private const float SurfaceOffset = 0.015f;

        private GameObject _root;
        private Material _material;
        private LineRenderer _trajectory;
        private LineRenderer _ring;
        private float _nextRefresh;
        private bool _initializationFailed;

        public void Show(Vector3 release, Vector3 velocity, float radius, int layers)
        {
            if (_initializationFailed)
                return;

            if (_root == null && !Initialize())
                return;

            bool wasActive = _root.activeSelf;
            _root.SetActive(true);
            if (wasActive && Time.unscaledTime < _nextRefresh)
                return;

            _nextRefresh = Time.unscaledTime + RefreshInterval;
            ItemFlight flight = new(release, velocity, radius, layers);
            _trajectory.positionCount = 1;
            _trajectory.SetPosition(0, release);
            int count = 1;
            while (!flight.HasLanded && count <= MaxSamples)
            {
                flight.Advance(SampleInterval);
                _trajectory.positionCount = count + 1;
                _trajectory.SetPosition(count, flight.Position);
                count++;
            }

            _ring.enabled = flight.HasLanded;
            if (flight.HasLanded)
                DrawRing(flight.Position - flight.LandingNormal * radius, flight.LandingNormal);
        }

        public void Hide()
        {
            if (_root != null)
                _root.SetActive(false);
        }

        public void Dispose()
        {
            if (_root != null)
                Object.Destroy(_root);

            if (_material != null)
                Object.Destroy(_material);

            _root = null;
            _material = null;
        }

        private bool Initialize()
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null)
            {
                _initializationFailed = true;
                Debug.LogError("[Item] 軌道表示用のシェーダーが見つかりません。");
                return false;
            }

            _material = new Material(shader);
            _root = new GameObject("Item Trajectory Preview");
            _root.hideFlags = HideFlags.DontSave;
            _trajectory = CreateLine("Trajectory");
            _ring = CreateLine("Landing");
            _ring.loop = true;
            return true;
        }

        private LineRenderer CreateLine(string lineName)
        {
            GameObject lineObject = new(lineName);
            lineObject.transform.SetParent(_root.transform, false);
            LineRenderer line = lineObject.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.sharedMaterial = _material;
            line.startColor = new Color(0.1f, 0.45f, 1f);
            line.endColor = line.startColor;
            line.startWidth = LineWidth;
            line.endWidth = LineWidth;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            return line;
        }

        private void DrawRing(Vector3 point, Vector3 normal)
        {
            Vector3 center = point + normal * SurfaceOffset;
            Vector3 tangent = Vector3.Cross(normal, Vector3.forward).normalized;
            if (tangent.sqrMagnitude < Mathf.Epsilon)
                tangent = Vector3.Cross(normal, Vector3.right).normalized;

            Vector3 bitangent = Vector3.Cross(normal, tangent).normalized;
            _ring.positionCount = RingSegments;
            for (int i = 0; i < RingSegments; i++)
            {
                float angle = 2f * Mathf.PI * i / RingSegments;
                Vector3 offset = tangent * Mathf.Cos(angle) + bitangent * Mathf.Sin(angle);
                _ring.SetPosition(i, center + offset * RingRadius);
            }
        }
    }
}
