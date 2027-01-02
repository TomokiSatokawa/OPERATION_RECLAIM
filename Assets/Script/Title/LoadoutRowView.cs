using System;
using InGame.Item;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Title
{
    /// <summary>
    /// 持ち込みアイテム一行の表示を更新し、ポインターと増減ボタンの操作を通知する。
    /// </summary>
    public sealed class LoadoutRowView : MonoBehaviour, IPointerEnterHandler
    {
        [SerializeField] private ItemType _type;
        [SerializeField] private Button _minus;
        [SerializeField] private Button _plus;
        [SerializeField] private TMP_Text _count;
        [SerializeField] private GameObject _highlight;
        [SerializeField] private string _description;

        public string Description => _description;
        public bool IsConfigured => _minus && _plus && _count && _highlight;
        public ItemType Type => _type;

        public event Action<LoadoutRowView> Hovered;
        public event Action<LoadoutRowView> Increased;
        public event Action<LoadoutRowView> Decreased;

        private void OnEnable()
        {
            if (!IsConfigured)
            {
                Debug.LogError($"[Title] 持ち込み行の参照不足: {name}", this);
                return;
            }

            _minus.onClick.AddListener(OnMinus);
            _plus.onClick.AddListener(OnPlus);
        }

        private void OnDisable()
        {
            if (_minus) _minus.onClick.RemoveListener(OnMinus);
            if (_plus) _plus.onClick.RemoveListener(OnPlus);
        }

        public void Display(int count, bool canAdd, bool selected)
        {
            _count.text = count.ToString();
            _minus.interactable = count > 0;
            _plus.interactable = canAdd;
            _highlight.SetActive(selected);
        }

        public void OnPointerEnter(PointerEventData eventData) => Hovered?.Invoke(this);
        private void OnMinus() => Decreased?.Invoke(this);
        private void OnPlus() => Increased?.Invoke(this);
    }
}
