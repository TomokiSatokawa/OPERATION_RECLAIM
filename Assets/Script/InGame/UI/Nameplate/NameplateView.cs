using System.Collections.Generic;
using InGame.Bot.StateMachine;
using InGame.Common;
using InGame.UI.SquadCommand;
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
        [SerializeField] private AllySelector _allySelector;
        [SerializeField] private CharacterContext[] _alleys;
        [SerializeField] private RectTransform _parent;
        [SerializeField] private WorldUITracker _worldUITracker;
        [SerializeField] private float _yOffset;

        private readonly Dictionary<CharacterContext, NameplateControl> _plates = new();
        private NameplateControl _focusedPlate;

        private void Start()
        {
            if (_prefab == null || _parent == null || _worldUITracker == null ||
                _worldUITracker.WorldCamera == null)
            {
                Debug.LogError("[Nameplate] ネームプレートの生成または追従に必要な参照が未設定です。", this);
                enabled = false;
                return;
            }

            if (_allySelector != null)
            {
                _allySelector.OnAllyAdded += Add;
                foreach (BotStateMachine ally in _allySelector.Allies)
                    Add(ally);
            }

            if (_alleys == null)
                return;

            foreach (CharacterContext ally in _alleys)
            {
                if (ally == null || _plates.ContainsKey(ally))
                    continue;

                if (!ally.TryGetComponent(out BotStateMachine stateMachine))
                {
                    Debug.LogError($"[Nameplate] BotStateMachine が見つかりません: {ally.name}", ally);
                    continue;
                }

                Add(stateMachine);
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

        private void OnDestroy()
        {
            if (_allySelector != null)
                _allySelector.OnAllyAdded -= Add;
        }

        /// <summary>追加された味方のネームプレートを生成し、指示の変更を反映する。</summary>
        public void Add(BotStateMachine stateMachine)
        {
            if (stateMachine == null || stateMachine.CharacterContext == null)
            {
                Debug.LogError($"[Nameplate] 味方の参照が不正です: {stateMachine}", this);
                return;
            }

            CharacterContext ally = stateMachine.CharacterContext;
            if (_plates.ContainsKey(ally))
                return;

            NameplateControl plate = Instantiate(_prefab, _parent);
            plate.Initialize(ally.name);
            stateMachine.CurrentCommand.Subscribe(plate.SetCommand).RegisterTo(plate.destroyCancellationToken);
            _plates.Add(ally, plate);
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
