using System.Collections.Generic;
using UnityEngine;

namespace InGame.UI
{

    public class QuestPinControl : MonoBehaviour
    {
        [SerializeField] private QuestPinView _prefab;
        [SerializeField] private WorldUITracker _worldUITracker;
        [SerializeField] private RectTransform _parent;

        private readonly List<QuestPinView> _clonedPin = new();

        private void Update()
        {
            foreach(var pin in _clonedPin)
            {
                _worldUITracker.UpdatePos(pin.Rect, pin.Pos);
            }
        }

        public QuestPinView CreatePin(Vector3 pos)
        {
            var view = Instantiate(_prefab, _parent);
            view.Initialize(pos);
            _clonedPin.Add(view);
            return view;
        }

        public void DeletePin(QuestPinView pin)
        {
            _clonedPin.Remove(pin);
            Destroy(pin.gameObject);
        }

    }
}
