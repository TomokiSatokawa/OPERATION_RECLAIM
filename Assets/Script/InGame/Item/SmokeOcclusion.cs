using System.Collections.Generic;
using UnityEngine;

namespace InGame.Item
{
    /// <summary>生存中の煙の範囲を視界判定に提供する。</summary>
    public sealed class SmokeOcclusion : MonoBehaviour
    {
        private static readonly List<SmokeOcclusion> ActiveAreas = new();

        private SphereCollider _area;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetAreas()
        {
            ActiveAreas.Clear();
        }

        private void OnEnable()
        {
            Register();
        }

        private void OnDisable()
        {
            ActiveAreas.Remove(this);
        }

        /// <summary>煙の範囲を設定する。</summary>
        public void Initialize(SphereCollider area)
        {
            _area = area;
            if (_area == null)
            {
                Debug.LogError($"[Smoke] 遮蔽範囲が未設定です。Effect={name}", this);
                return;
            }

            if (isActiveAndEnabled)
                Register();
        }

        /// <summary>線分がいずれかの煙の範囲と交差するかを返す。</summary>
        public static bool IsOccluding(Vector3 start, Vector3 end)
        {
            foreach (SmokeOcclusion smoke in ActiveAreas)
            {
                if (smoke != null && smoke.Intersects(start, end))
                    return true;
            }

            return false;
        }

        private void Register()
        {
            if (_area != null && !ActiveAreas.Contains(this))
                ActiveAreas.Add(this);
        }

        private bool Intersects(Vector3 start, Vector3 end)
        {
            if (_area == null || !_area.enabled || !_area.gameObject.activeInHierarchy)
                return false;

            Transform areaTransform = _area.transform;
            Vector3 center = areaTransform.TransformPoint(_area.center);
            Vector3 scale = areaTransform.lossyScale;
            float radius = _area.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
            Vector3 segment = end - start;
            float lengthSquared = segment.sqrMagnitude;
            float t = lengthSquared > Mathf.Epsilon
                ? Mathf.Clamp01(Vector3.Dot(center - start, segment) / lengthSquared)
                : 0f;
            Vector3 closest = start + segment * t;
            return (closest - center).sqrMagnitude <= radius * radius;
        }
    }
}
