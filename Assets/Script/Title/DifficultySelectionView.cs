using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Title
{
    /// <summary>
    /// タイトルの難易度パネルの開閉と選択表示を担当する。
    /// </summary>
    public sealed class DifficultySelectionView : MonoBehaviour
    {
        [SerializeField] private TitlePanelNavigator _panelNavigator;
        [SerializeField] private Button _openButton;
        [SerializeField] private Button _easyButton;
        [SerializeField] private Button _normalButton;
        [SerializeField] private Button _hardButton;
        [SerializeField] private Button _backButton;
        [SerializeField] private Button _confirmButton;
        [SerializeField] private GameObject _easyHighlight;
        [SerializeField] private GameObject _normalHighlight;
        [SerializeField] private GameObject _hardHighlight;
        [SerializeField] private TMP_Text _description;

        private readonly DifficultySelection _selection = new DifficultySelection();

        private void Awake()
        {
            if (!_openButton || !_easyButton || !_normalButton || !_hardButton ||
                !_backButton || !_confirmButton || !_easyHighlight || !_normalHighlight ||
                !_hardHighlight || !_description)
            {
                Debug.LogError("[Title] 難易度パネルの参照が不足しています。", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            _openButton.onClick.AddListener(Open);
            _easyButton.onClick.AddListener(SelectEasy);
            _normalButton.onClick.AddListener(SelectNormal);
            _hardButton.onClick.AddListener(SelectHard);
            _backButton.onClick.AddListener(Cancel);
            _confirmButton.onClick.AddListener(Confirm);
        }

        private void OnDisable()
        {
            if (_openButton) _openButton.onClick.RemoveListener(Open);
            if (_easyButton) _easyButton.onClick.RemoveListener(SelectEasy);
            if (_normalButton) _normalButton.onClick.RemoveListener(SelectNormal);
            if (_hardButton) _hardButton.onClick.RemoveListener(SelectHard);
            if (_backButton) _backButton.onClick.RemoveListener(Cancel);
            if (_confirmButton) _confirmButton.onClick.RemoveListener(Confirm);
        }

        private void Refresh()
        {
            DifficultyLevel level = _selection.Pending;
            _easyHighlight.SetActive(level == DifficultyLevel.Easy);
            _normalHighlight.SetActive(level == DifficultyLevel.Normal);
            _hardHighlight.SetActive(level == DifficultyLevel.Hard);
            _description.text = level switch
            {
                DifficultyLevel.Easy => "やさしい難易度で遊べます。",
                DifficultyLevel.Hard => "手ごたえのある難易度で遊べます。",
                _ => "標準の難易度で遊べます。"
            };
        }

        private void Open()
        {
            Refresh();
            _panelNavigator.PushPanel(TitlePanelType.DifficultySelection);
        }

        private void SelectEasy() => Select(DifficultyLevel.Easy);
        private void SelectNormal() => Select(DifficultyLevel.Normal);
        private void SelectHard() => Select(DifficultyLevel.Hard);

        private void Select(DifficultyLevel level)
        {
            _selection.Select(level);
            Refresh();
        }

        private void Cancel()
        {
            _selection.Cancel();
            _panelNavigator.PopPanel(TitlePanelType.DifficultySelection);
        }

        private void Confirm()
        {
            _selection.Confirm();
            _panelNavigator.PopPanel(TitlePanelType.DifficultySelection);
        }
    }
}
