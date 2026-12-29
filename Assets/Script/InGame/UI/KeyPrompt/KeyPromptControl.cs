using System.Collections.Generic;
using CoreKit.UI;
using UnityEngine;

namespace InGame.UI.KeyPrompt
{
    /// <summary>
    /// 操作ガイドを生成し、操作の種類ごとに表示を切り替える。
    /// </summary>
    public class KeyPromptControl : ScrollViewBase
    {
        private static KeyPromptControl _instance;

        [SerializeField] private KeyPromptData[] _datas;
        [SerializeField] private KeyPromptView _prefab;

        private readonly Dictionary<KeyPromptType, KeyPromptView> _clonedView = new();

        private void Start()
        {
            foreach (var data in _datas)
            {
                var view = InstantiateContent(_prefab);
                view.Initialize(data);
                view.gameObject.SetActive(!data.HiddenByDefault);
                _clonedView.Add(data.Type, view);
            }

            _instance = this;
        }

        private void OnDestroy()
        {
            if (_instance == this)
                _instance = null;
        }

        public static void ToggleKeyPrompt(KeyPromptType type, bool visible)
        {
            if (_instance == null)
                return;

            if (!_instance._clonedView.TryGetValue(type, out KeyPromptView view) || view == null)
            {
                Debug.LogError($"[KeyPrompt] 操作ガイドが未登録です。Type={type}", _instance);
                return;
            }

            view.gameObject.SetActive(visible);
        }
    }
}
