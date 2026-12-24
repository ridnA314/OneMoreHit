using System;

// 패턴 하나의 수치. 서버 응답도 그대로 담을 수 있도록 에셋 참조를 넣지 않는다. 거리는 GroundArea로 잰다
[Serializable]
public struct BossPattern
{
    public BossPatternType Pattern;

    // 마왕의 공격력에 곱하는 피해 배수
    public float DamageMultiplier;

    // Looty와의 거리가 이 사이일 때만 고른다
    public float MinRange;
    public float MaxRange;

    // 피해를 주는 반경
    public float HitRange;

    // 멈춰 서서 전조를 보이는 시간(초). 0이면 바로 공격한다
    public float Windup;

    // 다시 쓸 수 있을 때까지의 시간(초)
    public float Cooldown;

    // 쓸 수 있는 패턴이 여럿이면 이 값에 비례해 고른다
    public int Weight;

    // 남은 체력의 비율이 이 값 이하일 때만 고른다. 0이면 체력과 상관없이 고른다
    public float HealthThreshold;

    // 기를 모으는 동안 이만큼 맞으면 패턴이 끊기고 그로기에 빠진다. 0이면 끊기지 않는다
    public int BreakHits;

    // 그로기에 빠져 무릎을 꿇고 있는 시간(초). 쓰러지고 일어나는 동작은 더해진다
    public float GroggyDuration;

    // Looty가 MaxRange 안에 이만큼(초) 붙어 있어야 쓴다. 조건이 차면 가중치와 상관없이 먼저 고른다. 0이면 따지지 않는다
    public float CloseDuration;
}
