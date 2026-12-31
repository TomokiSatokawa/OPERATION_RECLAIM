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
            effect.gameObject.AddComponent<SmokeOcclusion>()
                .Initialize(effect.GetComponentInChildren<SphereCollider>(true));
            var main = effect.main;
            main.startLifetime = _lifeTime;

            // 煙の Stop Action（Destroy）で、視界判定と投擲物も同時に破棄する。
            transform.SetParent(effect.transform, worldPositionStays: true);
        }
    }
}
