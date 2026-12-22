using System;
using System.Collections.Generic;
using UnityEngine;

// 아이템 Id별 스프라이트
[CreateAssetMenu(fileName = "ItemSpriteTable", menuName = "OneMoreHit/Item Sprite Table")]
public class ItemSpriteTableSO : ScriptableObject
{
    [Serializable]
    private struct Entry
    {
        public string Id;
        public Sprite Sprite;
    }

    [SerializeField] private List<Entry> _entries = new List<Entry>();

    public bool TryGetSprite(string id, out Sprite sprite)
    {
        foreach (Entry entry in _entries)
        {
            if (entry.Id != id) continue;

            sprite = entry.Sprite;
            return sprite != null;
        }

        sprite = null;
        return false;
    }
}
