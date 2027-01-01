using System.Collections.Generic;
using CoreKit.UI;
using CoreKit.UI.Selector;
using DG.Tweening;
using InGame.Item;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace InGame.UI.Item
{
    /// <summary>
    /// アイテム一覧の生成と選択枠・表示順の更新を担当する。
    /// </summary>
    public class ItemList : ScrollViewBase
    {
        [FormerlySerializedAs("_itemDatas")]
        [SerializeField] private ItemData[] _items;
        [SerializeField] private ItemView _prefab;
        [SerializeField, Min(0f)] private float _expandDuration = 0.2f;
        [SerializeField, Min(0f)] private float _expandInterval = 0.045f;
        [SerializeField, Min(0f)] private float _collapseDuration = 0.18f;
        [SerializeField, Min(0f)] private float _returnDuration = 0.13f;
        [SerializeField, Min(0f)] private float _highlightDuration = 0.12f;
        [SerializeField, Min(1f)] private float _highlightScale = 1.12f;

        private readonly List<ItemView> _views = new();
        private SingleSelectionController<ItemView> _selector;
        private Sequence _transition;

        public ItemData SelectedItem => _selector?.CurrentSelect?.Data;

        private void OnDisable()
        {
            FinishTransition();
        }

        private void OnDestroy()
        {
            _selector?.Dispose();
        }

        internal ItemSelection Initialize(ItemData initialItem)
        {
            if (Content == null || _prefab == null || _items == null || _items.Length == 0)
            {
                Debug.LogError($"[Item] 一覧の設定が不正です。Content={Content}, Prefab={_prefab}, 件数={_items?.Length}", this);
                return null;
            }

            FinishTransition();
            _selector?.Dispose();
            DeleteChildren();
            _views.Clear();

            CreateViews();
            if (_views.Count == 0)
                return null;

            int index = _views.FindIndex(view => view.Data == initialItem);
            if (index < 0)
            {
                Debug.LogError($"[Item] 初期アイテムが一覧にないため先頭を選択します。指定値={initialItem}", this);
                index = 0;
            }

            _selector = new SingleSelectionController<ItemView>(_views.ToArray(), index);
            ShowSelectedOnly();
            return new ItemSelection(_views.Count, index);
        }

        internal void Highlight(int index)
        {
            ItemView previous = _selector.CurrentSelect;
            _selector.SetSelect(index);
            if (previous == _selector.CurrentSelect)
                return;

            previous.AnimateScale(1f, _highlightDuration);
            _selector.CurrentSelect.AnimateScale(_highlightScale, _highlightDuration);
        }

        internal void Expand()
        {
            FinishTransition();
            // 収納完了は親の無効化中にも呼ばれるため、並び順は展開時に整える。
            foreach (ItemView view in _views)
            {
                view.transform.SetAsLastSibling();
                view.gameObject.SetActive(true);
            }

            _selector.CurrentSelect.transform.SetAsFirstSibling();

            if (_views.Count <= 1 || _expandDuration <= 0f)
                return;

            LayoutRebuilder.ForceRebuildLayoutImmediate(Content);
            float startX = _selector.CurrentSelect.transform.localPosition.x;
            _transition = DOTween.Sequence().OnKill(() => _transition = null);
            foreach (ItemView view in _views)
            {
                if (view == _selector.CurrentSelect)
                    continue;

                int order = view.transform.GetSiblingIndex() - 1;
                float offsetX = startX - view.transform.localPosition.x;
                _transition.Insert(order * _expandInterval, view.CreateExpansion(offsetX, _expandDuration));
            }
        }

        internal void Collapse(int index, bool animate)
        {
            // 展開途中なら、現在の表示位置からそのまま収納する。
            _transition?.Kill();
            _selector.SetSelect(index);
            if (!animate || !isActiveAndEnabled || _views.Count <= 1 || _collapseDuration <= 0f)
            {
                ShowSelectedOnly();
                return;
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(Content);
            ItemView selected = _selector.CurrentSelect;
            float targetX = selected.DisplayX;
            float homeX = Content.GetChild(0).localPosition.x;
            _transition = DOTween.Sequence().OnKill(() => _transition = null);
            foreach (ItemView view in _views)
            {
                float offset = targetX - view.transform.localPosition.x;
                _transition.Join(view.CreateCollapse(offset, view == selected, _collapseDuration));
            }

            if (_returnDuration > 0f && !Mathf.Approximately(targetX, homeX))
                _transition.Append(selected.CreateReturn(homeX - selected.transform.localPosition.x, _returnDuration));

            _transition.OnComplete(ShowSelectedOnly);
        }

        private void ShowSelectedOnly()
        {
            ItemView selected = _selector.CurrentSelect;
            foreach (ItemView view in _views)
            {
                view.ResetVisuals();
                view.gameObject.SetActive(view == selected);
            }
        }

        private void FinishTransition()
        {
            _transition?.Kill(complete: true);
        }

        private void CreateViews()
        {
            foreach (ItemData item in _items)
            {
                if (item == null)
                {
                    Debug.LogError("[Item] 一覧に未設定のアイテムがあります。", this);
                    continue;
                }

                ItemView view = InstantiateContent(_prefab);
                view.Initialize(item);
                view.name = $"ItemView {item.Name}";
                _views.Add(view);
            }
        }
    }
}
