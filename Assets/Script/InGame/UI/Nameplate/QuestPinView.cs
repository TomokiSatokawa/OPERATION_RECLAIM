using TMPro;
using UnityEngine;

namespace InGame.UI
{

    public class QuestPinView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _distanceText;
        [SerializeField] private RectTransform _rect;

        public RectTransform Rect => _rect;
        public Vector3 Pos { get; private set; }

        public void Initialize(Vector3 pos)
        {
            Pos = pos;
        }

        public void UpdateDistance(float distance)
        {
            _distanceText.text = distance.ToString("N0") + "m";
        }
    }
}