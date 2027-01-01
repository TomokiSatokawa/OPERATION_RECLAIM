using UnityEngine;

namespace InGame.Difficulty
{
    [CreateAssetMenu(fileName = "DifficultyData", menuName = "Scriptable Objects/Difficulty/DifficultyData")]
    public class DifficultyData : ScriptableObject
    {
        [SerializeField] private EnemyData[] _enemies;
        [SerializeField] private int _allyCount;
        [SerializeField] private PerceptionData _enemyPerception;
        [SerializeField] private PerceptionData _allyPerception;

        public EnemyData[] Enemies => _enemies;
        public int AllyCount => _allyCount;
        public PerceptionData EnemyPerception => _enemyPerception;
        public PerceptionData AllyPerception => _allyPerception;
    }
}
