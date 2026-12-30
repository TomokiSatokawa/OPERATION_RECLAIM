using System;

namespace InGame.Quest
{
    /// <summary>
    /// クエストの操作時間と実行回数を累積するクラス
    /// </summary>
    public sealed class QuestProgress
    {
        private float _duration;
        private float _elapsed;
        private int _requiredCount;
        private int _count;

        public float Normalized { get; private set; }
        public int Count => _count;
        public int RequiredCount => _requiredCount;
        public bool IsComplete => Normalized >= 1f;

        public void Reset(float duration, int requiredCount)
        {
            _duration = duration;
            _requiredCount = Math.Max(1, requiredCount);
            _elapsed = 0f;
            _count = 0;
            Normalized = 0f;
        }

        public void AddTime(float deltaTime)
        {
            _elapsed += Math.Max(0f, deltaTime);
            Normalized = _duration <= 0f ? 1f : Math.Min(1f, _elapsed / _duration);
        }

        public void AddCount()
        {
            AddCount(1);
        }

        public void AddCount(int count)
        {
            _count = (int)Math.Min((long)_count + Math.Max(0, count), _requiredCount);
            Normalized = (float)_count / _requiredCount;
        }
    }
}
