using TMPro;
using UnityEngine;

namespace InGame.UI
{

    public class NameplateControl : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private RectTransform _rect;

        public RectTransform Rect => _rect;

        public void SetName(string name)
        {
            _nameText.text = name;
        }
    }
}
