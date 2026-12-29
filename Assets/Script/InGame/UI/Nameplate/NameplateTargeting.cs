using System.Collections.Generic;
using InGame.Common;
using UnityEngine;

namespace InGame.UI
{
    /// <summary>
    /// 味方の頭上の表示位置を求め、照準に重なるネームプレートまたは味方を特定する。
    /// </summary>
    internal static class NameplateTargeting
    {
        public static Vector3 GetHeadPosition(CharacterContext ally, float offset)
        {
            Vector3 position = ally.transform.position;
            foreach (VisionPartData part in ally.VisionPartDatas)
            {
                if (part?.Height != null)
                    position.y = Mathf.Max(position.y, part.Height.position.y);
            }

            return position + Vector3.up * offset;
        }

        public static NameplateControl GetTarget(Dictionary<CharacterContext, NameplateControl> plates,
            Camera worldCamera, Camera uiCamera)
        {
            Vector2 center = worldCamera.pixelRect.center;
            NameplateControl target = null;
            foreach (var pair in plates)
            {
                NameplateControl plate = pair.Value;
                if (!CanFocus(pair.Key, plate) ||
                    !RectTransformUtility.RectangleContainsScreenPoint(plate.NameBackground, center, uiCamera))
                    continue;

                // 重なった場合は手前に描画されている名前を優先する。
                if (target == null || plate.Rect.GetSiblingIndex() > target.Rect.GetSiblingIndex())
                    target = plate;
            }

            if (target != null)
                return target;

            Ray ray = worldCamera.ScreenPointToRay(center);
            if (!Physics.Raycast(ray, out RaycastHit hit, worldCamera.farClipPlane,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                return null;

            foreach (var pair in plates)
            {
                if (CanFocus(pair.Key, pair.Value) && hit.collider.transform.IsChildOf(pair.Key.transform))
                    return pair.Value;
            }

            return null;
        }

        private static bool CanFocus(CharacterContext ally, NameplateControl plate)
        {
            return ally != null && plate.isActiveAndEnabled &&
                   (ally.HealthControl == null || !ally.HealthControl.IsDie);
        }
    }
}
