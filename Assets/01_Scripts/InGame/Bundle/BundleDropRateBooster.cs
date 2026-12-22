using System.Collections.Generic;
using UnityEngine;

// 강화한 만큼 등급별 등장 가중치를 올린다
public static class BundleDropRateBooster
{
    public static List<BundleDropRate> Apply(IReadOnlyList<BundleDropRate> dropRates)
    {
        List<BundleDropRate> boosted = new List<BundleDropRate>(dropRates);
        for (int i = 0; i < boosted.Count; i++)
        {
            BundleDropRate dropRate = boosted[i];
            float bonus = UpgradeManager.GetBonus(UpgradeEffect.BundleWeight, dropRate.Grade);
            dropRate.Weight = Mathf.RoundToInt(dropRate.Weight * (1f + bonus));
            boosted[i] = dropRate;
        }

        return boosted;
    }
}
