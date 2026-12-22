using System;
using UnityEngine;

public class Mamong : MonoBehaviour
{
    [SerializeField] private int _maxTearGauge = 40;

    private IHitReaction[] _hitReactions;
    private int _tearGauge;

    public int MaxTearGauge =>
        Mathf.Max(1, _maxTearGauge - Mathf.RoundToInt(UpgradeManager.GetBonus(UpgradeEffect.TearGaugeReduction)));

    public int TearGauge => Mathf.Min(_tearGauge, MaxTearGauge);

    public event Action OnChargeTear;
    public event Action OnMaxTear;

    private void Awake()
    {
        _hitReactions = GetComponents<IHitReaction>();
    }

    private void OnEnable()
    {
        if (UpgradeManager.Instance != null) UpgradeManager.Instance.Changed += NotifyGauge;
    }

    private void OnDisable()
    {
        if (UpgradeManager.Instance != null) UpgradeManager.Instance.Changed -= NotifyGauge;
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
        _tearGauge++;
        OnChargeTear?.Invoke();

        if (_tearGauge >= MaxTearGauge)
        {
            OnMaxTear?.Invoke();
            _tearGauge = 0;
            OnChargeTear?.Invoke();
        }
    }

    // 강화로 최대치가 바뀌면 게이지 표시를 갱신한다
    private void NotifyGauge()
    {
        OnChargeTear?.Invoke();
    }
}
