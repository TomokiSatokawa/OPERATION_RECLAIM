using UnityEngine;

namespace InGame.Quest
{
    [CreateAssetMenu(fileName = "QuestData", menuName = "Scriptable Objects/QuestData")]
    public class QuestData : ScriptableObject
    {
        [SerializeField] private string _title;
        [SerializeField] private string _mainText;
        [SerializeField] private Vector3 _position;
        [SerializeField] private QuestCompleteEvent _completeEvent;

        public string Title => _title;
        public string MainText => _mainText;
        public Vector3 Position => _position;
        public QuestCompleteEvent CompleteEvent => _completeEvent;
    }
}