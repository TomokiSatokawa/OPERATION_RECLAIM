using UnityEngine;

namespace InGame.Item
{

    [CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
    public class ItemData : ScriptableObject
    {
        [SerializeField] private string _name;
        [SerializeField] private Sprite _image;

        public string Name => _name;
        public Sprite Image => _image;
    }
}