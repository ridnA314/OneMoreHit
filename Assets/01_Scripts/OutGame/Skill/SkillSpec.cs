using System;

// 스킬 한 레벨의 비용과 수치. 서버 응답도 그대로 담을 수 있도록 에셋 참조를 넣지 않는다
[Serializable]
public struct SkillSpec
{
    public SkillType Type;

    // 사고 나면 되는 레벨
    public int Level;

    // 환생 포인트
    public int Cost;

    // 그 레벨의 총 수치. 레벨끼리 더하지 않는다
    public float Value;
}
