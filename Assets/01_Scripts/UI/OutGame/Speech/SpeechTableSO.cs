using System;
using System.Collections.Generic;
using UnityEngine;

// 상황별 대사. 여러 줄이면 그중 하나를 무작위로 고른다. 상황의 종류는 캐릭터마다 enum으로 정한다
public abstract class SpeechTableSO<TSituation> : ScriptableObject where TSituation : struct, Enum
{
    [Serializable]
    private struct Entry
    {
        public TSituation Situation;
        [TextArea] public string[] Lines;
    }

    [SerializeField] private List<Entry> _entries = new List<Entry>();

    // 행이 없거나 대사가 빈 상황이면 false
    public bool TryPickLine(TSituation situation, out string line)
    {
        line = null;
        foreach (Entry entry in _entries)
        {
            if (!EqualityComparer<TSituation>.Default.Equals(entry.Situation, situation)) continue;
            if (entry.Lines == null || entry.Lines.Length == 0) continue;

            line = entry.Lines[UnityEngine.Random.Range(0, entry.Lines.Length)];
            return true;
        }

        return false;
    }
}
