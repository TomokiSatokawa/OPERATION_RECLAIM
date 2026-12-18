using UnityEngine;

public class ScoreManager : SingletonMonoBehaviour<ScoreManager>
{
    public int KillCount { get; private set; }
    public float ClearTime { get; private set; }

    private void Start()
    {
        KillCount = 0;
        ClearTime = 0;
    }

    private void Update()
    {
        ClearTime += GameTimer.DeltaTime;
    }

    public void AddKillCount()
    {
        KillCount++;
    }
}
