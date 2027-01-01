using System;
using UnityEngine;
using UnityEngine.InputSystem.Utilities;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace InGame.Common
{
    /// <summary>
    /// キャラクターの視認部位データとHealthControlを保持するコンテキスト
    /// </summary>
    public class CharacterContext : MonoBehaviour
    {
        [SerializeField] private string _name = "Bot";
        [SerializeField] private TeamType _teamType;
        [SerializeField] private VisionPartData[] _visionPartDatas;
        [SerializeField] private HealthControl _healthControl;

        public string Name => _name;
        public TeamType TeamType => _teamType;
        public ReadOnlyArray<VisionPartData> VisionPartDatas => _visionPartDatas;
        public HealthControl HealthControl => _healthControl;

#if UNITY_EDITOR
        private void Reset()
        {
            SetupVisionPartDatas();
            _healthControl = GetComponent<HealthControl>();
        }
#endif

        private void Start()
        {
            if (_visionPartDatas == null || _visionPartDatas.Length == 0)
            {
                Debug.LogError("[VisionSensor] 部位データが未設定です");
                _visionPartDatas = Array.Empty<VisionPartData>();
                return;
            }

            //視認度の高い部位から判定する
            Array.Sort(_visionPartDatas, (a, b) => b.Visibility.CompareTo(a.Visibility));
        }
        
        public void SetCharacterName(string name)
        {
            _name = name;
        }

#if UNITY_EDITOR
        /// <summary>
        /// Animatorのボーンから頭・胴体・足元を視認部位として登録する
        /// </summary>
        [ContextMenu("視認部位を自動設定")]
        private void SetupVisionPartDatas()
        {
            var animator = GetComponentInChildren<Animator>();
            if (animator == null || !animator.isHuman)
            {
                Debug.LogError($"[CharacterContext] Humanoid型のAnimatorが見つかりません animator={animator}", this);
                return;
            }

            var head = animator.GetBoneTransform(HumanBodyBones.Head);
            var body = animator.GetBoneTransform(HumanBodyBones.Chest);
            if (body == null)
            {
                body = animator.GetBoneTransform(HumanBodyBones.Spine);
            }
            var feet = animator.GetBoneTransform(HumanBodyBones.LeftFoot);

            Undo.RecordObject(this, "Setup Vision Parts");
            _visionPartDatas = new[]
            {
                new VisionPartData { PartName = "頭", Height = head, Visibility = 3 },
                new VisionPartData { PartName = "胴体", Height = body, Visibility = 5 },
                new VisionPartData { PartName = "足元", Height = feet, Visibility = 1 },
            };
        }
#endif
    }

    /// <summary>
    /// 部位別視認データ
    /// </summary>
    [Serializable]
    public class VisionPartData
    {
        public string PartName;
        public Transform Height;
        [Min(0)] public int Visibility;
    }
}