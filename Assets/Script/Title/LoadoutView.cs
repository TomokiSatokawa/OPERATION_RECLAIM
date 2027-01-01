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
        [SerializeField] private LoadoutRowView[] _rows;
        [SerializeField] private LoadoutRowView _selected;
        [SerializeField] private TMP_Text _total;
        [SerializeField] private TMP_Text _description;
        [SerializeField] private Image[] _segments;
        [SerializeField] private Color _filledColor;
        [SerializeField] private Color _emptyColor;

        private readonly ItemLoadout _loadout = new ItemLoadout();

        private void Awake()
        {
            if (_rows == null || _rows.Length != _loadout.ItemTypes ||
                Array.Exists(_rows, row => !row || !row.IsConfigured) ||
                Array.IndexOf(_rows, _selected) < 0 || !_total || !_description ||
                _segments == null || _segments.Length != ItemLoadout.Capacity ||
                Array.Exists(_segments, segment => !segment))
            {
                Debug.LogError($"[Title] 持ち込み画面の設定不正: 行数={_rows?.Length}, ゲージ数={_segments?.Length}", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            foreach (LoadoutRowView row in _rows)
            {
                row.Hovered += Select;
                row.Increased += Increase;
                row.Decreased += Decrease;
            }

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

        private void Refresh()
        {
            bool canAdd = _loadout.Total < ItemLoadout.Capacity;
            for (int i = 0; i < _rows.Length; i++)
                _rows[i].Display(_loadout[i], canAdd, _rows[i] == _selected);

            for (int i = 0; i < _segments.Length; i++)
                _segments[i].color = i < _loadout.Total ? _filledColor : _emptyColor;

            _total.text = $"{_loadout.Total} / {ItemLoadout.Capacity}";
            _description.text = _selected.Description;
        }

        private void Select(LoadoutRowView row)
        {
            _selected = row;
            Refresh();
        }

        private void Increase(LoadoutRowView row)
        {
            _loadout.Increase(Array.IndexOf(_rows, row));
            Select(row);
        }

        private void Decrease(LoadoutRowView row)
        {
            _loadout.Decrease(Array.IndexOf(_rows, row));
            Select(row);
        }
    }
}
