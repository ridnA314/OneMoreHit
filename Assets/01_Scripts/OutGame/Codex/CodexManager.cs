using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 아이템별 획득 횟수와 보상 수령 여부를 보관하고, 받을 수 있는 보상을 스킬 포인트로 바꾼다.
// 발견 여부와 최초 획득 보상은 모든 회차가 공유하고, 획득 횟수와 나머지 보상은 회차마다 새로 시작한다
[DefaultExecutionOrder(-100)]
public class CodexManager : SingletonBehaviour<CodexManager>
{
    [SerializeField] private ItemTableSO _localItemTable;
    [SerializeField] private CodexRewardTableSO _localRewardTable;

    // 기록이 있으면 발견한 아이템이다
    private readonly Dictionary<string, CodexRecord> _records = new Dictionary<string, CodexRecord>();
    private List<ItemData> _items;
    private List<CodexReward> _rewards;

    // 등급이 낮은 것부터 정렬되어 있다
    public IReadOnlyList<ItemData> Items => _items;

    // 필요한 횟수가 적은 것부터 정렬되어 있다
    public IReadOnlyList<CodexReward> Rewards => _rewards;

    public event Action Changed;

    protected override void Awake()
    {
        base.Awake();

        IItemTable itemTable = PlayerDataManager.GameData ?? (IItemTable)_localItemTable;
        ICodexRewardTable rewardTable = PlayerDataManager.GameData ?? (ICodexRewardTable)_localRewardTable;
        _items = itemTable.Items.OrderBy(item => item.Grade).ToList();
        _rewards = rewardTable.Rewards.OrderBy(reward => reward.RequiredCount).ToList();
        ReadFrom(PlayerDataManager.Progress);
    }

    public void WriteTo(PlayerProgress progress)
    {
        progress.Codex = _records.Values.ToList();
    }

    public bool IsDiscovered(string itemId)
    {
        return _records.ContainsKey(itemId);
    }

    // 이번 회차에 얻은 횟수
    public int GetCount(string itemId)
    {
        return GetRecord(itemId).Count;
    }

    public void AddCount(string itemId)
    {
        CodexRecord record = GetRecord(itemId);
        record.Count++;
        _records[itemId] = record;
        Changed?.Invoke();
    }

    public CodexRewardState GetRewardState(string itemId, CodexReward reward)
    {
        CodexRecord record = GetRecord(itemId);
        if (reward.IsFirst)
        {
            if (record.IsFirstClaimed) return CodexRewardState.Claimed;

            // 지난 회차에 얻고 받지 않은 최초 획득 보상도 받을 수 있다
            return IsDiscovered(itemId) ? CodexRewardState.Ready : CodexRewardState.Locked;
        }

        if (record.ClaimedCount >= reward.RequiredCount) return CodexRewardState.Claimed;

        return record.Count >= reward.RequiredCount ? CodexRewardState.Ready : CodexRewardState.Locked;
    }

    // 지금 받을 수 있는 스킬 포인트의 합
    public int GetReadySkillPoint(string itemId)
    {
        return _rewards
            .Where(reward => GetRewardState(itemId, reward) == CodexRewardState.Ready)
            .Sum(reward => reward.SkillPoint);
    }

    // 지금 받을 수 있는 보상을 모두 받는다
    public bool TryClaim(string itemId)
    {
        if (CurrencyManager.Instance == null || Claim(itemId) <= 0) return false;

        Changed?.Invoke();

        // 포인트와 수령 기록이 어긋나지 않도록 받는 즉시 함께 저장한다
        if (PlayerDataManager.Instance != null) PlayerDataManager.Instance.Save();

        return true;
    }

    // 모든 아이템의 받을 수 있는 보상을 받고 그 합을 돌려준다. 저장은 부른 쪽이 한다
    public int ClaimAll()
    {
        if (CurrencyManager.Instance == null) return 0;

        int skillPoint = _records.Keys.ToList().Sum(Claim);
        if (skillPoint > 0) Changed?.Invoke();

        return skillPoint;
    }

    private int Claim(string itemId)
    {
        int skillPoint = GetReadySkillPoint(itemId);
        if (skillPoint <= 0) return 0;

        CodexRecord record = GetRecord(itemId);
        foreach (CodexReward reward in _rewards)
        {
            if (GetRewardState(itemId, reward) != CodexRewardState.Ready) continue;

            if (reward.IsFirst) record.IsFirstClaimed = true;
            else record.ClaimedCount = reward.RequiredCount;
        }

        _records[itemId] = record;
        CurrencyManager.Instance.AddSkillPoint(skillPoint);
        return skillPoint;
    }

    // 환생할 때 부른다. 발견 여부와 최초 획득 보상을 받은 기록만 남긴다
    public void ResetRun()
    {
        foreach (CodexRecord record in _records.Values.ToList())
        {
            _records[record.ItemId] = new CodexRecord { ItemId = record.ItemId, IsFirstClaimed = record.IsFirstClaimed };
        }

        Changed?.Invoke();
    }

    private void ReadFrom(PlayerProgress progress)
    {
        if (progress == null) return;

        foreach (CodexRecord record in progress.Codex)
        {
            _records[record.ItemId] = record;
        }
    }

    private CodexRecord GetRecord(string itemId)
    {
        return _records.TryGetValue(itemId, out CodexRecord record) ? record : new CodexRecord { ItemId = itemId };
    }
}
