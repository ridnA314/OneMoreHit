using System;
using UnityEngine;

public class Mamong : MonoBehaviour
{
    [SerializeField] private int _maxTearGauge = 40;

    private IHitReaction[] _hitReactions;
    private int _tearGauge;

    public int MaxTearGauge => _maxTearGauge;
    public int TearGauge => _tearGauge;

    public event Action OnChargeTear;
    public event Action OnMaxTear;

    private void Awake()
    {
        _hitReactions = GetComponents<IHitReaction>();
    }

    private void Start()
    {
        _tearGauge = 0;
    }

    public void Hit(ClickInfo clickInfo)
    {
        foreach (IHitReaction hitReaction in _hitReactions)
        {
            hitReaction.React(clickInfo);
        }

        ChargeTear();
    }

    private void ChargeTear()
    {
        if (_tearGauge >= _maxTearGauge) return;

        _tearGauge++;
        OnChargeTear?.Invoke();

        if (_tearGauge >= _maxTearGauge)
        {
            OnMaxTear?.Invoke();
            _tearGauge = 0;
            OnChargeTear?.Invoke();
        }
    }
}