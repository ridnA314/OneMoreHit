using System.Collections.Generic;

// 보따리 등급별 등장 가중치의 출처. 지금은 SO가 구현하고, 서버 데이터도 이 인터페이스로 제공한다
public interface IBundleDropTable
{
    IReadOnlyList<BundleDropRate> DropRates { get; }
}
