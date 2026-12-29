using System.Collections.Generic;
using InGame.Bot.StateMachine;
using InGame.Common;
using R3;
using UnityEngine;

namespace InGame.UI
{
    /// <summary>
    /// 味方ごとのネームプレートを生成し、位置・指示・照準の変化を表示に反映する。
    /// </summary>
    public class NameplateView : MonoBehaviour
    {
        [SerializeField] private NameplateControl _prefab;
        [SerializeField] private CharacterContext[] _alleys;
        [SerializeField] private RectTransform _parent;
        [SerializeField] private WorldUITracker _worldUITracker;
        [SerializeField] private float _yOffset;

        private readonly Dictionary<CharacterContext, NameplateControl> _plates = new();
        private NameplateControl _focusedPlate;

        private void Start()
        {
            if (_prefab == null || _parent == null || _worldUITracker == null ||
                _worldUITracker.WorldCamera == null || _alleys == null)
            {
                Debug.LogError("[Nameplate] ネームプレートの生成または追従に必要な参照が未設定です。", this);
                enabled = false;
                return;
            }

            foreach (CharacterContext ally in _alleys)
            {
                if (ally == null || _plates.ContainsKey(ally))
                    continue;

                if (!ally.TryGetComponent(out BotStateMachine stateMachine))
                {
                    Debug.LogError($"[Nameplate] BotStateMachine が見つかりません: {ally.name}", ally);
                    continue;
                }

                NameplateControl plate = Instantiate(_prefab, _parent);
                plate.Initialize(ally.name);
                stateMachine.CurrentCommand.Subscribe(plate.SetCommand).RegisterTo(plate.destroyCancellationToken);
                _plates.Add(ally, plate);
            }
        }

        private void LateUpdate()
        {
            foreach (var pair in _plates)
            {
                CharacterContext ally = pair.Key;
                NameplateControl plate = pair.Value;
                if (ally == null || !ally.isActiveAndEnabled)
                {
                    plate.gameObject.SetActive(false);
                    continue;
                }

                Vector3 position = NameplateTargeting.GetHeadPosition(ally, _yOffset);
                _worldUITracker.UpdatePos(plate.Rect, position);
            }

            SetFocus(NameplateTargeting.GetTarget(_plates, _worldUITracker.WorldCamera, _worldUITracker.UICamera));
        }

        private void OnDisable()
        {
            SetFocus(null);
        }

        private void SetFocus(NameplateControl target)
        {
            if (_focusedPlate == target)
                return;

            if (_focusedPlate != null)
                _focusedPlate.SetFocused(false);

            _focusedPlate = target;
            if (_focusedPlate != null)
                _focusedPlate.SetFocused(true);
        }
    }
}
