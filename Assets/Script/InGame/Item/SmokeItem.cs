using UnityEngine;

namespace InGame.Item
{
    /// <summary>
    /// スモークの着地位置に煙のエフェクトを生成する。
    /// </summary>
    public class SmokeItem : ItemBase
    {
        [SerializeField] private ParticleSystem _smokeEffectPrefab;
        [SerializeField] private float _lifeTime;

        protected override void OnLanded()
        {
            if (_smokeEffectPrefab == null)
            {
                Debug.LogError($"[Item] 煙のエフェクトが未設定です。Item={name}", this);
                return;
            }

            var effect = Instantiate(_smokeEffectPrefab, transform.position, Quaternion.identity);

            Destroy(this.gameObject, _lifeTime);
            Destroy(effect, _lifeTime);
        }
    }
}
