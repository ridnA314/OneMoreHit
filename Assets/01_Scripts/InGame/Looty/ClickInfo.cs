using UnityEngine;

public enum ClickType
{
    Manul,
    Auto,

    // 마왕을 부르려고 마구 때리는 연출. 눈물 게이지를 채우지 않는다
    BossCall,
}

public readonly struct ClickInfo
{
    public double Damage { get; }
    public Vector2 HitPosition { get; }
    public ClickType ClickType { get; }
    public bool IsCritical { get; }
    public bool IsHoly { get; }

    public ClickInfo(double damage, Vector2 hitPosition, ClickType clickType, bool isCritical = false,
        bool isHoly = false)
    {
        Damage = damage;
        HitPosition = hitPosition;
        ClickType = clickType;
        IsCritical = isCritical;
        IsHoly = isHoly;
    }
}