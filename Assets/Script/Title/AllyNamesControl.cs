using System.Collections.Generic;
using CoreKit.UI;
using UnityEngine;

namespace Title
{

    public class AllyNamesControl : ScrollViewBase
    {
        [SerializeField] private AllyNamingView _prefab;
        [SerializeField] private TitlePanelNavigator _navigator;

        private readonly List<AllyNamingView> _clonedAlly = new();
        public void OnActive()
        {
            CreateAllyList(3);
            _navigator.NavigateTo(TitlePanelType.AllyNameInput);
        }

        private void CreateAllyList(int count)
        {
            DeleteChildren();
            _clonedAlly.Clear();

            for (int i = 0; i < count; i++)
            {
                var view = InstantiateContent(_prefab);
                view.Initialize(i + 1);
                _clonedAlly.Add(view);
            }

        }
    }
}
