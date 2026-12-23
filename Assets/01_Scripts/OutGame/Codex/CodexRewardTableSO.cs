using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CodexRewardTable", menuName = "OneMoreHit/Codex Reward Table")]
public class CodexRewardTableSO : ScriptableObject, ICodexRewardTable
{
    [SerializeField] private List<CodexReward> _rewards = new List<CodexReward>();

    public IReadOnlyList<CodexReward> Rewards => _rewards;
}
