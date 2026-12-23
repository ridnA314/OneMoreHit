using System.Collections.Generic;

// 스킬의 비용과 수치를 주는 곳. 로컬 SO와 서버 데이터가 구현한다
public interface ISkillSpecTable
{
    IReadOnlyList<SkillSpec> Specs { get; }
}
