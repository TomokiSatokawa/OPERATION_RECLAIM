using UnityEngine;

namespace PlayerInput
{
    /// <summary>共通感度を使って上下視点入力を軸の変化量に変換するクラス</summary>
    public static class VerticalLookSensitivity
    {
        public static float CalculateAxisDelta(
            float mouseDelta, float inputGain, Vector2 axisRange, float startValue, float sensitivity)
        {
            float axisValue = startValue + mouseDelta * inputGain * sensitivity;
            return Mathf.Clamp(axisValue, axisRange.x, axisRange.y) - startValue;
        }
    }
}
