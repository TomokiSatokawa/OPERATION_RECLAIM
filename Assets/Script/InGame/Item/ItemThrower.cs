using System;
using UnityEngine;

namespace InGame.Item
{
    /// <summary>
    /// 肩からの投げ出し位置と照準に合わせた初速を決め、選択中のアイテムを生成する。
    /// </summary>
    [Serializable]
    internal sealed class ItemThrower
    {
        [SerializeField] private Transform _shoulder;
        [SerializeField] private Transform _aimCamera;
        [SerializeField] private ItemCameraSwitcher _cameraSwitcher;
        [SerializeField] private Vector3 _releaseOffset = new(0.18f, 0.08f, 0.32f);
        [SerializeField, Min(0.1f)] private float _throwSpeed = 11f;
        [SerializeField, Min(0f)] private float _liftSpeed = 3.8f;

        public void Throw(ItemData item, Transform player)
        {
            if (!TryGetLaunch(item, player, out Vector3 release, out Vector3 velocity, out int layers, true))
                return;

            ItemBase instance = UnityEngine.Object.Instantiate(item.Prefab, release, player.rotation);
            if (instance is CameraItem cameraItem)
                cameraItem.Initialize(_cameraSwitcher);

            instance.Throw(velocity, layers);
        }

        public bool TryGetLaunch(ItemData item, Transform player, out Vector3 release,
            out Vector3 velocity, out int layers, bool logErrors = false)
        {
            release = default;
            velocity = default;
            layers = default;
            if (item == null || item.Prefab == null || player == null)
            {
                if (logErrors)
                    Debug.LogError($"[Item] 投擲対象が未設定です。Item={item}, Player={player}", player);

                return false;
            }

            float radius = item.Prefab.Radius;
            if (_shoulder == null || _aimCamera == null || _throwSpeed <= 0f || radius <= 0f)
            {
                if (logErrors)
                    Debug.LogError($"[Item] 投擲設定が不正です。肩={_shoulder}, カメラ={_aimCamera}, 速度={_throwSpeed}, 半径={radius}", player);

                return false;
            }

            layers = Physics.DefaultRaycastLayers & ~(1 << player.gameObject.layer);
            release = GetReleasePosition(player, radius, layers);
            velocity = GetLaunchVelocity(release, layers);
            return true;
        }

        private Vector3 GetReleasePosition(Transform player, float radius, int layers)
        {
            // 肩が壁に入り込んだ姿勢でも、胴体から壁を越えて生成しない。
            Vector3 origin = player.position;
            origin.y = _shoulder.position.y;
            Vector3 release = _shoulder.position + player.rotation * _releaseOffset;
            Vector3 offset = release - origin;
            if (Physics.SphereCast(origin, radius, offset.normalized, out RaycastHit hit,
                offset.magnitude, layers, QueryTriggerInteraction.Ignore))
                return origin + offset.normalized * hit.distance + hit.normal * ItemFlight.SkinWidth;

            return release;
        }

        private Vector3 GetLaunchVelocity(Vector3 release, int layers)
        {
            // 三人称カメラと肩の視差を補正し、近くを狙ったときは山なりの高さを抑える。
            var aim = new Ray(_aimCamera.position, _aimCamera.forward);
            float gravity = -Physics.gravity.y;
            if (gravity <= 0f || _liftSpeed <= 0f)
                return aim.direction * _throwSpeed;

            float depth = Mathf.Max(0f, Vector3.Dot(release - aim.origin, aim.direction));
            // 壁が視線と肩の間隔より近い場合は、真横へ投げずにカメラ前方を狙う。
            float parallax = Mathf.Abs(Vector3.Dot(release - aim.origin, _aimCamera.right));
            float range = 2f * _throwSpeed * _liftSpeed / gravity;
            Vector3 target = aim.GetPoint(depth + range);
            if (Physics.Raycast(aim, out RaycastHit hit, depth + range, layers, QueryTriggerInteraction.Ignore)
                && hit.distance > depth + parallax)
                target = hit.point;

            Vector3 offset = target - release;
            float lift = Mathf.Min(_liftSpeed, gravity * offset.magnitude / (2f * _throwSpeed));
            return offset.normalized * _throwSpeed + Vector3.up * lift;
        }
    }
}
