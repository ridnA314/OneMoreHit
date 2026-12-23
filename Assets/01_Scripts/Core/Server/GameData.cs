using System;
using System.Collections.Generic;

// 서버에서 받은 기획 데이터. 필드 이름은 서버의 JSON과 같다
[Serializable]
public class GameData : IUpgradeSpecTable, IBundleDropTable, IItemTable, ICodexRewardTable
{
    public int MaxTearGauge;
    public LootyStatus Looty;
    public List<BundleDropRate> DropRates;
    public List<ItemData> Items;
    public List<UpgradeSpec> Specs;
    public List<CodexReward> CodexRewards;

    IReadOnlyList<BundleDropRate> IBundleDropTable.DropRates => DropRates;
    IReadOnlyList<ItemData> IItemTable.Items => Items;
    IReadOnlyList<UpgradeSpec> IUpgradeSpecTable.Specs => Specs;
    IReadOnlyList<CodexReward> ICodexRewardTable.Rewards => CodexRewards;
}
