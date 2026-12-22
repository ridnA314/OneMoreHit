using System.Collections.Generic;

// 강화 수치의 출처. 지금은 SO가 구현하고, 서버 Spec Table도 이 인터페이스로 제공한다
public interface IUpgradeSpecTable
{
    IReadOnlyList<UpgradeSpec> Specs { get; }
}
