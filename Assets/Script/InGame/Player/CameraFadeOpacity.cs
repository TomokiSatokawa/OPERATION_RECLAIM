using UnityEngine;

namespace InGame.Player
{
    /// <summary>
    /// カメラと体表の距離から目標の不透明度を求め、時間に応じて補間する。
    /// </summary>
    internal sealed class CameraFadeOpacity
    {
        public float Value { get; private set; } = 1f;

        public bool Tick(float distance, float near, float far, float duration, float deltaTime)
        {
            float target = Mathf.InverseLerp(near, far, distance);
            float previous = Value;
            Value = duration > 0f ? Mathf.MoveTowards(Value, target, deltaTime / duration) : target;
            return previous != Value;
        }

        public void Reset()
        {
            Value = 1f;
        }
    }
}
