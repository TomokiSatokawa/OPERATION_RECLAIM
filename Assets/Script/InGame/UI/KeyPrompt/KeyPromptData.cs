using UnityEngine;

namespace InGame.UI.KeyPrompt
{
    [CreateAssetMenu(fileName = "KeyPromptData", menuName = "Scriptable Objects/KeyPromptData")]
    public class KeyPromptData : ScriptableObject
    {
        [SerializeField] private string _name;
        [SerializeField] private KeyPromptType _type;
        [SerializeField] private Sprite _keyImage;

        public string Name => _name;
        public KeyPromptType Type => _type;
        public Sprite KeyImage => _keyImage;
    }
}