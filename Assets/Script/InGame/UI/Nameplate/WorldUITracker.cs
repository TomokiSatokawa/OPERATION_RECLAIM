using UnityEngine;

namespace InGame.UI
{
    /// <summary>ワールド座標をキャンバス上の表示位置と表示状態に反映する。</summary>
    public class WorldUITracker : MonoBehaviour
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private Canvas _canvas;

        public Camera WorldCamera => _camera;
        public Camera UICamera => _canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _canvas.worldCamera;

        public void UpdatePos(RectTransform rect, Vector3 worldPos)
        {
            bool isVisible = IsInView(worldPos, _camera);
            if (rect.gameObject.activeSelf != isVisible)
            {
                rect.gameObject.SetActive(isVisible);
            }

            if (!isVisible) return;

            rect.anchoredPosition = WorldToUIPosition(worldPos);
        }

        private bool IsInView(Vector3 worldPosition, Camera worldCamera)
        {
            Vector3 viewport = worldCamera.WorldToViewportPoint(worldPosition);

            // z <= 0 はカメラの背後
            return viewport.z > 0f
                && viewport.x >= 0f && viewport.x <= 1f
                && viewport.y >= 0f && viewport.y <= 1f;
        }

        private Vector2 WorldToUIPosition(Vector3 worldPosition)
        {
            Vector2 screenPosition = RectTransformUtility.WorldToScreenPoint(
                _camera, worldPosition);

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _canvas.transform as RectTransform, screenPosition, UICamera, out Vector2 uiPosition);

            return uiPosition;
        }
    }
}
