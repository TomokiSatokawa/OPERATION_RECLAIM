using UnityEngine;

namespace InGame.Stage
{
    /// <summary>
    /// 複数のレーザーに解除要求をまとめて伝えます。
    /// </summary>
    public class LaserGroup : LaserBase
    {
        [SerializeField] private LaserBase[] _lasers;

        public override void RegisterDeactivation(object owner)
        {
            foreach (var laser in _lasers)
            {
                if (laser == null || laser == this)
                    continue;
                laser.RegisterDeactivation(owner);
            }
        }

        public override void UnregisterDeactivation(object owner)
        {
            foreach (var laser in _lasers)
            {

                if (laser == null || laser == this)
                    continue;
                laser.UnregisterDeactivation(owner);
            }
        }
    }
}
