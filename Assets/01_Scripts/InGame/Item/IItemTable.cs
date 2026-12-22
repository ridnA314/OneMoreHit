using System.Collections.Generic;

// 아이템 목록의 출처. 지금은 SO가 구현하고, 서버 데이터도 이 인터페이스로 제공한다
public interface IItemTable
{
    IReadOnlyList<ItemData> Items { get; }
}
