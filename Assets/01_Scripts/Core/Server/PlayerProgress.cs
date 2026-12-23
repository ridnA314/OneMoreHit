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

    // 한 번이라도 얻은 아이템의 도감 기록
    public List<CodexRecord> Codex;
}
