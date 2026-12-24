using R3;
using UnityEngine;

namespace InGame.Quest
{
    /// <summary>
    /// Questの進行と完了判定を管理するクラス
    /// </summary>
    public class QuestManager : MonoBehaviour
    {
        [SerializeField] private QuestData[] _questDatas;
        [SerializeField] private Transform _player;
        [SerializeField] private float _completeDistance;

        private int _currentIndex;
        private bool _isRunning;
        private readonly ReactiveProperty<QuestData> _onNextQuest = new(null);

        public ReadOnlyReactiveProperty<QuestData> OnNextQuest => _onNextQuest;

        private void Start()
        {
            if (!HasValidConfiguration()) return;

            _isRunning = true;
            StartQuest(0);
        }

        private void Update()
        {
            if (!_isRunning) return;

            QuestData currentQuest = _onNextQuest.Value;
            if (currentQuest == null)
            {
                _isRunning = false;
                return;
            }

            if (_player == null)
            {
                Debug.LogError("[Quest] プレイヤー参照が失われたため、Questを停止します。", this);
                StopQuest();
                return;
            }

            switch (currentQuest.CompleteEvent)
            {
                case QuestCompleteEvent.Distance:
                    if (CheckTargetDistance(currentQuest.Position)) StartQuest(_currentIndex + 1);
                    break;
                default:
                    Debug.LogError($"[Quest] 未対応の完了条件です: {currentQuest.CompleteEvent}", this);
                    StartQuest(_currentIndex + 1);
                    break;
            }
        }

        private bool HasValidConfiguration()
        {
            if (_player == null)
            {
                Debug.LogError("[Quest] プレイヤー参照が設定されていません。", this);
                return false;
            }

            if (_questDatas == null || _questDatas.Length == 0)
            {
                Debug.LogError("[Quest] Questデータが設定されていません。", this);
                return false;
            }

            if (float.IsNaN(_completeDistance) || float.IsInfinity(_completeDistance) || _completeDistance < 0f)
            {
                Debug.LogError($"[Quest] 完了距離が不正です: {_completeDistance}", this);
                return false;
            }

            return true;
        }

        private bool CheckTargetDistance(Vector3 position)
        {
            float completeDistanceSquared = _completeDistance * _completeDistance;
            return (position - _player.position).sqrMagnitude <= completeDistanceSquared;
        }

        private void StartQuest(int index)
        {
            for (int questIndex = index; questIndex < _questDatas.Length; questIndex++)
            {
                QuestData questData = _questDatas[questIndex];
                if (questData == null)
                {
                    Debug.LogError($"[Quest] Questデータが未設定です。index: {questIndex}", this);
                    continue;
                }

                if (questData.CompleteEvent != QuestCompleteEvent.Distance)
                {
                    Debug.LogError($"[Quest] 未対応の完了条件をスキップします。index: {questIndex}, 条件: {questData.CompleteEvent}", this);
                    continue;
                }

                _currentIndex = questIndex;
                _onNextQuest.Value = questData;
                return;
            }

            StopQuest();
        }

        private void StopQuest()
        {
            _isRunning = false;
            _onNextQuest.Value = null;
        }
    }
}
