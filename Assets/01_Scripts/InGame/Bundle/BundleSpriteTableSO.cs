using System;
using System.Collections.Generic;
using UnityEngine;

// 보따리 등급별 스프라이트
[CreateAssetMenu(fileName = "BundleSpriteTable", menuName = "OneMoreHit/Bundle Sprite Table")]
public class BundleSpriteTableSO : ScriptableObject
{
    [Serializable]
    private struct Entry
    {
        public BundleGrade Grade;
        public Sprite Sprite;
    }

    [SerializeField] private List<Entry> _entries = new List<Entry>();

    public bool TryGetSprite(BundleGrade grade, out Sprite sprite)
    {
        foreach (Entry entry in _entries)
        {
            if (entry.Grade != grade) continue;

            sprite = entry.Sprite;
            return sprite != null;
        }

        sprite = null;
        return false;
    }
}
