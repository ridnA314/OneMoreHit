// 마왕의 공격 패턴. 이름과 순서는 서버의 enum, DB의 enum과 같아야 한다
public enum BossPatternType
{
    // 바라보는 쪽을 할퀸다
    Attack,

    // 발을 굴러 주변을 모두 때린다
    Stomp,

    // Looty가 있던 자리에 운석을 떨어뜨린다
    MeteorFall,

    // 양단. Looty가 있던 자리로 뛰어올라 검으로 내려친다
    Breaker,

    // 발악. 체력이 얼마 남지 않으면 에너지포를 쏘며 한 바퀴 돈다
    Nova,

    // 충격파. 기를 모아 땅을 내려쳐 넓게 퍼뜨린다. 기를 모으는 동안 많이 맞으면 끊기고 그로기에 빠진다
    ShockWave,

    // 백스텝 투사체. Looty가 오래 붙어 있으면 뒤로 크게 뛰며 마법탄을 부채꼴로 쏜다
    RetreatShot,
}
