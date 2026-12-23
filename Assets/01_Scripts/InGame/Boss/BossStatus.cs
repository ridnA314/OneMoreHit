using System;

// 마왕의 능력치. 서버 응답도 그대로 담을 수 있도록 에셋 참조를 넣지 않는다
[Serializable]
public struct BossStatus
{
    public float MaxHealth;
    public float AttackPower;
    public float MoveSpeed;

    // 패턴 하나를 끝내고 다음 패턴을 고를 때까지 쫓아가기만 하는 시간(초)
    public float ActionInterval;
}
