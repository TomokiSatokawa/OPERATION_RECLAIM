using InGame.Common;
using UnityEngine;

namespace InGame.Item
{
    /// <summary>
    /// 設置カメラが初めてダメージを受けたときに小爆発を再生して本体を破壊する。
    /// </summary>
    public sealed class ItemCameraDamageReceiver : MonoBehaviour, IDamageable
    {
        private const int InitialHealth = 1;

        [SerializeField] private SphereCollider _hitCollider;
        [SerializeField] private ParticleSystem _explosionPrefab;
        [SerializeField, Min(0.01f)] private float _explosionScale = 0.1f;

        public int HP { get; private set; }
        public TeamType Team => TeamType.None;

        internal void EnableDamage()
        {
            if (_hitCollider == null)
            {
                Debug.LogError("[ItemCamera] 被弾判定用のコライダーが未設定です。", this);
                return;
            }

            // 弾のレイキャストはトリガーを無視するため、着地後に通常の当たり判定に切り替える。
            _hitCollider.isTrigger = false;
            HP = InitialHealth;
        }

        public void Damage(CharacterContext context, int damageAmount)
        {
            if (HP <= 0 || damageAmount <= 0)
                return;

            HP = 0;
            _hitCollider.enabled = false;
            Destroy(gameObject);

            if (_explosionPrefab == null)
            {
                Debug.LogError("[ItemCamera] 破壊時の爆発エフェクトが未設定です。", this);
                return;
            }

            ParticleSystem explosion = Instantiate(_explosionPrefab, transform.position, Quaternion.identity);
            explosion.transform.localScale *= _explosionScale;
        }
    }
}
