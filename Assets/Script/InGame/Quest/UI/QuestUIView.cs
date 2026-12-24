using CoreKit.UI;
using TMPro;
using UnityEngine;

namespace InGame.Quest.UI
{
    /// <summary>
    /// Quest情報を画面に表示するクラス
    /// </summary>
    public class QuestUIView : MonoBehaviour
    {
        [SerializeField] private PanelControl _panel;
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private TextMeshProUGUI _mainText;

        private bool _missingReferencesReported;

        public void SetQuest(QuestData data)
        {
            if (!HasValidReferences()) return;

            if (data == null)
            {
                _panel.OnHidden();
                return;
            }

            _panel.OnActive();
            _titleText.text = data.Title;
            _mainText.text = data.MainText;
        }

        private bool HasValidReferences()
        {
            if (_panel != null && _titleText != null && _mainText != null) return true;

            if (!_missingReferencesReported)
            {
                Debug.LogError("[Quest] Quest UIの参照が設定されていません。", this);
                _missingReferencesReported = true;
            }

            return false;
        }
    }
}
