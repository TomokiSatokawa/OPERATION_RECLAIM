using UnityEngine;

namespace InGame.Stage
{

    /// <summary>
    /// レーザーの解除要求を受け付ける基底クラス。
    /// </summary>
    public abstract class LaserBase : MonoBehaviour
    {
        public abstract void RegisterDeactivation(object owner);

        public abstract void UnregisterDeactivation(object owner);
    }
}
