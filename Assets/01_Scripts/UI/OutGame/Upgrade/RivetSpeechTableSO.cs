using System;
using System.Collections.Generic;
using UnityEngine;

public enum RivetSituation
{
    // 강화 화면을 열었을 때. 살 수 있는 강화가 있는지에 따라 나뉜다
    GreetAffordable,
    GreetPoor,

    Purchased,
    Completed,
    AllCompleted,
    NotEnoughGold,

    // 리벳을 눌렀을 때
    Tapped,

    // 잠긴 강화를 눌렀을 때
    Locked,
}

// 상황별 리벳의 대사. 여러 줄이면 그중 하나를 무작위로 고른다
[CreateAssetMenu(fileName = "RivetSpeechTable", menuName = "OneMoreHit/Rivet Speech Table")]
public class RivetSpeechTableSO : ScriptableObject
{
    [Serializable]
    private struct Entry
    {
        public RivetSituation Situation;
        [TextArea] public string[] Lines;
    }

    [SerializeField] private List<Entry> _entries = new List<Entry>();

    public bool TryPickLine(RivetSituation situation, out string line)
    {
        line = null;
        foreach (Entry entry in _entries)
        {
            if (entry.Situation != situation || entry.Lines == null || entry.Lines.Length == 0) continue;

            line = entry.Lines[UnityEngine.Random.Range(0, entry.Lines.Length)];
            return true;
        }

        return false;
    }
}
