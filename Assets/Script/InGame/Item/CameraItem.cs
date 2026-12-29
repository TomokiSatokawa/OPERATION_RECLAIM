using UnityEngine;

namespace InGame.Item
{
    public class CameraItem : ItemBase
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private ItemCameraDamageReceiver _damageReceiver;
        [SerializeField] private float _gourdHight;
        private void Start()
        {
            _camera.gameObject.SetActive(false);
        }

        protected override void OnLanded()
        {
            var forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up);
            if (forward.sqrMagnitude > 0.0001f)
            {
                _camera.transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
            }

            var pos = _camera.transform.position;
            pos.y += _gourdHight;
            _camera.transform.position = pos;

            _damageReceiver.EnableDamage();
            _camera.gameObject.SetActive(true);
        }
    }
}
