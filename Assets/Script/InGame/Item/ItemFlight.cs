using UnityEngine;

namespace InGame.Item
{
    /// <summary>
    /// ゲーム内時間に沿って投擲物の放物運動と衝突後の跳ね返りを計算する。
    /// </summary>
    internal sealed class ItemFlight
    {
        internal const float SkinWidth = 0.002f;
        private const float MaxStep = 1f / 60f;
        private const float GroundNormalY = 0.6f;
        private const float BounceRatio = 0.22f;
        private const float MinBounceSpeed = 2f;
        private const float MaxReboundSpeed = 1.6f;

        private readonly float _radius;
        private readonly int _layers;
        private Vector3 _velocity;
        private bool _hasBounced;

        public Vector3 Position { get; private set; }
        public bool HasLanded { get; private set; }
        public Vector3 LandingNormal { get; private set; }

        public ItemFlight(Vector3 position, Vector3 velocity, float radius, int layers)
        {
            Position = position;
            _velocity = velocity;
            _radius = radius;
            _layers = layers;
        }

        public void Advance(float deltaTime)
        {
            while (deltaTime > 0f && !HasLanded)
            {
                float step = Mathf.Min(deltaTime, MaxStep);
                Move(step);
                deltaTime -= step;
            }
        }

        private void Move(float step)
        {
            Vector3 acceleration = Physics.gravity;
            Vector3 offset = (_velocity + acceleration * (0.5f * step)) * step;
            _velocity += acceleration * step;
            if (!Physics.SphereCast(Position, _radius, offset.normalized, out RaycastHit hit,
                offset.magnitude, _layers, QueryTriggerInteraction.Ignore))
            {
                Position += offset;
                return;
            }

            Position += offset.normalized * hit.distance + hit.normal * SkinWidth;
            Vector3 rebound = Vector3.Reflect(_velocity, hit.normal) * BounceRatio;
            if (hit.normal.y >= GroundNormalY)
            {
                if (_hasBounced || -Vector3.Dot(_velocity, hit.normal) < MinBounceSpeed)
                {
                    LandingNormal = hit.normal;
                    HasLanded = true;
                    return;
                }

                _hasBounced = true;
                // 真下に投げても跳ね上がりすぎないよう、接地面から離れる速さだけを制限する。
                float excess = Vector3.Dot(rebound, hit.normal) - MaxReboundSpeed;
                rebound -= hit.normal * Mathf.Max(0f, excess);
            }

            _velocity = rebound;
        }
    }
}
