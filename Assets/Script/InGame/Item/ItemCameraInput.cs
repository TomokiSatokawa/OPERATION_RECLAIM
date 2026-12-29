using UnityEngine;

namespace InGame.Item
{
    /// <summary>
    /// 表示中のアイテムカメラに矢印キーの操作を反映する。
    /// </summary>
    public sealed class ItemCameraInput : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _degreesPerSecond = 90f;
        [SerializeField, Range(0f, 89f)] private float _pitchLimit = 80f;

        private ItemCameraRotation _rotation;

        private void LateUpdate()
        {
            Vector2 input = InputService.Player.CameraItem.Value;
            if (input == Vector2.zero)
                return;

            // 着地時に決まった向きを初期値にし、カメラを切り替えても操作後の向きを保持する。
            _rotation ??= new ItemCameraRotation(transform.eulerAngles);
            transform.rotation = _rotation.Rotate(input, _degreesPerSecond * GameTimer.DeltaTime, _pitchLimit);
        }
    }
}
