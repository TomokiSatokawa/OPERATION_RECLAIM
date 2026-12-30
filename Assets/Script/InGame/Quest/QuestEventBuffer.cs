using System.Collections.Generic;

namespace InGame.Quest
{
    /// <summary>
    /// 先のクエストに対応するイベント発生数を保留するクラス
    /// </summary>
    public sealed class QuestEventBuffer
    {
        private readonly Dictionary<QuestCompleteEvent, int> _eventCounts = new();

        public void Record(QuestCompleteEvent questEvent)
        {
            _eventCounts.TryGetValue(questEvent, out int count);
            _eventCounts[questEvent] = count + 1;
        }

        public int Consume(QuestCompleteEvent questEvent, int maxCount)
        {
            if (maxCount <= 0 || !_eventCounts.TryGetValue(questEvent, out int count)) return 0;

            int consumedCount = count < maxCount ? count : maxCount;
            int remainingCount = count - consumedCount;
            if (remainingCount == 0)
                _eventCounts.Remove(questEvent);
            else
                _eventCounts[questEvent] = remainingCount;

            return consumedCount;
        }
    }
}
