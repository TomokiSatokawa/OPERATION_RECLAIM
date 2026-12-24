using R3;
using UnityEngine;

namespace InGame.Quest
{

    public class QuestManager : MonoBehaviour
    {
        [SerializeField] private QuestData[] _questDatas;
        [SerializeField] private Transform _player;
        [SerializeField] private float _completeDistance;

        private int _currentIndex;
        private ReactiveProperty<QuestData> _onNextQuest = new();

        public ReadOnlyReactiveProperty<QuestData> OnNextQuest => _onNextQuest;

        private void Start()
        {
            _currentIndex = 0;
            StartQuest(_currentIndex);
        }

        private void Update()
        {
            switch(_onNextQuest.Value.CompleteEvent)
            {
                case QuestCompleteEvent.Distance:
                    if (CheckTargetDistance(_onNextQuest.Value.Position)) NextQuest();
                    break;
            }    
        }

        private bool CheckTargetDistance(Vector3 pos)
        {
            return (pos - _player.position).sqrMagnitude <= _completeDistance;
        }

        private void NextQuest()
        {
            _currentIndex++;
            StartQuest(_currentIndex);
        }

        private void StartQuest(int index)
        {
            _onNextQuest.Value = _questDatas[index];
        }
    }
}