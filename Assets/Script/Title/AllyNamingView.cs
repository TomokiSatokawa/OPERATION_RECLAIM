using TMPro;
using UnityEngine;

namespace Title
{

    public class AllyNamingView : MonoBehaviour
    {
        [SerializeField] private TMP_InputField _inputField;
        [SerializeField] private TextMeshProUGUI _number;

        public void Initialize(int number)
        {
            _number.text = number.ToString("D2");
        }
    }
}
