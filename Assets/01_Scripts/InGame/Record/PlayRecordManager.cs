using System;
using UnityEngine;

// 결과 화면에 쓰는 기록 중 다른 매니저가 갖지 않는 회차와 클릭 수
[DefaultExecutionOrder(-100)]
public class PlayRecordManager : SingletonBehaviour<PlayRecordManager>
{
    // 첫 회차는 1이고, 환생할 때마다 1씩 는다
    public int RunCount { get; private set; } = 1;

    // 모든 회차에서 때리거나, 보따리를 열거나, 아이템을 판 클릭의 수
    public long TotalClicks { get; private set; }

    public event Action Clicked;

    protected override void Awake()
    {
        base.Awake();

        PlayerProgress progress = PlayerDataManager.Progress;
        if (progress == null) return;

        RunCount = Mathf.Max(1, progress.RunCount);
        TotalClicks = progress.TotalClicks;
    }

    public void WriteTo(PlayerProgress progress)
    {
        progress.RunCount = RunCount;
        progress.TotalClicks = TotalClicks;
    }

    // 환생할 때 부른다
    public void StartNextRun()
    {
        RunCount++;
    }

    public void AddClick()
    {
        TotalClicks++;
        Clicked?.Invoke();
    }
}
