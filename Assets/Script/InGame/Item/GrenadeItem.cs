using InGame.Common;
using UnityEngine;

namespace InGame.Item
{
    /// <summary>
    /// グレネードの着地時に爆発を再生し、範囲内の対象にダメージを与える。
    /// </summary>
    public class GrenadeItem : ItemBase
    {
        [SerializeField] private GameObject _effect;
        [SerializeField] private CharacterContext _characterContext;
        [SerializeField] private LayerMask _targetLayer;
        [SerializeField, Tooltip("所属なしの対象だけを追加で判定するレイヤー")]
        private LayerMask _neutralTargetLayers;
        [SerializeField] private float _radius;
        [SerializeField] private int _damageAmount;

        protected override void OnLanded()
        {
            Instantiate(_effect, transform.position, Quaternion.identity);
            Destroy(gameObject);

            if (_characterContext == null)
            {
                Debug.LogError("[Item] グレネードの攻撃元が未設定です。", this);
                return;
            }

            int layers = _targetLayer.value | _neutralTargetLayers.value;
            foreach (Collider hit in Physics.OverlapSphere(transform.position, _radius, layers))
            {
                if (!hit.transform.root.TryGetComponent(out IDamageable target))
                    continue;

                bool isTargetLayer = (_targetLayer.value & (1 << hit.gameObject.layer)) != 0;
                if (!isTargetLayer && target.Team != TeamType.None)
                    continue;

                if (DamageRules.CanDamage(_characterContext.TeamType, target.Team))
                    target.Damage(_characterContext, _damageAmount);
            }
        }
    }
}
