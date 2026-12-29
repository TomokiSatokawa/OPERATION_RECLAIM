using System.Collections.Generic;
using UnityEngine;

namespace InGame.Item
{
    /// <summary>
    /// 登録されたアイテムカメラから指定範囲内で最も近いものを選ぶ。
    /// </summary>
    internal sealed class ItemCameraSelector
    {
        private readonly List<Camera> _cameras = new();
        private float _rangeSquared;

        public void SetRange(float range)
        {
            _rangeSquared = range * range;
        }

        public bool TryRegister(Camera camera)
        {
            if (_cameras.Contains(camera))
                return false;

            _cameras.Add(camera);
            return true;
        }

        public void Unregister(Camera camera)
        {
            _cameras.Remove(camera);
        }

        public Camera FindNearest(Vector3 playerPosition)
        {
            Camera nearestCamera = null;
            float nearestDistanceSquared = _rangeSquared;

            // 破棄済みの要素を削除しながら逆順に調べ、同距離なら先に登録したカメラを優先する。
            for (int i = _cameras.Count - 1; i >= 0; i--)
            {
                Camera camera = _cameras[i];
                if (camera == null)
                {
                    _cameras.RemoveAt(i);
                    continue;
                }

                float distanceSquared = (camera.transform.position - playerPosition).sqrMagnitude;
                if (distanceSquared > nearestDistanceSquared)
                    continue;

                nearestCamera = camera;
                nearestDistanceSquared = distanceSquared;
            }

            return nearestCamera;
        }
    }
}
