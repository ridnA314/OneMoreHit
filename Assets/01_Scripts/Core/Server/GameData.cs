using System;
using System.Collections.Generic;

// 서버에서 받은 기획 데이터. 필드 이름은 서버의 JSON과 같다
[Serializable]
public class GameData : IUpgradeSpecTable, IBundleDropTable, IItemTable, ICodexRewardTable, IBossTable,
    ISkillSpecTable
{
    public int MaxTearGauge;

    // 초
    public float FarmingTimeLimit;
    public float BossTimeLimit;

    public LootyStatus Looty;
    public List<BundleDropRate> DropRates;
    public List<ItemData> Items;
    public List<UpgradeSpec> Specs;
    public List<CodexReward> CodexRewards;
    public BossStatus Boss;
    public List<BossPattern> BossPatterns;
    public List<SkillSpec> SkillSpecs;

    // 마왕전이 없던 예전 서버의 응답이면 false이고, 마왕전은 로컬 값을 쓴다
    public bool HasBoss => Boss.MaxHealth > 0f;

    // 스킬 트리가 없던 예전 서버의 응답이면 false이고, 스킬은 로컬 값을 쓴다
    public bool HasSkills => SkillSpecs != null && SkillSpecs.Count > 0;

    IReadOnlyList<BundleDropRate> IBundleDropTable.DropRates => DropRates;
    IReadOnlyList<ItemData> IItemTable.Items => Items;
    IReadOnlyList<UpgradeSpec> IUpgradeSpecTable.Specs => Specs;
    IReadOnlyList<CodexReward> ICodexRewardTable.Rewards => CodexRewards;
    BossStatus IBossTable.Status => Boss;
    IReadOnlyList<BossPattern> IBossTable.Patterns => BossPatterns;
    IReadOnlyList<SkillSpec> ISkillSpecTable.Specs => SkillSpecs;
}
