using System;
using UnityEngine;

// 보유 골드와 누적 획득 골드, 스킬 포인트. UI의 OnEnable보다 먼저 Instance가 준비되도록 일찍 실행한다
[DefaultExecutionOrder(-100)]
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    public long AccumulatedGold { get; private set; }
    public long Gold { get; private set; }
    public int SkillPoint { get; private set; }

    public event Action Changed;

    protected override void Awake()
    {
        base.Awake();

        PlayerProgress progress = PlayerDataManager.Progress;
        if (progress == null) return;

        Gold = progress.Gold;
        AccumulatedGold = progress.AccumulatedGold;
        SkillPoint = progress.SkillPoint;
    }

    public void WriteTo(PlayerProgress progress)
    {
        progress.Gold = Gold;
        progress.AccumulatedGold = AccumulatedGold;
        progress.SkillPoint = SkillPoint;
    }

    public void Add(long amount)
    {
        if (amount <= 0) return;

        Gold += amount;
        AccumulatedGold += amount;
        Changed?.Invoke();
    }

    public void AddSkillPoint(int amount)
    {
        if (amount <= 0) return;

        SkillPoint += amount;
        Changed?.Invoke();
    }

    public bool TrySpendSkillPoint(int amount)
    {
        if (amount < 0 || SkillPoint < amount) return false;

        SkillPoint -= amount;
        Changed?.Invoke();
        return true;
    }

    // 환생할 때 부른다. 시작 골드는 번 골드로 치지 않는다
    public void ResetRun(long startGold)
    {
        Gold = startGold;
        Changed?.Invoke();
    }

    public bool TrySpend(long amount)
    {
        if (amount < 0 || Gold < amount) return false;

        Gold -= amount;
        Changed?.Invoke();
        return true;
    }
}
