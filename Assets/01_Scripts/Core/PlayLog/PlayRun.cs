using System;
using System.Collections.Generic;

// 밸런스를 조정할 때 보는 한 회차의 기록. 필드 이름은 서버의 JSON과 같다
[Serializable]
public class PlayRun
{
    public int RunCount;

    // 기록을 시작한 때의 게임 버전
    public string AppVersion;
    public PlayRunResult Result;

    // 기록을 시작한 때의 파밍 시간(초). 0보다 크면 회차 중간에 동의한 것이라 앞부분이 없다
    public double RecordedFrom;
    public double FarmingTime;

    public long EarnedGold;
    public long Clicks;
    public int SpawnedBundles;
    public int OpenedBundles;
    public int SoldItems;

    // 이번 회차에 갖고 있던 스킬
    public List<SkillRecord> Skills = new List<SkillRecord>();

    // 산 순서대로 쌓인다
    public List<UpgradePurchase> Purchases = new List<UpgradePurchase>();
    public List<PlayRunSample> Timeline = new List<PlayRunSample>();

    // 마왕전에 들어간 횟수. 도중에 끄고 다시 들어가면 는다. 아래 값은 마지막 마왕전의 것이다
    public int BossTries;
    public double BossTime;
    public float BossHealth;
    public float BossMaxHealth;
    public float LootyHealth;
    public float LootyMaxHealth;
}
