using UnityEngine;

namespace InGame.Difficulty
{
    [System.Serializable]
    public class EnemyData
    {
        [SerializeField] private string _debugName;
        [SerializeField] private string _patrolGroupID;
        [SerializeField] private bool _isAnnular = false; //ä¬èÛ
        [SerializeField] private bool _isReverse = false; //ãt
    }
}
