using System.Collections.Generic;
using InGame.Bot.Perception;
using InGame.Bot.StateMachine;
using InGame.Common;
using InGame.Difficulty;
using InGame.Enemy.StateMachine;
using InGame.Player;
using InGame.UI.Map;
using InGame.UI.SquadCommand;
using UnityEngine;

namespace InGame.Bot
{

    /// <summary>難易度設定に応じてBotを生成し、味方を表示・指示先へ登録する。</summary>
    public class BotSpawner : MonoBehaviour
    {
        [SerializeField] private DifficultyData _difficultyData;
        [SerializeField] private PerceptionSystem _allyPrefab;
        [SerializeField] private PerceptionSystem _enemyPrefab;
        [SerializeField] private Transform[] _allyPosition;

        [SerializeField] private AllySelector _allySelector;
        [SerializeField] private QuickAllyCommandController _quickCommands;
        [SerializeField] private MapPinManager _allyMapPins;

        private void Start()
        {
            SpawnAlly();
            EnemySpawn();
        }

        public void SpawnAlly()
        {
            for(int i = 0; i < _difficultyData.AllyCount; i++)
            {
                var ally = Instantiate(_allyPrefab, _allyPosition[i].position,Quaternion.identity);
                ally.Initialize(_difficultyData.AllyPerception);
                string name = "Ally" + (i + 1);
                ally.gameObject.name = name;

                if(ally.transform.root.TryGetComponent(out CharacterContext context))
                {
                    context.SetCharacterName(name);
                }

                _allySelector.Add(ally.gameObject.GetComponent<BotStateMachine>());
                if (_quickCommands != null && ally.TryGetComponent(out BotController controller))
                    _quickCommands.RegisterAlly(controller);
                else
                    Debug.LogError($"[BotSpawner] クイック指示の登録先またはBotControllerが未設定です: {name}", this);

                if (_allyMapPins != null)
                    _allyMapPins.RegisterTrackingTarget(ally.transform, name);
                else
                    Debug.LogError($"[BotSpawner] 味方ピンの登録先が未設定です: {name}", this);
            }
        }

        public void EnemySpawn()
        {
            // 今回スポーンした位置の記録（グループをまたいで共有）
            var usedPositions = new List<Vector3>();

            foreach (var enemyData in _difficultyData.Enemies)
            {
                if (!WaypointGroup.WaypointGroupDataBase.TryGetValue(enemyData.PatrolGroupID, out var waypoint))
                {
                    Debug.LogError($"ウェイポイントが見つかりません ID={enemyData.PatrolGroupID}", this);
                    continue;
                }

                if (!TryGetSpawnPosition(waypoint.Points, usedPositions, out var spawnPosition))
                {
                    Debug.LogError($"ウェイポイントが空です ID={enemyData.PatrolGroupID}", waypoint);
                    continue;
                }

                usedPositions.Add(spawnPosition);
                var enemy = Instantiate(_enemyPrefab, spawnPosition, Quaternion.identity);

                enemy.Initialize(_difficultyData.EnemyPerception);
                enemy.gameObject.name = "Enemy_" + enemyData.DebugName;

                if (enemy.transform.root.TryGetComponent(out BotStateMachine stateMachine))
                {
                    stateMachine.SetWaypoint(waypoint);
                }
            }
        }

        /// <summary>
        /// 重なりが少なく、他の敵から一番遠いウェイポイントを選ぶ。同点ならランダム。
        /// </summary>
        private bool TryGetSpawnPosition(IReadOnlyList<Transform> points, List<Vector3> usedPositions, out Vector3 result)
        {
            result = default;
            int bestOverlap = int.MaxValue;
            float bestSqr = -1f;
            int tieCount = 0;

            foreach (var point in points)
            {
                if (point == null) continue;

                int overlap = 0;
                float nearestSqr = float.MaxValue;

                foreach (var used in usedPositions)
                {
                    float sqr = (point.position - used).sqrMagnitude;
                    if (sqr < 0.01f) overlap++;
                    nearestSqr = Mathf.Min(nearestSqr, sqr);
                }

                bool isBetter = overlap < bestOverlap || (overlap == bestOverlap && nearestSqr > bestSqr);
                if (isBetter)
                {
                    bestOverlap = overlap;
                    bestSqr = nearestSqr;
                    tieCount = 1;
                    result = point.position;
                }
                else if (overlap == bestOverlap && nearestSqr == bestSqr)
                {
                    // 同点の候補を均等な確率で選ぶ
                    tieCount++;
                    if (Random.Range(0, tieCount) == 0) result = point.position;
                }
            }

            return tieCount > 0;
        }
    }
}
