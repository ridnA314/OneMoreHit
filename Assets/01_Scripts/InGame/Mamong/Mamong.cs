using System;
using UnityEngine;

public class Mamong : MonoBehaviour, IHittable
{
    // 서버의 기획 데이터가 있으면 그 값으로 바뀐다
    [SerializeField] private int _maxTearGauge = 40;

    private IHitReaction[] _hitReactions;
    private int _tearGauge;

    public int MaxTearGauge =>
        Mathf.Max(1, _maxTearGauge - Mathf.RoundToInt(UpgradeManager.GetBonus(UpgradeEffect.TearGaugeReduction)));

    public int TearGauge => Mathf.Min(_tearGauge, MaxTearGauge);

    public event Action OnChargeTear;
    public event Action OnMaxTear;

    // 마왕을 부르는 울음. 게이지가 찼을 때와 달리 보따리가 나오지 않는다
    public event Action OnBawl;

    private void Awake()
    {
        _hitReactions = GetComponents<IHitReaction>();
        if (PlayerDataManager.GameData != null) _maxTearGauge = PlayerDataManager.GameData.MaxTearGauge;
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

        if (clickInfo.ClickType != ClickType.BossCall) ChargeTear();
    }

    // 마왕전으로 바뀔 때까지 그치지 않고 크게 운다
    public void Bawl()
    {
        OnBawl?.Invoke();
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
