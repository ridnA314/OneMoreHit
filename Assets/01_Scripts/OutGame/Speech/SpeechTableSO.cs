using System;
using System.Collections.Generic;
using UnityEngine;

// 상황별 대사의 로컬 값. 상황의 종류는 캐릭터마다 enum으로 정한다
public abstract class SpeechTableSO<TSituation> : ScriptableObject, ISpeechTable<TSituation>
    where TSituation : struct, Enum
{
    [SerializeField] private List<Speech<TSituation>> _speeches = new List<Speech<TSituation>>();

    public IReadOnlyList<Speech<TSituation>> Speeches => _speeches;
}
