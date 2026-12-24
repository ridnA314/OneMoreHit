using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 배운 스킬의 레벨을 보관하고, 환생 포인트를 받아 레벨을 올리거나 모두 되돌린다. 스킬은 환생해도 남는다
[DefaultExecutionOrder(-100)]
public class SkillManager : SingletonBehaviour<SkillManager>
{
    [SerializeField] private SkillSpecTableSO _localSpecTable;
    [SerializeField] private SkillTreeLayoutSO _layout;

    private readonly Dictionary<SkillType, int> _levels = new Dictionary<SkillType, int>();
    private IReadOnlyList<SkillSpec> _specs;

    public SkillTreeLayoutSO Layout => _layout;

    public event Action Changed;

    protected override void Awake()
    {
        base.Awake();

        GameData gameData = PlayerDataManager.GameData;
        ISkillSpecTable table = gameData != null && gameData.HasSkills ? gameData : (ISkillSpecTable)_localSpecTable;
        _specs = table.Specs;
        ReadFrom(PlayerDataManager.Progress);
    }

    public void WriteTo(PlayerProgress progress)
    {
        progress.Skills = GetRecords();
    }

    // 배운 스킬의 목록
    public List<SkillRecord> GetRecords()
    {
        return _levels
            .Where(pair => pair.Value > 0)
            .Select(pair => new SkillRecord { Type = pair.Key, Level = pair.Value })
            .ToList();
    }

    // 배우지 않았으면 0
    public int GetLevel(SkillType type)
    {
        return _levels.TryGetValue(type, out int level) ? level : 0;
    }

    public int GetMaxLevel(SkillType type)
    {
        return _specs.Where(spec => spec.Type == type).Select(spec => spec.Level).DefaultIfEmpty(0).Max();
    }

    // 다음에 살 레벨. 끝까지 올렸으면 false
    public bool TryGetNext(SkillType type, out SkillSpec next)
    {
        return TryGetSpec(type, GetLevel(type) + 1, out next);
    }

    public SkillState GetState(SkillType type)
    {
        if (!TryGetNext(type, out _)) return SkillState.Max;
        if (GetLevel(type) > 0) return SkillState.Learned;

        bool isLocked = _layout.TryGetNode(type, out SkillTreeLayoutSO.Node node)
            && node.HasParent && GetLevel(node.Parent) == 0;
        return isLocked ? SkillState.Locked : SkillState.Available;
    }

    public bool TryLearn(SkillType type)
    {
        SkillState state = GetState(type);
        if (state == SkillState.Locked || state == SkillState.Max || CurrencyManager.Instance == null) return false;
        if (!TryGetNext(type, out SkillSpec spec) || !CurrencyManager.Instance.TrySpendSkillPoint(spec.Cost)) return false;

        _levels[type] = spec.Level;
        Changed?.Invoke();

        // 포인트와 스킬이 어긋나지 않도록 사는 즉시 함께 저장한다
        if (PlayerDataManager.Instance != null) PlayerDataManager.Instance.Save();

        return true;
    }

    // 배운 스킬에 쓴 포인트의 합. 산 뒤에 비용이 바뀌었으면 지금 비용으로 센다
    public int GetSpentPoint()
    {
        return _specs.Where(spec => spec.Level <= GetLevel(spec.Type)).Sum(spec => spec.Cost);
    }

    // 배운 스킬을 모두 지우고 쓴 포인트를 돌려준다
    public void ResetAll()
    {
        int refund = GetSpentPoint();
        if (refund == 0 || CurrencyManager.Instance == null) return;

        _levels.Clear();
        CurrencyManager.Instance.AddSkillPoint(refund);
        Changed?.Invoke();

        // 배울 때와 같이 포인트와 스킬을 함께 저장한다
        if (PlayerDataManager.Instance != null) PlayerDataManager.Instance.Save();
    }

    // 지금 레벨의 수치. 배우지 않았으면 0
    public static float GetValue(SkillType type)
    {
        if (Instance == null) return 0f;

        return Instance.TryGetSpec(type, Instance.GetLevel(type), out SkillSpec spec) ? spec.Value : 0f;
    }

    public static bool IsLearned(SkillType type)
    {
        return Instance != null && Instance.GetLevel(type) > 0;
    }

    private bool TryGetSpec(SkillType type, int level, out SkillSpec result)
    {
        foreach (SkillSpec spec in _specs)
        {
            if (spec.Type != type || spec.Level != level) continue;

            result = spec;
            return true;
        }

        result = default;
        return false;
    }

    private void ReadFrom(PlayerProgress progress)
    {
        if (progress?.Skills == null) return;

        // 나중에 최대 레벨을 줄여도 수치를 찾을 수 있게 맞춘다
        foreach (SkillRecord record in progress.Skills)
        {
            _levels[record.Type] = Mathf.Min(record.Level, GetMaxLevel(record.Type));
        }
    }
}
