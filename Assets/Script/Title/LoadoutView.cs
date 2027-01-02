using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Title
{
    /// <summary>
    /// 持ち込み画面の各行と合計ゲージ、選択中の説明を同期する。
    /// </summary>
    public sealed class LoadoutView : MonoBehaviour
    {
        [SerializeField] private TitlePanelNavigator _navigator;
        [SerializeField] private LoadoutRowView[]  _rows;
        [SerializeField] private LoadoutRowView _selected;
        [SerializeField] private TMP_Text _total;
        [SerializeField] private TMP_Text _description;
        [SerializeField] private Image[] _segments;
        [SerializeField] private Color _filledColor;
        [SerializeField] private Color _emptyColor;

       [SerializeField ] private ItemLoadout _loadout = new ();

        private void OnEnable()
        {
            foreach (LoadoutRowView row in _rows)
            {
                row.Hovered += Select;
                row.Increased += Increase;
                row.Decreased += Decrease;
            }

            _loadout.Initialize();
            Refresh();
        }

        private void OnDisable()
        {
            foreach (LoadoutRowView row in _rows)
            {
                if (!row)
                    continue;

                row.Hovered -= Select;
                row.Increased -= Increase;
                row.Decreased -= Decrease;
            }
        }

        public void OnActive()
        {
            _navigator.NavigateTo(TitlePanelType.Loadout);
        }

        private void Refresh()
        {
            bool canAdd = _loadout.Total < _loadout.Capacity;
            for (int i = 0; i < _rows.Length; i++)
            {
                var view = _rows[i];
                view.Display(_loadout[view.Type], canAdd, _rows[i] == _selected);
            }

            for (int i = 0; i < _segments.Length; i++)
                _segments[i].color = i < _loadout.Total ? _filledColor : _emptyColor;

            _total.text = $"{_loadout.Total} / {_loadout.Capacity}";
            _description.text = _selected.Description;
        }

        private void Select(LoadoutRowView row)
        {
            _selected = row;
            Refresh();
        }

        private void Increase(LoadoutRowView row)
        {
            _loadout.Increase(row.Type);
            Select(row);
        }

        private void Decrease(LoadoutRowView row)
        {
            _loadout.Decrease(row.Type );
            Select(row);
        }
    }
}
