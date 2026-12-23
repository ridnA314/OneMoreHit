using System;

// 강화를 한 번 산 기록. 필드 이름은 서버의 JSON과 같다
[Serializable]
public struct UpgradePurchase
{
    public UpgradeType Type;
    public int Stage;
    public int Level;
    public long Cost;

    // 산 때의 파밍 시간(초)
    public double Time;
}
