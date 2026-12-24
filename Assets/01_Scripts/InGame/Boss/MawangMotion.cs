// 이름은 Mawang.controller의 상태 이름 앞부분과 같다(예: Stomping_West)
public enum MawangMotion
{
    Idle,
    Walking,
    Attacking,
    Stomping,
    MeteorPulling,
    Breaking,

    // 언제나 오른쪽에서 시작해 한 바퀴 돌므로 East만 있다
    NovaCasting,
}
