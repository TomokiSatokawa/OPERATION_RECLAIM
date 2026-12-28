using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InGame.UI.KeyPrompt
{

    public class KeyPromptView : MonoBehaviour
    {
        [SerializeField] private Image _keyIcon;
        [SerializeField] private TextMeshProUGUI _text;

        public void Initialize(KeyPromptData data)
        {
            _keyIcon.sprite = data.KeyImage;
            _text.text = data.Name;
        }
    }
}
