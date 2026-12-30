using InGame.Common;
using UnityEngine;

namespace InGame.Stage
{
    /// <summary>
    /// レーザーの線分付近に生存中の敵がいるかを判定します。
    /// </summary>
    public static class EnemyLaserProximity
    {
        private const float CharacterCenterHeight = 1f;

        public static bool IsEnemyNear(Vector3 start, Vector3 end, float distance)
        {
            var enemies = TeamUnitDatabase.GetUnit(TeamType.Enemy);
            Vector3 segment = end - start;
            float segmentLengthSquared = segment.sqrMagnitude;
            float distanceSquared = distance * distance;

            foreach (CharacterContext enemy in enemies)
            {
                if (enemy == null || !enemy.isActiveAndEnabled ||
                    (enemy.HealthControl != null && enemy.HealthControl.IsDie))
                    continue;

                Vector3 center = enemy.transform.position + Vector3.up * CharacterCenterHeight;
                float position = segmentLengthSquared > Mathf.Epsilon
                    ? Mathf.Clamp01(Vector3.Dot(center - start, segment) / segmentLengthSquared)
                    : 0f;
                Vector3 nearest = start + segment * position;
                if ((center - nearest).sqrMagnitude <= distanceSquared)
                    return true;
            }

            return false;
        }
    }
}
