using InGame.Item;
using UnityEngine;
using UnityEngine.UI;

namespace InGame.UI.Item
{
    public class ItemView : MonoBehaviour
    {
        [SerializeField] private Image _image;

        public ItemData Data { get; private set; }

        public void Initialize(ItemData data)
        {
            Data = data;
            _image.sprite = data.Image;
        }
    }
}