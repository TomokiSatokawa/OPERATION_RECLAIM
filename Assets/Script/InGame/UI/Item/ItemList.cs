using System.Collections.Generic;
using System.Linq;
using CoreKit.UI;
using InGame.Item;
using InGame.UI.Item;
using UnityEngine;

public class ItemList : ScrollViewBase
{
    [SerializeField] private ItemData[] _itemDatas;
    [SerializeField] private ItemView _prefab;

    private readonly List<ItemView> _clonedView = new();
    private ItemView _currentSelect;


    public void Initialize()
    {
         DeleteChildren();

        foreach(var  item in _itemDatas)
        {
            var view = InstantiateContent(_prefab);
            view.Initialize(item);
            view.name = $"ItemView {item.Name}";
            _clonedView.Add(view);
        }

        //OnSelect(_itemDatas[0]);
        //Reduction();
    }

    public void OnSelect(ItemData data)
    {
        var view = _clonedView.FirstOrDefault(x => x.Data == data);

        if (view == null)
            return;

        view.transform.SetAsFirstSibling();
        _currentSelect = view;
    }

    public void Development()
    {
        foreach (var view in _clonedView)
            view.gameObject.SetActive(true);
    }

    public void Reduction()
    {
        foreach (var view in _clonedView)
            view.gameObject.SetActive(view == _currentSelect);
    }
}
