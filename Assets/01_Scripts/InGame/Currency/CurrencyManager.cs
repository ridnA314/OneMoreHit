using System;
using UnityEngine;

// 보유 골드와 누적 획득 골드. UI의 OnEnable보다 먼저 Instance가 준비되도록 일찍 실행한다
[DefaultExecutionOrder(-100)]
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    public long AccumulatedGold { get; private set; }
    public long Gold { get; private set; }

    public event Action Changed;

    public void Add(long amount)
    {
        if (amount <= 0) return;

        Gold += amount;
        AccumulatedGold += amount;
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
