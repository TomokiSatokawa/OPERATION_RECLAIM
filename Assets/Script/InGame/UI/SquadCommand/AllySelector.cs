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
        [SerializeField] private RectTransform _scrollArea;
        [SerializeField] private RectTransform _heading;
        [SerializeField] private float _questTopInset = 318f;
        [SerializeField] private float _defaultInset = 48f;
        [SerializeField] private float _bottomInset = 96f;
        [SerializeField] private float _headingGap = 16f;

        private readonly List<BotStateMachine> _allies = new();
        private readonly List<AllyInfoView> _views = new();
        private MultiSelectionController<AllyInfoView> _selectionController;
        private bool _initialized;

        public IReadOnlyList<BotStateMachine> Allies => _allies;

        public event Action OnSelect;
        public event Action<BotStateMachine> OnAllyAdded;

        /// <summary>クエストの表示に合わせて一覧の縦方向の表示範囲を変更する。</summary>
        public void SetQuestVisible(bool visible)
        {
            if (_scrollArea == null || _heading == null)
            {
                Debug.LogError("[AllySelector] スクロール領域が設定されていません。", this);
                return;
            }

            float topInset = visible ? _questTopInset : _defaultInset;
            float headingHeight = _heading.rect.height;
            _heading.anchoredPosition = new Vector2(_heading.anchoredPosition.x, -topInset - headingHeight / 2f);
            _scrollArea.offsetMin = new Vector2(_scrollArea.offsetMin.x, _bottomInset);
            _scrollArea.offsetMax = new Vector2(_scrollArea.offsetMax.x, -topInset - headingHeight - _headingGap);
        }

        private void Start()
        {
            Initialize();
        }

        private void OnDestroy()
        {
            _selectionController?.Dispose();
            foreach (AllyInfoView view in _views)
            {
                if (view != null)
                    view.OnClick -= OnAllyClicked;
            }
        }

        /// <summary>生成済みの味方を一覧に追加する。</summary>
        public void Add(BotStateMachine ally)
        {
            Initialize();
            AddAlly(ally);
        }

        private void Initialize()
        {
            if (_initialized)
                return;

            _initialized = true;
            _prefab.gameObject.SetActive(false);
            for (int i = Content.childCount - 1; i >= 0; i--)
            {
                Transform child = Content.GetChild(i);
                if (child != _prefab.transform)
                    Destroy(child.gameObject);
            }
            if (_allyls == null)
                return;

            foreach (BotStateMachine ally in _allyls)
            {
                if (ally != null)
                    AddAlly(ally);
            }
        }

        private void AddAlly(BotStateMachine ally)
        {
            if (ally == null || ally.CharacterContext == null)
            {
                Debug.LogError($"[AllySelector] 味方の参照が不正です: {ally}", this);
                return;
            }

            if (_allies.Contains(ally))
                return;

            int index = _allies.Count;
            AllyInfoView view = InstantiateContent(_prefab);
            view.gameObject.SetActive(true);
            view.Initialize(ally);
            view.OnUnavailable += () => _selectionController?.SetSelect(index, false);
            _allies.Add(ally);
            _views.Add(view);
            RebuildSelection();
            OnAllyAdded?.Invoke(ally);
        }

        private void RebuildSelection()
        {
            int[] selected = _selectionController == null
                ? Array.Empty<int>()
                : new List<int>(_selectionController.GetSelectIndex()).ToArray();
            _selectionController?.Dispose();
            foreach (AllyInfoView view in _views)
                view.OnClick -= OnAllyClicked;

            _selectionController = new MultiSelectionController<AllyInfoView>(_views.ToArray(), selected);
            foreach (AllyInfoView view in _views)
                view.OnClick += OnAllyClicked;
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

            for (int i = 0; i < _allies.Count; i++)
            {
                if (_selectionController.SelectStates[i] && CanSelect(_allies[i]))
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
                BotStateMachine ally = _allies[index];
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
