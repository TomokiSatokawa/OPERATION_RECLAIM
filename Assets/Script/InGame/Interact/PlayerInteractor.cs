using InGame.UI.KeyPrompt;
using UnityEngine;

namespace InGame.Player.Interact
{
    /// <summary>
    /// 視線の先の対象に応じて操作キーを表示し、入力を対象に伝える。
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private Camera _mainCamera;
        [SerializeField] private float _rayDistance;
        [SerializeField] private LayerMask _layerMask;

        private readonly InteractableCache _cache = new();

        private void Update()
        {
            Collider collider = TryGetRayItem(out var hit) ? hit.collider : null;
            IInteractable interactable = _cache.Resolve(collider);
            bool canInteract = interactable != null && interactable.IsValid();
            KeyPromptControl.ToggleKeyPrompt(KeyPromptType.Interact, canInteract);

            if (canInteract && InputService.Player.Use.Down)
            {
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

        /// <summary>
        /// 同じコライダーに視線が当たっている間、操作対象がない場合も含めて検索結果を保持する。
        /// </summary>
        private sealed class InteractableCache
        {
            private Collider _collider;
            private IInteractable _interactable;

            public IInteractable Resolve(Collider collider)
            {
                if (collider == null)
                {
                    _collider = null;
                    _interactable = null;
                }
                // インターフェース参照では Unity の破棄済み判定が働かないため、Object として確認する。
                else if (collider != _collider || (_interactable is Object target && target == null))
                {
                    _collider = collider;
                    collider.TryGetComponent(out _interactable);
                }

                return _interactable;
            }
        }
    }
}
