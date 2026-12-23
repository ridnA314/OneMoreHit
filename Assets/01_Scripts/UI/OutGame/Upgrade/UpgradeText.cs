using System.Globalization;
using UnityEngine;

// 강화 데이터를 화면에 보일 글로 바꾼다
public static class UpgradeText
{
    public static string GetTypeName(UpgradeType type)
    {
        switch (type)
        {
            case UpgradeType.Weapon:
                return "용사의 망치";
            case UpgradeType.Helmet:
                return "용사의 투구";
            case UpgradeType.Ring:
                return "용사의 반지";
            case UpgradeType.Cape:
                return "용사의 망토";
            default:
                return "용사의 부적";
        }
    }

    public static string GetDescription(UpgradeSpec spec)
    {
        switch (spec.Effect)
        {
            case UpgradeEffect.TearGaugeReduction:
                return "필요한 눈물 게이지";
            case UpgradeEffect.ItemValue:
                return GetGradeName(spec.Grade) + " 아이템의 가치";
            case UpgradeEffect.BundleWeight:
                return GetGradeName(spec.Grade) + " 보따리 등장 가중치";
            case UpgradeEffect.ItemCount:
                return "보따리 하나에서 나오는 아이템";
            default:
                return "한 번에 나오는 보따리";
        }
    }

    public static string GetValue(UpgradeEffect effect, float value)
    {
        // 아직 강화하지 않은 상태는 부호 없이 0으로 쓴다
        if (Mathf.Approximately(value, 0f)) return "0";

        switch (effect)
        {
            case UpgradeEffect.TearGaugeReduction:
                return "-" + value.ToString("0.#", CultureInfo.InvariantCulture);
            case UpgradeEffect.BundleCount:
            case UpgradeEffect.ItemCount:
                return "+" + value.ToString("0.#", CultureInfo.InvariantCulture) + "개";
            default:
                return "+" + Mathf.RoundToInt(value * 100f).ToString(CultureInfo.InvariantCulture) + "%p";
        }
    }

    public static string GetCondition(UpgradeCondition condition)
    {
        return $"{GetTypeName(condition.Type)} {condition.Stage}단계 Lv.{condition.Level} 달성 시 해금";
    }

    private static string GetGradeName(BundleGrade grade)
    {
        switch (grade)
        {
            case BundleGrade.Common:
                return "일반";
            case BundleGrade.Rare:
                return "희귀";
            case BundleGrade.Epic:
                return "영웅";
            case BundleGrade.Legendary:
                return "전설";
            default:
                return "신화";
        }
    }
}
