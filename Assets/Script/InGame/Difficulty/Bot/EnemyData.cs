using UnityEngine;

namespace InGame.Difficulty
{
    [System.Serializable]
    public class EnemyData
    {
        [SerializeField] private string _debugName;
        [SerializeField] private string _patrolGroupID;
        [SerializeField] private bool _isAnnular = false; //ŠÂó
        [SerializeField] private bool _isReverse = false; //‹t

        public string DebugName => _debugName;
        public string PatrolGroupID => _patrolGroupID;
        public bool IsAnnular => _isAnnular;
        public bool IsReverse => _isReverse;
    }
}
