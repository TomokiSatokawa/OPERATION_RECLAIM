using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace InGame.Player.Motion
{
    /// <summary>対応するAnimation Rigging制約を銃のグリップTransformへ結び直すクラス</summary>
    public class TragetFollow : MonoBehaviour
    {
        public void SetTarget(Transform target)
        {
            if (target == null)
            {
                Debug.LogError("[Player] 銃グリップの参照が設定されていません。");
                return;
            }

            bool isBound = BindArmTargets(target);
            isBound |= BindAimTargets(target);

            if (!isBound)
                Debug.LogError($"[Player] 対応するAnimation Rigging制約が見つかりません。target={name}");
        }

        private bool BindArmTargets(Transform target)
        {
            TwoBoneIKConstraint[] constraints = transform.root.GetComponentsInChildren<TwoBoneIKConstraint>();
            bool isBound = false;

            foreach (TwoBoneIKConstraint constraint in constraints)
            {
                if (constraint.transform.root != transform.root || constraint.data.target != transform)
                    continue;

                TwoBoneIKConstraintData data = constraint.data;
                data.target = target;
                constraint.data = data;
                isBound = true;
            }

            return isBound;
        }

        private bool BindAimTargets(Transform target)
        {
            MultiAimConstraint[] constraints = transform.root.GetComponentsInChildren<MultiAimConstraint>();
            bool isBound = false;

            foreach (MultiAimConstraint constraint in constraints)
            {
                if (constraint.transform.root != transform.root)
                    continue;

                MultiAimConstraintData data = constraint.data;
                WeightedTransformArray sourceObjects = data.sourceObjects;
                bool sourceObjectsChanged = false;

                for (int i = 0; i < sourceObjects.Count; i++)
                {
                    if (sourceObjects[i].transform != transform)
                        continue;

                    WeightedTransform source = sourceObjects[i];
                    source.transform = target;
                    sourceObjects[i] = source;
                    sourceObjectsChanged = true;
                }

                if (!sourceObjectsChanged)
                    continue;

                data.sourceObjects = sourceObjects;
                constraint.data = data;
                isBound = true;
            }

            return isBound;
        }
    }
}
