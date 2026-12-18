using TMPro;
using UnityEngine;

public class ValueText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _title;
    [SerializeField] private TextMeshProUGUI _value;

    public TextMeshProUGUI Title => _title;
    public TextMeshProUGUI Value => _value;

    public void UpdateTitle(string text)
    {
        _title.text = text;
    }

    public void UpdateValue(string text)
    {
        _value.text = text;
    }
}
