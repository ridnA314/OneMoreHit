using System;
using System.Collections.Generic;

// 계정에 저장하는 진행도. 필드 이름은 서버의 JSON과 같다
[Serializable]
public class PlayerProgress
{
    public long Gold;
    public long AccumulatedGold;

    // 초
    public double PlayTime;
    public int SkillPoint;

    // 종류별로 강화를 산 횟수
    public int WeaponUpgrades;
    public int HelmetUpgrades;
    public int RingUpgrades;
    public int AmuletUpgrades;
    public int CapeUpgrades;

    // 한 번이라도 얻은 아이템의 도감 기록
    public List<CodexRecord> Codex;

    // 지금 몇 번째 회차인지. 첫 회차는 1이다
    public int RunCount;

    // 이번 회차에 파밍한 시간(초)
    public double RunTime;

    // 모든 회차를 더한 강화 횟수와 클릭 수
    public int TotalUpgrades;
    public long TotalClicks;
}
