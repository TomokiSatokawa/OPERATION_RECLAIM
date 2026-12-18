using UnityEngine;

namespace InGame.Player.Rifle
{
    /// <summary>銃口の位置ずれを考慮して射撃目標へ向くピボット回転を計算するクラス</summary>
    public static class MuzzleAimRotation
    {
        public static Quaternion Calculate(Vector3 pivotPosition, Quaternion pivotRotation,
            Vector3 muzzlePosition, Vector3 muzzleDirection, Vector3 target,
            float minimumTrackingDistance = 0f, float maximumTrackingAngle = 180f)
        {
            Vector3 targetOffset = target - pivotPosition;
            float minimumDistance = Mathf.Max(0f, minimumTrackingDistance);
            if (targetOffset.sqrMagnitude <= minimumDistance * minimumDistance)
                return pivotRotation;

            Vector3 muzzleOffset = muzzlePosition - pivotPosition;
            float forwardOffset = Vector3.Dot(muzzleOffset, muzzleDirection);
            float perpendicularSquared = Mathf.Max(0f, muzzleOffset.sqrMagnitude - forwardOffset * forwardOffset);
            // The rotated muzzle ray must intersect the sphere whose radius is the target distance.
            float rayDistance = Mathf.Sqrt(Mathf.Max(0f, targetOffset.sqrMagnitude - perpendicularSquared)) - forwardOffset;
            Vector3 aimOffset = muzzleOffset + muzzleDirection * Mathf.Max(0f, rayDistance);
            if (targetOffset.sqrMagnitude <= Mathf.Epsilon || aimOffset.sqrMagnitude <= Mathf.Epsilon)
                return pivotRotation;
            Quaternion correction = Quaternion.FromToRotation(aimOffset, targetOffset);
            if (Quaternion.Angle(Quaternion.identity, correction) > maximumTrackingAngle)
                return pivotRotation;

            return correction * pivotRotation;
        }
    }
}
