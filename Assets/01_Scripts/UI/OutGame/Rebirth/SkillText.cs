using System.Globalization;
using UnityEngine;

// 스킬 데이터를 화면에 보일 글로 바꾼다
public static class SkillText
{
    public const string StarName = "환생의 별";
    public const string StarDescription = "여신이 준 새로운 삶의 시작점";
    public const string MaxLevel = "최대 레벨";

    public static string GetName(SkillType type)
    {
        switch (type)
        {
            case SkillType.MaxHealth:
                return "용사의 심장";
            case SkillType.AttackPower:
                return "용사의 힘";
            case SkillType.HolyAttack:
                return "신성 공격";
            case SkillType.Revive:
                return "여신의 가호";
            case SkillType.FairyCount:
                return "요정 소환";
            case SkillType.FairySpeed:
                return "요정의 날갯짓";
            case SkillType.SweepAttack:
                return "훑기 타격";
            case SkillType.SweepOpen:
                return "훑기 개봉";
            case SkillType.AutoOpen:
                return "자동 개봉";
            case SkillType.SweepSell:
                return "훑기 판매";
            case SkillType.AutoSell:
                return "자동 판매";
            case SkillType.ItemValue:
                return "보물 감정";
            case SkillType.StartGold:
                return "여신의 종잣돈";
            case SkillType.GlitchBundle:
                return "글리치 보따리";
            case SkillType.HolyBundle:
                return "신성 보따리";
            default:
                return "느려진 모래시계";
        }
    }

    public static string GetDescription(SkillType type)
    {
        switch (type)
        {
            case SkillType.MaxHealth:
                return "마왕전에서 최대 체력 증가";
            case SkillType.AttackPower:
                return "마왕전에서 공격력 증가";
            case SkillType.HolyAttack:
                return "마왕에게 2배 피해를 줄 확률";
            case SkillType.Revive:
                return "마왕전에서 쓰러지면 한 번 되살아난다";
            case SkillType.FairyCount:
                return "마몽을 자동으로 때리는 요정";
            case SkillType.FairySpeed:
                return "요정이 때리는 간격";
            case SkillType.SweepAttack:
                return "마우스로 훑기만 해도 마몽을 때린다";
            case SkillType.SweepOpen:
                return "마우스로 훑기만 해도 보따리가 열린다";
            case SkillType.AutoOpen:
                return "보따리가 저절로 열린다";
            case SkillType.SweepSell:
                return "마우스로 훑기만 해도 아이템이 팔린다";
            case SkillType.AutoSell:
                return "아이템이 저절로 팔린다";
            case SkillType.ItemValue:
                return "모든 아이템의 가치 증가";
            case SkillType.StartGold:
                return "환생할 때 갖고 시작하는 골드";
            case SkillType.GlitchBundle:
                return "열면 하나 더 나오는 보따리의 등장 확률";
            case SkillType.HolyBundle:
                return "아이템 가치가 2배인 보따리의 등장 확률";
            default:
                return "마왕이 오기까지의 시간 증가";
        }
    }

    // 현재 → 다음 수치. 최대 레벨이면 현재만, 켜고 끄기만 하는 스킬이면 빈 글이다
    public static string GetChange(SkillType type, float current, bool hasNext, float next)
    {
        if (IsToggle(type)) return string.Empty;
        if (!hasNext) return GetValue(type, current);

        // 배우기 전에도 요정은 기본 간격으로 때린다
        if (type == SkillType.FairySpeed && Mathf.Approximately(current, 0f)) current = FairySpawner.DefaultInterval;

        return GetValue(type, current) + " → " + GetValue(type, next);
    }

    public static string GetLevel(int level)
    {
        return level == 0 ? "미습득" : "Lv. " + level.ToString(CultureInfo.InvariantCulture);
    }

    public static string GetCost(int cost)
    {
        return $"비용 {cost.ToString(CultureInfo.InvariantCulture)}P";
    }

    public static string GetCondition(SkillType parent)
    {
        return $"{GetName(parent)} 습득 시 해금";
    }

    private static bool IsToggle(SkillType type)
    {
        return type == SkillType.SweepOpen || type == SkillType.AutoOpen
            || type == SkillType.SweepSell || type == SkillType.AutoSell || type == SkillType.SweepAttack;
    }

    private static string GetValue(SkillType type, float value)
    {
        // 아직 배우지 않은 상태는 부호나 단위 없이 0으로 쓴다
        if (Mathf.Approximately(value, 0f)) return "0";

        string number = value.ToString("#,0.##", CultureInfo.InvariantCulture);
        switch (type)
        {
            case SkillType.MaxHealth:
            case SkillType.AttackPower:
                return "+" + number;
            case SkillType.FairyCount:
                return number + "마리";
            case SkillType.FairySpeed:
                return number + "초";
            case SkillType.FarmingTime:
                return "+" + number + "초";
            case SkillType.StartGold:
                return number + "G";
            case SkillType.ItemValue:
                return "+" + GetPercent(value) + "%p";
            case SkillType.Revive:
                return "체력 " + GetPercent(value) + "%";
            default:
                return GetPercent(value) + "%";
        }
    }

    private static string GetPercent(float ratio)
    {
        return (ratio * 100f).ToString("0.#", CultureInfo.InvariantCulture);
    }
}
