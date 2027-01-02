using System.Collections.Generic;
using UnityEngine;
using InGame.Item;
using UnityEngine.Rendering;

namespace Title
{
    /// <summary>
    /// 持ち込み候補の種類別の個数を合計上限の範囲で管理する。
    /// </summary>
    [System.Serializable]
    public sealed class  ItemLoadout
    {
        [SerializeField] private int _capacity = 8;
        [SerializeField] private List<ItemCount> _defaultCount = new();

        [System.Serializable]
        private class ItemCount
        {
            public ItemType Type;
            public int Count;
        }

        private readonly Dictionary<ItemType, int> _counts = new();

        public int Capacity => _capacity;
        public int ItemTypes => _counts.Count;
        public int Total => GetTotal();
        public int this[ItemType type] => _counts[type];

        public void Initialize()
        {
            foreach(var data in _defaultCount)
            {
                _counts.Add(data.Type, data.Count);
            }
        }

        public void Increase(ItemType type)
        {
            if (Total >= _capacity)
                    return;

            _counts[type]++;
        }

        public void Decrease(ItemType type)
        {
            if (_counts[type] <= 0)
                return;

            _counts[type]--;
        }

        private int GetTotal()
        {
            var result = 0;
            foreach(var kv in _counts)
            {
                result += kv.Value;
            }
            return result;
        }
    }
}
