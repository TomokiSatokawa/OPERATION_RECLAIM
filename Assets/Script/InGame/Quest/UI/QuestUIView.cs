using CoreKit.UI;
using TMPro;
using UnityEngine;

namespace InGame.Quest.UI
{
    public class QuestUIView : MonoBehaviour
    {
        [SerializeField] private PanelControl _panel;
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private TextMeshProUGUI _mainText;

        public void SetQuest(QuestData data)
        {
            if (data == null)
            {
                _panel.OnHidden();
                return;
            }

            _panel.OnActive();
            _titleText.text = data.Title;
            _mainText.text = data.MainText;
        }
    }
}
