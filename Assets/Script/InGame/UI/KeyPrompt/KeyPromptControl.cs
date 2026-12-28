using System.Collections.Generic;
using CoreKit.UI;
using UnityEngine;

namespace InGame.UI.KeyPrompt
{
    public class KeyPromptControl : ScrollViewBase
    {
        [SerializeField] private KeyPromptData[] _datas;
        [SerializeField] private KeyPromptView _prefab;

        private Dictionary<KeyPromptType, KeyPromptView> _clonedView = new();
        private static KeyPromptControl _instance;

        private void Start()
        {
            foreach (var data in _datas)
            {
                var view = InstantiateContent(_prefab);
                view.Initialize(data);
                _clonedView.Add(data.Type, view);
            }

            _instance = this;
        }

        public static void ToggleKeyPrompt(KeyPromptType type, bool b)
        {
            _instance._clonedView[type].gameObject.SetActive(b);
        }
    }
}