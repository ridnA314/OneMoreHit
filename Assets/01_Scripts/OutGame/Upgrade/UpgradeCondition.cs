using System;

// 해금 조건. 해당 강화가 이 단계의 이 레벨에 이르러야 한다. Stage가 0이면 조건이 없다
[Serializable]
public struct UpgradeCondition
{
    public UpgradeType Type;
    public int Stage;
    public int Level;

    public bool IsNone => Stage <= 0;
}
