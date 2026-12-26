using System;
using System.Collections.Generic;
using CoreKit.UI;
using CoreKit.UI.Selector;
using InGame.Bot.StateMachine;
using UnityEngine;

namespace InGame.UI.SquadCommand
{
    /// <summary>
    /// 指揮対象として選択可能な味方の一覧と複数選択を同期する。
    /// </summary>
    public class AllySelector : ScrollViewBase
    {
        [SerializeField] private AllyInfoView _prefab;
        [SerializeField] private BotStateMachine[] _allyls;

        private MultiSelectionController<AllyInfoView> _selectionController;

        public event Action OnSelect;

        private void Start()
        {
            DeleteChildren();
            var views = new AllyInfoView[_allyls.Length];
            for (int i = 0; i < views.Length; i++)
            {
                int index = i;
                views[i] = InstantiateContent(_prefab);
                views[i].Initialize(_allyls[i]);
                views[i].OnUnavailable += () => _selectionController.SetSelect(index, false);
            }

            _selectionController = new MultiSelectionController<AllyInfoView>(views);
            foreach (AllyInfoView view in views)
                view.OnClick += OnAllyClicked;
        }

        private void OnDestroy()
        {
            _selectionController?.Dispose();
        }

        public static bool CanSelect(BotStateMachine ally)
        {
            if (ally == null || ally.CharacterContext == null)
                return false;

            var health = ally.CharacterContext.HealthControl;
            return health == null || !health.IsDie;
        }

        public bool HasSelection()
        {
            if (_selectionController == null)
                return false;

            for (int i = 0; i < _allyls.Length; i++)
            {
                if (_selectionController.SelectStates[i] && CanSelect(_allyls[i]))
                    return true;
            }

            return false;
        }

        public IReadOnlyList<Transform> GetCurrentSelectAlly()
        {
            var allies = new List<Transform>();
            if (_selectionController == null)
                return allies;

            foreach (int index in _selectionController.GetSelectIndex())
            {
                BotStateMachine ally = _allyls[index];
                if (CanSelect(ally))
                    allies.Add(ally.transform);
            }

            return allies;
        }

        public void Clear()
        {
            if (_selectionController == null)
                return;

            foreach (int index in _selectionController.GetSelectIndex())
                _selectionController.SetSelect(index, false);
        }

        private void OnAllyClicked(AllyInfoView view)
        {
            if (HasSelection())
                OnSelect?.Invoke();
        }
    }
}
