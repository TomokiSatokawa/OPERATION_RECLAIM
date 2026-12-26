using InGame.Common;
using UnityEngine;
using UnityEngine.UI;

namespace InGame.UI
{
    public class WorldUITracker : MonoBehaviour
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private Canvas _canvas;

        public void UpdatePos(RectTransform rect ,Vector3 worldPos)
        {
            bool isVisible = IsInView(worldPos, _camera);
            if (rect.gameObject.activeSelf != isVisible)
            {
                rect.gameObject.SetActive(isVisible);
            }

            if (!isVisible) return;

            rect.anchoredPosition = WorldToUIPosition(worldPos, _camera, _canvas);
        }

        private bool IsInView(Vector3 worldPosition, Camera worldCamera)
        {
            Vector3 viewport = worldCamera.WorldToViewportPoint(worldPosition);

            // z <= 0 ‚ÍƒJƒƒ‰‚Ì”wŒã
            return viewport.z > 0f
                && viewport.x >= 0f && viewport.x <= 1f
                && viewport.y >= 0f && viewport.y <= 1f;
        }

        private Vector2 WorldToUIPosition(Vector3 worldPosition, Camera worldCamera, Canvas canvas)
        {
            Vector2 screenPosition = RectTransformUtility.WorldToScreenPoint(
                worldCamera, worldPosition);

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas.transform as RectTransform, screenPosition, canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera, out Vector2 uiPosition);

            return uiPosition;
        }
    }
}
