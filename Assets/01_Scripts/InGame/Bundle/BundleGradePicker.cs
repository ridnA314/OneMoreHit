using System.Collections.Generic;
using UnityEngine;

// 가중치에 비례해 보따리 등급을 뽑는다
public static class BundleGradePicker
{
    public static bool TryPick(IReadOnlyList<BundleDropRate> dropRates, out BundleGrade grade)
    {
        grade = default;

        int totalWeight = 0;
        foreach (BundleDropRate dropRate in dropRates)
        {
            totalWeight += Mathf.Max(0, dropRate.Weight);
        }

        if (totalWeight <= 0) return false;

        int roll = Random.Range(0, totalWeight);
        foreach (BundleDropRate dropRate in dropRates)
        {
            int weight = Mathf.Max(0, dropRate.Weight);
            if (roll < weight)
            {
                grade = dropRate.Grade;
                return true;
            }

            roll -= weight;
        }

        return false;
    }
}
