using CoreKit.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
        [SerializeField] private GameObject _slider;
        [SerializeField] private Image _progressImage;
        [SerializeField] private TextMeshProUGUI _distanceText;

        private bool _missingReferencesReported;
        private bool _isCountQuest;
        private bool _isPinEnabled;

        public void SetQuest(QuestData data)
        {
            if (!HasValidReferences()) return;

            if (data == null)
            {
                _slider.SetActive(false);
                _distanceText.gameObject.SetActive(false);
                _panel.OnHidden();
                return;
            }

            _panel.OnActive();
            _titleText.text = data.Title;
            _mainText.text = data.MainText;
            _isCountQuest = data.IsCountQuest && data.RequiredCount > 1;
            _isPinEnabled = data.IsPinEnabled;
            _distanceText.gameObject.SetActive(_isCountQuest || _isPinEnabled);
        }

        public void SetProgress(bool showProgress, float progress, float distance, int count, int requiredCount)
        {
            if (!HasValidReferences()) return;

            _slider.SetActive(showProgress);
            if (showProgress) _progressImage.fillAmount = progress;
            if (!_distanceText.gameObject.activeSelf) return;

            if (_isCountQuest && _isPinEnabled)
                _distanceText.text = $"{count}/{requiredCount}  残り {Mathf.CeilToInt(distance)} m";
            else if (_isCountQuest)
                _distanceText.text = $"{count}/{requiredCount}";
            else if (_isPinEnabled)
                _distanceText.text = $"残り {Mathf.CeilToInt(distance)} m";
        }

        private bool HasValidReferences()
        {
            if (_panel != null && _titleText != null && _mainText != null &&
                _slider != null && _progressImage != null && _distanceText != null) return true;

            if (!_missingReferencesReported)
            {
                Debug.LogError("[Quest] Quest UIの参照が設定されていません。", this);
                _missingReferencesReported = true;
            }

            return false;
        }
    }
}
