using System;
using System.Collections.Generic;

// 지금 쓸 수 있는 패턴 중 하나를 가중치에 비례해 뽑는다. Looty가 오래 붙어 있어서 쓰는 패턴은 언제나 먼저 고른다
public static class BossPatternPicker
{
    public static bool TryPick(IReadOnlyList<BossPattern> patterns, float distance, float healthRatio,
        Predicate<BossPattern> isReady, out BossPattern picked)
    {
        picked = default;

        int totalWeight = 0;
        foreach (BossPattern pattern in patterns)
        {
            if (pattern.Weight <= 0 || distance < pattern.MinRange || distance > pattern.MaxRange) continue;
            if (pattern.HealthThreshold > 0f && healthRatio > pattern.HealthThreshold) continue;
            if (!isReady(pattern)) continue;

            if (pattern.CloseDuration > 0f)
            {
                picked = pattern;
                return true;
            }

            totalWeight += pattern.Weight;
            if (UnityEngine.Random.Range(0, totalWeight) < pattern.Weight) picked = pattern;
        }

        return totalWeight > 0;
    }
}
