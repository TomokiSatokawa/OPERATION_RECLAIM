using System;
using CoreKit.UI.Selector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Title
{

    public class DifficultyButtonView : MonoBehaviour,ISelectable<DifficultyButtonView>
    {
        [SerializeField] private Button _button;
        [SerializeField] private TextMeshProUGUI _starts;
        [SerializeField] private TextMeshProUGUI _label;
        [SerializeField] private GameObject _highlight;

        public event Action<DifficultyButtonView> OnClick;

        public DifficultyData Data {  get; private set; }

        public void Initialize(DifficultyData data)
        {
            _starts.text = data.Star;
            _label.text = data.Name;

            Data = data;

            _button.onClick.AddListener(() => OnClick.Invoke(this));
        }

        public void OnDeselect()
        {
            _highlight.gameObject.SetActive(false);
        }

        public void OnSelect()
        {
            _highlight.gameObject.SetActive(true);
        }
    }
}
