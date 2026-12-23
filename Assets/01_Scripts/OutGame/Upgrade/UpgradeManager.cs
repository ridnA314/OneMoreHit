using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum UpgradeResult
{
    Success,
    StageCompleted,
    NotEnoughGold,
    Locked,
}

// 강화 진행도를 보관하고, 골드를 받아 레벨을 올린다.
// 종류마다 단계, 레벨 순서로만 살 수 있어서 이전 단계를 끝내야 다음 단계로 넘어간다
[DefaultExecutionOrder(-100)]
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    [SerializeField] private UpgradeSpecTableSO _localSpecTable;

    // 종류별로 산 횟수
    private readonly Dictionary<UpgradeType, int> _purchased = new Dictionary<UpgradeType, int>();
    private List<UpgradeSpec> _specs;

    // 종류, 단계, 레벨 순으로 정렬되어 있다
    public IReadOnlyList<UpgradeSpec> Specs => _specs;

    // 이번 회차에 산 횟수
    public int PurchaseCount => _purchased.Values.Sum();

    // 모든 회차에서 산 횟수
    public int TotalPurchaseCount { get; private set; }

    public event Action Changed;
    public event Action<UpgradeSpec> Purchased;

    protected override void Awake()
    {
        base.Awake();

        ReadFrom(PlayerDataManager.Progress);
        SetSpecTable(PlayerDataManager.GameData ?? (IUpgradeSpecTable)_localSpecTable);
    }

    public void WriteTo(PlayerProgress progress)
    {
        progress.WeaponUpgrades = GetPurchased(UpgradeType.Weapon);
        progress.HelmetUpgrades = GetPurchased(UpgradeType.Helmet);
        progress.RingUpgrades = GetPurchased(UpgradeType.Ring);
        progress.AmuletUpgrades = GetPurchased(UpgradeType.Amulet);
        progress.CapeUpgrades = GetPurchased(UpgradeType.Cape);
        progress.TotalUpgrades = TotalPurchaseCount;
    }

    // 플레이 중에 테이블을 교체할 때 쓴다. 진행도는 종류별 구매 횟수로 이어진다
    public void SetSpecTable(IUpgradeSpecTable specTable)
    {
        if (specTable == null) return;

        _specs = specTable.Specs.OrderBy(spec => spec.Type).ThenBy(spec => spec.Stage).ThenBy(spec => spec.Level).ToList();
        Changed?.Invoke();
    }

    // 다음에 살 강화. 끝까지 올렸으면 false
    public bool TryGetNext(UpgradeType type, out UpgradeSpec next)
    {
        int remaining = GetPurchased(type);
        foreach (UpgradeSpec spec in _specs)
        {
            if (spec.Type != type || remaining-- > 0) continue;

            next = spec;
            return true;
        }

        next = default;
        return false;
    }

    public bool IsReached(UpgradeType type, int stage, int level)
    {
        if (!TryGetNext(type, out UpgradeSpec next)) return true;

        return next.Stage > stage || (next.Stage == stage && next.Level > level);
    }

    public bool IsStageCompleted(UpgradeType type, int stage)
    {
        return !TryGetNext(type, out UpgradeSpec next) || next.Stage > stage;
    }

    public bool IsConditionMet(UpgradeCondition condition)
    {
        return condition.IsNone || IsReached(condition.Type, condition.Stage, condition.Level);
    }

    public UpgradeResult TryPurchase(UpgradeType type)
    {
        if (CurrencyManager.Instance == null
            || !TryGetNext(type, out UpgradeSpec spec)
            || !IsConditionMet(spec.UnlockCondition))
        {
            return UpgradeResult.Locked;
        }

        if (!CurrencyManager.Instance.TrySpend(spec.Cost)) return UpgradeResult.NotEnoughGold;

        _purchased[type] = GetPurchased(type) + 1;
        TotalPurchaseCount++;
        Changed?.Invoke();
        Purchased?.Invoke(spec);

        // 골드와 강화를 함께 잃지 않도록 사는 즉시 저장한다
        if (PlayerDataManager.Instance != null) PlayerDataManager.Instance.Save();

        return IsStageCompleted(type, spec.Stage) ? UpgradeResult.StageCompleted : UpgradeResult.Success;
    }

    // 환생할 때 부른다. 모든 회차에서 산 횟수는 남긴다
    public void ResetRun()
    {
        _purchased.Clear();
        Changed?.Invoke();
    }

    // 등급과 무관한 효과의 합
    public static float GetBonus(UpgradeEffect effect)
    {
        return Sum(effect, null);
    }

    // 해당 등급에 걸린 효과의 합
    public static float GetBonus(UpgradeEffect effect, BundleGrade grade)
    {
        return Sum(effect, grade);
    }

    // 산 강화의 전투 효과의 합
    public static float GetBonus(UpgradeCombatEffect effect)
    {
        if (Instance == null) return 0f;

        return Instance.Specs
            .Where(spec => spec.CombatEffect == effect && Instance.IsReached(spec.Type, spec.Stage, spec.Level))
            .Sum(spec => spec.CombatValue);
    }

    private static float Sum(UpgradeEffect effect, BundleGrade? grade)
    {
        if (Instance == null) return 0f;

        float bonus = 0f;
        foreach (UpgradeSpec spec in Instance.Specs)
        {
            if (spec.Effect != effect || (grade.HasValue && spec.Grade != grade.Value)) continue;
            if (!Instance.IsReached(spec.Type, spec.Stage, spec.Level)) continue;

            bonus += spec.Value;
        }

        return bonus;
    }

    private void ReadFrom(PlayerProgress progress)
    {
        if (progress == null) return;

        _purchased[UpgradeType.Weapon] = progress.WeaponUpgrades;
        _purchased[UpgradeType.Helmet] = progress.HelmetUpgrades;
        _purchased[UpgradeType.Ring] = progress.RingUpgrades;
        _purchased[UpgradeType.Amulet] = progress.AmuletUpgrades;
        _purchased[UpgradeType.Cape] = progress.CapeUpgrades;
        TotalPurchaseCount = progress.TotalUpgrades;
    }

    private int GetPurchased(UpgradeType type)
    {
        return _purchased.TryGetValue(type, out int count) ? count : 0;
    }
}
