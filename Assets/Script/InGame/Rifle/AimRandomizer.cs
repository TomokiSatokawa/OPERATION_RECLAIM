//AI
using UnityEngine;

namespace InGame.Bot
{
    /// <summary>
    /// 狙う位置にランダムなブレを加える。距離が離れるほどブレが大きくなる。
    /// </summary>
    public class AimRandomizer : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _randomAmount = 0.3f;
        [SerializeField] private bool _useDistanceScale = true;
        [SerializeField, Min(0.01f)] private float _baseDistance = 10f;
        [SerializeField, Min(1f)] private float _maxDistanceScale = 3f;

        /// <summary>
        /// 狙う位置にブレを加えた座標を返す。
        /// </summary>
        /// <param name="targetPos">本来狙う座標</param>
        /// <param name="shooterPos">撃つ側の座標(距離補正用)</param>
        public Vector3 RandomAim(Vector3 targetPos, Vector3 shooterPos)
        {
            var amount = _randomAmount * GetDistanceScale(targetPos, shooterPos);

            // 立方体ではなく球状に散らすことで、斜め方向だけ大きくズレるのを防ぐ
            return targetPos + Random.insideUnitSphere * amount;
        }

        /// <summary>
        /// 距離補正なしで、狙う位置にブレを加えた座標を返す。
        /// </summary>
        public Vector3 RandomAim(Vector3 targetPos)
        {
            return targetPos + Random.insideUnitSphere * _randomAmount;
        }

        private float GetDistanceScale(Vector3 targetPos, Vector3 shooterPos)
        {
            if (!_useDistanceScale) return 1f;

            var distance = Vector3.Distance(targetPos, shooterPos);
            return Mathf.Clamp(distance / _baseDistance, 1f, _maxDistanceScale);
        }
    }
}