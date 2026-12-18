using CoreKit.UI;
using UnityEngine;

public class ResultView : MonoBehaviour
{
    [SerializeField] private PanelControl _panel;
    [SerializeField] private ValueText _time;
    [SerializeField] private ValueText _kill;
    [SerializeField] private ValueText _rank;

    public void ShowResult()
    {
        _panel.OnActive();

        _time.UpdateValue(ScoreManager.Instance.ClearTime.ToString("N2"));
        _kill.UpdateValue(ScoreManager.Instance.KillCount.ToString());
    }
}
