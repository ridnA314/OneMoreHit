using System;

// 회차의 어느 시점까지의 누적값. 필드 이름은 서버의 JSON과 같다
[Serializable]
public struct PlayRunSample
{
    // 파밍 시간(초)
    public double Time;
    public long EarnedGold;
    public long Clicks;
    public int OpenedBundles;
    public int SoldItems;
}
