using System;
using System.Collections.Generic;
using System.Linq;

// 상황에 맞는 대사가 여럿이면 그중 하나를 무작위로 고른다
public static class SpeechPicker
{
    // 그 상황의 대사가 없으면 false
    public static bool TryPick<TSituation>(ISpeechTable<TSituation> table, TSituation situation, out string line)
        where TSituation : struct, Enum
    {
        List<Speech<TSituation>> speeches = table.Speeches
            .Where(speech => EqualityComparer<TSituation>.Default.Equals(speech.Situation, situation))
            .ToList();
        line = speeches.Count == 0 ? null : speeches[UnityEngine.Random.Range(0, speeches.Count)].Line;
        return line != null;
    }
}
