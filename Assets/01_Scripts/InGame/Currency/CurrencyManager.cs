using System;
using UnityEngine;

// 보유 골드
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    public long Gold { get; private set; }

    public event Action Changed;

    public void Add(long amount)
    {
        if (amount <= 0) return;

        Gold += amount;
        Changed?.Invoke();
    }
}
