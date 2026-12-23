using System;

// 계정에 저장하는 배운 스킬 하나. 필드 이름은 서버의 JSON과 같다
[Serializable]
public struct SkillRecord
{
    public SkillType Type;
    public int Level;
}
