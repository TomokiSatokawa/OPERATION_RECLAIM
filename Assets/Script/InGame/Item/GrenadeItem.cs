using InGame.Common;
using InGame.Item;
using UnityEngine;

namespace InGame.Item
{
    public class GrenadeItem : ItemBase
    {
        [SerializeField] private GameObject _effect;
        [SerializeField] private CharacterContext _characterContext;
        [SerializeField] private LayerMask _targetLayer;
        [SerializeField] private float _radius;
        [SerializeField] private int _damageAmount;
        protected override void OnLanded()
        {
            var effect = Instantiate(_effect,this.transform.position,Quaternion.identity);
            var hits = Physics.OverlapSphere(transform.position, _radius, _targetLayer);

            foreach(var hit in hits)
            {
                if(hit.transform.root.TryGetComponent(out IDamageable damageable))
                {
                    damageable.Damage(_characterContext,_damageAmount);
                }
            }

            Destroy(this.gameObject);
        }
    }
}
