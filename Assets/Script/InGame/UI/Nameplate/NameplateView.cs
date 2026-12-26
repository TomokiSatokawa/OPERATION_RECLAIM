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
        [SerializeField] private WorldUITracker _worldUITracker;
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
                    
                _worldUITracker.UpdatePos(plate.Rect, pos);
            }
        }

        private Vector3 GetHeadPosition(CharacterContext context)
        {
            float maxY = int.MinValue;
            foreach (var visionPart in context.VisionPartDatas)
            {
                maxY = Mathf.Max(maxY, visionPart.Height.position.y);
            }

            return context.transform.position + Vector3.up * (maxY + _yOffset);
        }

    }
}
