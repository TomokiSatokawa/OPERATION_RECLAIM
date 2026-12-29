using UnityEngine;

namespace InGame.UI.KeyPrompt
{
    /// <summary>
    /// 操作ガイドの表示名、キー画像、初期表示の設定を保持する。
    /// </summary>
    [CreateAssetMenu(fileName = "KeyPromptData", menuName = "Scriptable Objects/KeyPromptData")]
    public class KeyPromptData : ScriptableObject
    {
        [SerializeField] private string _name;
        [SerializeField] private KeyPromptType _type;
        [SerializeField] private Sprite _keyImage;
        [SerializeField] private bool _hiddenByDefault;

        public string Name => _name;
        public KeyPromptType Type => _type;
        public Sprite KeyImage => _keyImage;
        public bool HiddenByDefault => _hiddenByDefault;
    }
}
