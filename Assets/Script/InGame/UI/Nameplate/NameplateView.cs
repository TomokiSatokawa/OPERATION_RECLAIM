using System.Collections.Generic;
using InGame.Common;
using UnityEngine;

namespace InGame.UI
{
    public class NameplateView : MonoBehaviour
    {
        [SerializeField] private NameplateControl _prefab;
        [SerializeField] private CharacterContext[] _alleys;
        [SerializeField] private RectTransform _parent;
        [SerializeField] private Canvas _canvas;
        [SerializeField] private Camera _mainCamera;
        [SerializeField] private float _yOffset;

        private Dictionary<CharacterContext, NameplateControl> _clonedPlate = new();
        private void Start()
        {
            foreach (var ally in _alleys)
            {
                var nameplate = Instantiate(_prefab, _parent);
                nameplate.SetName(ally.name);

                _clonedPlate.Add(ally, nameplate);
            }
        }

        private void Update()
        {
            foreach (var kv in _clonedPlate)
            {
                var pos = GetHeadPosition(kv.Key);
                var plate = kv.Value;

                bool isVisible = IsInView(pos, _mainCamera);
                if (plate.gameObject.activeSelf != isVisible)
                {
                    plate.gameObject.SetActive(isVisible);
                }

                if (!isVisible) continue;

                plate.Rect.anchoredPosition = WorldToUIPosition(pos, _mainCamera, _canvas);
            }
        }

        private bool IsInView(Vector3 worldPosition, Camera worldCamera)
        {
            Vector3 viewport = worldCamera.WorldToViewportPoint(worldPosition);

            // z <= 0 ‚ÍƒJƒƒ‰‚Ì”wŒã
            return viewport.z > 0f
                && viewport.x >= 0f && viewport.x <= 1f
                && viewport.y >= 0f && viewport.y <= 1f;
        }

        private Vector3 GetHeadPosition(CharacterContext context)
        {
            float maxY = int.MinValue;
            foreach(var visionPart in context.VisionPartDatas)
            {
                maxY = Mathf.Max(maxY, visionPart.Height.position.y);
            }

            return context.transform.position + Vector3.up * (maxY + _yOffset);
        }

        public Vector2 WorldToUIPosition(Vector3 worldPosition, Camera worldCamera, Canvas canvas)
        {
            Vector2 screenPosition = RectTransformUtility.WorldToScreenPoint(
                worldCamera, worldPosition);

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas.transform as RectTransform, screenPosition, canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera, out Vector2 uiPosition);

            return uiPosition;
        }

    }
}
