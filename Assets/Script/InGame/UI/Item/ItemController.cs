using System;
using InGame.UI.Item;
using UnityEngine;
using UnityEngine.Serialization;

namespace InGame.Item
{
    /// <summary>
    /// アイテムボタンとホイールの入力を一覧の操作に変換する。
    /// </summary>
    public class ItemController : MonoBehaviour
    {
        private const float ListCloseDelay = 0.5f;
        private const float PreviewHoldDelay = 0.2f;

        [SerializeField] private ItemList _itemList;
        [FormerlySerializedAs("_startSelectItem")]
        [SerializeField] private ItemData _initialItem;
        [FormerlySerializedAs("_scollSpeed")]
        [FormerlySerializedAs("_scrollSpeed")]
        [SerializeField] private float _scrollSensitivity = 1f;
        [SerializeField] private ItemThrower _thrower = new();

        private readonly ItemTrajectoryPreview _preview = new();
        private float? _pressedAt;
        private float _lastScrollTime;
        private ItemSelection _selection;

        public event Action<ItemData> UseRequested;

        private void Start()
        {
            if (_itemList == null)
            {
                Debug.LogError("[Item] ItemList が設定されていません。", this);
                enabled = false;
                return;
            }

            _selection = _itemList.Initialize(_initialItem);
            enabled = _selection != null;
        }

        private void Update()
        {
            float scroll = InputService.UI.ScrollWheel.Value.y * _scrollSensitivity;
            if (scroll != 0f)
            {
                if (!_selection.IsOpen)
                {
                    _selection.Open();
                    _itemList.Expand();
                }

                _lastScrollTime = Time.time;
                if (_selection.TryMove(scroll))
                    _itemList.Highlight(_selection.HighlightedItemIndex);
            }

            UpdateThrowInput();

            if (_selection.IsOpen && Time.time - _lastScrollTime >= ListCloseDelay)
                CloseList(true);
        }

        private void OnDisable()
        {
            _pressedAt = null;
            _preview.Hide();
            CancelInput();
        }

        private void OnDestroy()
        {
            _preview.Dispose();
        }

        private void UpdateThrowInput()
        {
            if (InputService.Player.Item.Down)
                _pressedAt = Time.time;

            if (!_pressedAt.HasValue)
                return;

            if (InputService.Player.Item.Key && Time.time - _pressedAt.Value >= PreviewHoldDelay)
            {
                if (_thrower.TryGetLaunch(_itemList.SelectedItem, transform,
                    out Vector3 release, out Vector3 velocity, out int layers))
                {
                    _preview.Show(release, velocity, _itemList.SelectedItem.Prefab.Radius, layers);
                }
                else
                {
                    _preview.Hide();
                }
            }

            if (InputService.Player.Item.Up)
            {
                _pressedAt = null;
                _preview.Hide();
                if (_selection.IsOpen)
                    CloseList(true);

                UseSelectedItem();
            }
            else if (!InputService.Player.Item.Key)
            {
                _pressedAt = null;
                _preview.Hide();
            }
        }

        private void UseSelectedItem()
        {
            ItemData selected = _itemList.SelectedItem;
            UseRequested?.Invoke(selected);
            _thrower.Throw(selected, transform);
        }

        private void CancelInput()
        {
            if (_selection != null && _selection.IsOpen)
                CloseList(false);
        }

        private void CloseList(bool confirm)
        {
            _selection.Close(confirm);
            if (_itemList != null)
                _itemList.Collapse(_selection.HighlightedItemIndex, animate: confirm);
        }
    }

    /// <summary>
    /// 確定したアイテムを先頭に置いた表示順で選択候補を管理する。
    /// </summary>
    internal sealed class ItemSelection
    {
        private readonly int _count;
        private int _confirmedIndex;
        private int _displayIndex;
        private float _scrollAmount;

        public bool IsOpen { get; private set; }
        public int HighlightedItemIndex
        {
            get
            {
                if (_displayIndex == 0)
                    return _confirmedIndex;

                // 先頭に移した項目より前の項目だけ、表示位置が右に1つずれる。
                return _displayIndex <= _confirmedIndex ? _displayIndex - 1 : _displayIndex;
            }
        }

        public ItemSelection(int count, int selectedIndex)
        {
            _count = count;
            _confirmedIndex = selectedIndex;
        }

        public void Open()
        {
            IsOpen = true;
        }

        public bool TryMove(float scroll)
        {
            if (!IsOpen || scroll == 0f)
                return false;

            _scrollAmount += scroll;
            if (Math.Abs(_scrollAmount) < 1f)
                return false;

            // ホイールの出力が大きい環境でも、1フレームに1項目まで移動する。
            int next = (_displayIndex + Math.Sign(_scrollAmount) + _count) % _count;
            _scrollAmount = 0f;
            if (next == _displayIndex)
                return false;

            _displayIndex = next;
            return true;
        }

        public void Close(bool confirm)
        {
            if (confirm)
                _confirmedIndex = HighlightedItemIndex;

            _scrollAmount = 0f;
            _displayIndex = 0;
            IsOpen = false;
        }
    }
}
