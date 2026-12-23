using System.Collections.Generic;

// 마왕 수치의 출처. 서버에서 받은 GameData가 구현하고, 로그인 없이 재생할 때는 SO가 대신한다
public interface IBossTable
{
    BossStatus Status { get; }
    IReadOnlyList<BossPattern> Patterns { get; }
}
