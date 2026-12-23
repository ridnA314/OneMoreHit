// 이름과 순서가 서버의 enum, DB의 skill_type과 같아야 한다. 순서로 저장하므로 새 스킬은 맨 뒤에만 추가한다
public enum SkillType
{
    // 전투. 마왕전에서만 적용한다
    MaxHealth,
    AttackPower,
    HolyAttack,
    Revive,

    // 요정과 자동화
    FairyCount,
    FairySpeed,
    SweepOpen,
    AutoOpen,
    SweepSell,
    AutoSell,

    // 보물
    ItemValue,
    StartGold,
    GlitchBundle,
    HolyBundle,
    FarmingTime,

    // 요정과 자동화 갈래에 나중에 추가했다
    SweepAttack,
}
