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

    // 배운 스킬. 환생해도 남는다
    public List<SkillRecord> Skills;

    // 환생 포인트를 정산하고 아직 새 회차를 시작하지 않았는지. true면 로그인한 뒤 환생 씬으로 간다
    public bool IsRebirthing;

    // 게임에 처음 들어가면 뜨는 조작 안내를 확인했는지. 진행도가 아니므로 새로 시작해도 남는다
    public bool IsGuideSeen;
}
