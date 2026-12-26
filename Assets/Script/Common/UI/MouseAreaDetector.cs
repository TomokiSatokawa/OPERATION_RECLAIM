using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InGame.Common.UI
{

    public class MouseAreaDetector : MonoBehaviour
    {
        [SerializeField] private RectTransform _area;
        [SerializeField] private Canvas _canvas;

        public bool IsInside { get; private set; }

        public event Action OnEnter;
        public event Action OnExit;

        private void Update()
        {
            if (Mouse.current == null) return;

            var mousePosition = Mouse.current.position.ReadValue();
            var camera = _canvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null : _canvas.worldCamera;

            bool isInside = RectTransformUtility.RectangleContainsScreenPoint(
                _area, mousePosition, camera);

            if (IsInside == isInside) return;

            IsInside = isInside;

            if (IsInside)
                OnEnter?.Invoke();
            else
                OnExit?.Invoke();
        }
    }
}