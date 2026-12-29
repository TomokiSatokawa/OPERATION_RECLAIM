using System.Collections;
using UnityEngine;

namespace InGame.Item
{
    /// <summary>
    /// 着地したアイテムカメラを登録し、ゲーム内の使用期限が来たら本体ごと破棄する。
    /// </summary>
    public class CameraItem : ItemBase
    {
        private const float MinimumForwardSquared = 0.0001f;
        private const float DefaultLifetime = 120f;

        [SerializeField] private Camera _camera;
        [SerializeField] private ItemCameraDamageReceiver _damageReceiver;
        [SerializeField] private float _gourdHight;
        [SerializeField, Min(0f)] private float _lifetime = DefaultLifetime;

        private ItemCameraSwitcher _cameraSwitcher;

        private void Awake()
        {
            if (_camera != null)
                _camera.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_cameraSwitcher != null)
                _cameraSwitcher.UnregisterCamera(_camera);
        }

        internal void Initialize(ItemCameraSwitcher cameraSwitcher)
        {
            _cameraSwitcher = cameraSwitcher;
        }

        protected override void OnLanded()
        {
            if (_camera == null || _cameraSwitcher == null || _damageReceiver == null)
            {
                Debug.LogError($"[ItemCamera] 設置できません。Camera={_camera}, Switcher={_cameraSwitcher}, DamageReceiver={_damageReceiver}", this);
                Destroy(gameObject);
                return;
            }

            Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up);
            if (forward.sqrMagnitude > MinimumForwardSquared)
                _camera.transform.rotation = Quaternion.LookRotation(forward, Vector3.up);

            _camera.transform.position += Vector3.up * _gourdHight;
            _damageReceiver.EnableDamage();
            _cameraSwitcher.RegisterCamera(_camera);
            StartCoroutine(DestroyAfterLifetime());
        }

        private IEnumerator DestroyAfterLifetime()
        {
            float remaining = _lifetime;
            while (remaining > 0f)
            {
                yield return null;
                remaining -= GameTimer.DeltaTime;
            }

            Destroy(gameObject);
        }
    }
}
