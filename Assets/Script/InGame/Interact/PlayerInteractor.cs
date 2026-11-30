using UnityEngine;

namespace InGame.Player.Interact
{
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private Camera _mainCamera;
        [SerializeField] private float _rayDistance;
        [SerializeField] private LayerMask _layerMask;

        private void Update()
        {
            if (InputService.Player.Use.Down)
            {
                //ヒットオブジェクトなし
                if (!TryGetRayItem(out var hit))
                    return;

                if (!hit.collider.TryGetComponent(out IInteractable interactable))
                    return;

                //インタラクト無効
                if (!interactable.IsValid())
                    return;

                interactable.Interact();
            }
        }

        private bool TryGetRayItem(out RaycastHit hit)
        {
            Ray ray = new Ray(_mainCamera.transform.position, _mainCamera.transform.forward);

            Debug.DrawRay(ray.origin, ray.direction * _rayDistance);

            if (Physics.Raycast(ray, out hit, _rayDistance, _layerMask))
            {
                return true;
            }

            return false;
        }
    }
}
