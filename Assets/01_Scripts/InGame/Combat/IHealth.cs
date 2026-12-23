using System;

// 체력이 있는 대상. 체력 바가 읽는다
public interface IHealth
{
    float CurrentHealth { get; }
    float MaxHealth { get; }

    event Action HealthChanged;
}
