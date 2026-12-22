using System;
using System.Collections.Generic;
using UnityEngine;

// 강화 단계별 아이콘. 수치 테이블이 서버로 옮겨 가도 아이콘은 로컬에 남는다
[CreateAssetMenu(fileName = "UpgradeSpriteTable", menuName = "OneMoreHit/Upgrade Sprite Table")]
public class UpgradeSpriteTableSO : ScriptableObject
{
    [Serializable]
    private struct Entry
    {
        public UpgradeType Type;
        public int Stage;
        public Sprite Sprite;
    }

    [SerializeField] private List<Entry> _entries = new List<Entry>();

    public bool TryGetSprite(UpgradeType type, int stage, out Sprite sprite)
    {
        foreach (Entry entry in _entries)
        {
            if (entry.Type != type || entry.Stage != stage) continue;

            sprite = entry.Sprite;
            return sprite != null;
        }

        sprite = null;
        return false;
    }
}
