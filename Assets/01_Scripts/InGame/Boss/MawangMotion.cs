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

    // 정면 그림만 있어 South만 있다. 그로기는 무너짐 → 되풀이 → 일어남으로 나뉜다
    ShockWaving,
    Collapsing,
    Groggy,
    Recovering,

    Retreating,
}
