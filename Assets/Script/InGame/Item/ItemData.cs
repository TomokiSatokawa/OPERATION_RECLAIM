using UnityEngine;

namespace InGame.Item
{

    [CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
    public class ItemData : ScriptableObject
    {
        [SerializeField] private string _name;
        [SerializeField] private Sprite _image;
        [SerializeField] private ItemBase _prefab;

        public string Name => _name;
        public Sprite Image => _image;
        public ItemBase Prefab => _prefab;
    }
}