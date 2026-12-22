using System.Collections.Generic;
using UnityEngine;

// 해당 등급의 아이템 중 하나를 같은 확률로 뽑는다
public static class ItemPicker
{
    public static bool TryPick(IReadOnlyList<ItemData> items, BundleGrade grade, out ItemData picked)
    {
        picked = default;

        int count = 0;
        foreach (ItemData item in items)
        {
            if (item.Grade != grade) continue;

            count++;
            if (Random.Range(0, count) == 0) picked = item;
        }

        return count > 0;
    }
}
