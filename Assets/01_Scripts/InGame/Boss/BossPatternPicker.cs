using System;
using System.Collections.Generic;

// 지금 쓸 수 있는 패턴 중 하나를 가중치에 비례해 뽑는다
public static class BossPatternPicker
{
    public static bool TryPick(IReadOnlyList<BossPattern> patterns, float distance,
        Predicate<BossPatternType> isReady, out BossPattern picked)
    {
        picked = default;

        int totalWeight = 0;
        foreach (BossPattern pattern in patterns)
        {
            if (pattern.Weight <= 0 || distance < pattern.MinRange || distance > pattern.MaxRange) continue;
            if (!isReady(pattern.Pattern)) continue;

            totalWeight += pattern.Weight;
            if (UnityEngine.Random.Range(0, totalWeight) < pattern.Weight) picked = pattern;
        }

        return totalWeight > 0;
    }
}
