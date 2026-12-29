using UnityEngine;

namespace InGame.Item
{
    /// <summary>
    /// アイテムカメラの水平角と仰俯角を保持し、上下の可動範囲内で向きを計算する。
    /// </summary>
    internal sealed class ItemCameraRotation
    {
        private const float FullTurn = 360f;

        private float _yaw;
        private float _pitch;

        public ItemCameraRotation(Vector3 initialAngles)
        {
            _yaw = initialAngles.y;
            _pitch = Mathf.DeltaAngle(0f, initialAngles.x);
        }

        public Quaternion Rotate(Vector2 input, float degrees, float pitchLimit)
        {
            _yaw = Mathf.Repeat(_yaw + input.x * degrees, FullTurn);
            _pitch = Mathf.Clamp(_pitch - input.y * degrees, -pitchLimit, pitchLimit);
            return Quaternion.Euler(_pitch, _yaw, 0f);
        }
    }
}
