// 효과음의 종류. SoundTable과 버튼이 순서를 숫자로 저장하므로 새 종류는 맨 뒤에 넣는다
public enum SfxType
{
    // 버튼
    TitleHover,
    TitleClick,
    MainHover,
    MainClick,
    RebirthHover,
    RebirthClick,

    // 계정
    SignUpSuccess,
    SignUpFail,
    LogInSuccess,
    LogInFail,

    // 마몽. Whimper는 맞을 때의 "우엥", Cry는 눈물 게이지가 가득 찼을 때의 울음이다
    MamongHit,
    MamongWhimper,
    MamongCry,

    // 파밍과 강화
    BundleSpawn,
    BundleOpen,
    ItemSell,
    UpgradeSuccess,

    // 마왕전
    LootyHit,
    LootyHeavyHit,
    MawangHit,
    MawangAttack,
    MawangStomp,
    MeteorSummon,
    MeteorImpact,
    SwordSummon,
    SwordPlant,

    // 검을 뽑아 내려칠 때까지 한 소리다
    SwordSlam,
    MawangFall,

    // 결과와 환생
    GameOver,
    GameClear,
    Rebirth,

    // 강화 화면에서 대장장이 리벳을 눌렀을 때의 타격음과 목소리
    RivetHit,
    RivetHitVoice,

    // 마왕의 충격파. Charge는 기를 모으는 동안 이어지고, Crack은 그동안 맞을 때마다 난다
    ShockWaveCharge,
    ShockWaveCrack,
    ShockWaveBurst,

    // 마왕의 그로기. 모으던 기가 깨지는 소리와 무릎을 꿇는 소리
    MawangShatter,
    MawangKneel,

    // 마왕의 백스텝 투사체. 뛰어오르고, 마법탄을 쏘고, 땅을 짚는 소리
    RetreatLeap,
    RetreatVolley,
    RetreatLand,
}
