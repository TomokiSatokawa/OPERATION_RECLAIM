using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace InGame.Item
{
    /// <summary>
    /// 投げたアイテムに飛行状態を反映し、着地時に固有の処理を呼び出す。
    /// </summary>
    public abstract class ItemBase : MonoBehaviour
    {
        [SerializeField] private SphereCollider _collider;
        [SerializeField] private float _spinSpeed = 540f;

        private ItemFlight _flight;
        private float _landedTime;

        internal float Radius
        {
            get
            {
                if (_collider == null)
                    return 0f;

                Vector3 scale = _collider.transform.lossyScale;
                return _collider.radius * Mathf.Max(scale.x, Mathf.Max(scale.y, scale.z));
            }
        }

        private void Update()
        {
            if (_flight == null || _flight.HasLanded)
                return;

            float deltaTime = GameTimer.DeltaTime;
            _flight.Advance(deltaTime);
            transform.position = _flight.Position;
            transform.Rotate(Vector3.right, _spinSpeed * deltaTime);

            if (_flight.HasLanded)
                Landed();
        }

        internal void Throw(Vector3 velocity, int layers)
        {
            if (_flight != null)
            {
                Debug.LogError($"[Item] すでに投げたアイテムです。Item={name}", this);
                return;
            }

            _flight = new ItemFlight(transform.position, velocity, Radius, layers);
        }

        private void Landed()
        {
            _landedTime = Time.time;
            OnLanded();
        }

        /// <summary>
        /// 跳ね返りが終わり、着地位置が確定したときに一度だけ呼ばれる。
        /// </summary>
        protected abstract void OnLanded();
    }
}
