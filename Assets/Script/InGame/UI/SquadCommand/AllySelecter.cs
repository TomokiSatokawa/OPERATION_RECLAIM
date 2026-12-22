using System.Collections.Generic;
using CoreKit.UI;
using CoreKit.UI.Selector;
using InGame.Bot.StateMachine;
using InGame.Common;
using InGame.UI.SquadCommand;
using Unity.VisualScripting;
using UnityEngine;

public class AllySelector : ScrollViewBase
{
    [SerializeField] private AllyInfoView _prefab;
    [SerializeField] private BotStateMachine[] _allyls;

    private AllyInfoView[] _allyInfoViews;
    private MultiSelectionController<AllyInfoView> _selectionController;

    private void Start()
    {
        DeleteChildren();

        var viewList = new List<AllyInfoView>();

        foreach (var ally in _allyls)
        {
            var view = InstantiateContent(_prefab);
            view.Initialize(ally);
            viewList.Add(view);
        }

        _selectionController = new(viewList.ToArray(), new int[0]);
    }

    public IReadOnlyList<Transform> GetCurrentSelectAlly()
    {
        var selectAlly = new List<Transform>();

        foreach (var index in _selectionController.GetSelectIndex())
        {
            var ally = _allyls[index];
            selectAlly.Add(ally.transform);
        }

        return selectAlly;
    }

    public void Clear()
    {
        foreach (var index in _selectionController.GetSelectIndex())
        {
            _selectionController.SetSelect(index, false);
        }
    }
}
