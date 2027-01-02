using System.Collections.Generic;
using CoreKit.UI;
using CoreKit.UI.Selector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Title
{
    /// <summary>
    /// タイトルの難易度パネルの開閉と選択表示を担当する。
    /// </summary>
    public sealed class DifficultySelectionView : ScrollViewBase
    {
        [SerializeField] private TitlePanelNavigator _panelNavigator;
        [SerializeField] private DifficultyButtonView _prefab;
        [SerializeField] private DifficultyData[] _difficultyDatas;
        [SerializeField] private int _startSelectIndex;
        [SerializeField] private Button _backButton;
        [SerializeField] private Button _confirmButton;
        [SerializeField] private TMP_Text _description;

        private readonly DifficultySelection _selection = new DifficultySelection();
        private SingleSelectionController<DifficultyButtonView> _difficultySelect;

        private void Start()
        {
            var clonedView = new List<DifficultyButtonView>();
            foreach (var data in _difficultyDatas)
            {
                var view = InstantiateContent(_prefab);
                view.Initialize(data);
                clonedView.Add(view);
            }

            _difficultySelect = new(clonedView.ToArray(), _startSelectIndex);
        }

        private void OnEnable()
        {
            _backButton.onClick.AddListener(Cancel);
            _confirmButton.onClick.AddListener(Confirm);
        }

        private void OnDisable()
        {
            if (_backButton) _backButton.onClick.RemoveListener(Cancel);
            if (_confirmButton) _confirmButton.onClick.RemoveListener(Confirm);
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

        public void BackDifficulty()
        {
            _panelNavigator.NavigateTo(TitlePanelType.Title);
            _panelNavigator.PushPanel(TitlePanelType.DifficultySelection);
        }
    }

    [System.Serializable]
    public class DifficultyData
    {
        public DifficultyLevel Level;
        public string Name;
        public string Star;
        public string Description;
    }
}
