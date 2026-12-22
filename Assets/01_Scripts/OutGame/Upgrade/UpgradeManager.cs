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
    public int PurchaseCount => _purchased.Values.Sum();

    public event Action Changed;

    protected override void Awake()
    {
        base.Awake();

        // 서버 테이블이 먼저 들어왔다면 덮어쓰지 않는다
        if (_specs == null) SetSpecTable(_localSpecTable);
    }

    // 서버에서 테이블을 받으면 이 메서드로 교체한다. 진행도는 종류별 구매 횟수로 이어진다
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
        Changed?.Invoke();
        return IsStageCompleted(type, spec.Stage) ? UpgradeResult.StageCompleted : UpgradeResult.Success;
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

    private int GetPurchased(UpgradeType type)
    {
        return _purchased.TryGetValue(type, out int count) ? count : 0;
    }
}
