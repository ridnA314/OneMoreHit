using System;
using System.Collections.Generic;

// 상황별 대사를 주는 곳. 로컬 SO와 서버 데이터가 구현한다
public interface ISpeechTable<TSituation> where TSituation : struct, Enum
{
    IReadOnlyList<Speech<TSituation>> Speeches { get; }
}
