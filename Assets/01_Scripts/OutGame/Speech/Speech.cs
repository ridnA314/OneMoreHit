using System;
using UnityEngine;

// 대사 하나와 그 대사를 하는 상황. 서버 응답도 그대로 담을 수 있도록 에셋 참조를 넣지 않는다
[Serializable]
public struct Speech<TSituation> where TSituation : struct, Enum
{
    public TSituation Situation;
    [TextArea] public string Line;
}
