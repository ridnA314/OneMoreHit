using System;

// 아이템 하나를 RequiredCount개 얻으면 도감에서 받는 스킬 포인트. 서버 응답도 그대로 담을 수 있도록 에셋 참조를 넣지 않는다
[Serializable]
public struct CodexReward
{
    // 1이면 최초 획득 보상이라 모든 회차를 통틀어 한 번만 받는다. 나머지는 회차마다 다시 받는다
    public int RequiredCount;
    public int SkillPoint;

    public readonly bool IsFirst => RequiredCount == 1;
}
