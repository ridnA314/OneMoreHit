using System;

// 강화 한 번(레벨 하나)의 수치. 서버 응답도 그대로 담을 수 있도록 에셋 참조를 넣지 않는다
[Serializable]
public struct UpgradeSpec
{
    public UpgradeType Type;
    public int Stage;

    // 사고 나면 되는 레벨
    public int Level;
    public long Cost;
    public UpgradeCondition UnlockCondition;

    public UpgradeEffect Effect;

    // ItemValue, BundleWeight에서만 쓴다
    public BundleGrade Grade;
    public float Value;

    public UpgradeCombatEffect CombatEffect;
    public float CombatValue;
}
