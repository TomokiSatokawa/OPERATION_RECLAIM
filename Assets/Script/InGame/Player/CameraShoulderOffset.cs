using UnityEngine;

namespace InGame.Player
{
    /// <summary>
    /// プレイヤー中心から肩までの障害物に応じてカメラの追従点を求める。
    /// </summary>
    internal sealed class CameraShoulderOffset
    {
        private const float SkinWidth = 0.01f;

        private readonly Vector3 _center;
        private readonly Vector3 _offset;

        public CameraShoulderOffset(Vector3 localPosition)
        {
            _center = Vector3.up * localPosition.y;
            _offset = localPosition - _center;
        }

        public Vector3 Resolve(Vector3 position, Quaternion rotation, float clearance, LayerMask layers)
        {
            Vector3 origin = position + rotation * _center;
            Vector3 direction = rotation * _offset.normalized;
            if (Physics.SphereCast(origin, clearance + SkinWidth, direction, out RaycastHit hit,
                _offset.magnitude, layers, QueryTriggerInteraction.Ignore))
                return _center + _offset.normalized * hit.distance;

            return _center + _offset;
        }
    }
}
