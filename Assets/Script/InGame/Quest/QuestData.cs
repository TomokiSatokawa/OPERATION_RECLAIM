using UnityEngine;

namespace InGame.Quest
{
    /// <summary>
    /// クエストの表示内容と完了条件を保持するクラス
    /// </summary>
    [CreateAssetMenu(fileName = "QuestData", menuName = "Scriptable Objects/QuestData")]
    public class QuestData : ScriptableObject
    {
        [SerializeField] private string _title;
        [SerializeField,TextArea] private string _mainText;
        [SerializeField] private Vector3 _position;
        [SerializeField] private QuestCompleteEvent _completeEvent;
        [SerializeField, Min(1)] private int _requiredCount = 1;
        [SerializeField] private bool _isPinEnabled;

        public string Title => _title;
        public string MainText => _mainText;
        public Vector3 Position => _position;
        public QuestCompleteEvent CompleteEvent => _completeEvent;
        public int RequiredCount => Mathf.Max(1, _requiredCount);
        public bool IsPinEnabled => _isPinEnabled;
        public bool IsCountQuest
        {
            get
            {
                switch (_completeEvent)
                {
                    case QuestCompleteEvent.Crouch:
                    case QuestCompleteEvent.Attack:
                    case QuestCompleteEvent.Reload:
                    case QuestCompleteEvent.Interact:
                    case QuestCompleteEvent.CommandWindowOpened:
                    case QuestCompleteEvent.AllySelected:
                    case QuestCompleteEvent.CommandSelected:
                    case QuestCompleteEvent.DestinationSelected:
                        return true;
                    default:
                        return false;
                }
            }
        }
    }
}
