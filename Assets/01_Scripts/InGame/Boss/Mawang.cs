using System;
using System.Collections.Generic;
using UnityEngine;

// 마왕의 능력치와 체력. 움직임과 패턴은 MawangController가 맡는다. 위치의 기준은 발밑이다
public class Mawang : MonoBehaviour, IHealth, IHittable
{
    // 서버의 기획 데이터가 있으면 그 값으로 바뀐다
    [SerializeField] private BossTableSO _localTable;

    private IHitReaction[] _hitReactions;
    private BossStatus _status;

    public IReadOnlyList<BossPattern> Patterns { get; private set; }
    public float CurrentHealth { get; private set; }
    public float MaxHealth => _status.MaxHealth;
    public float HealthRatio => CurrentHealth / MaxHealth;
    public float AttackPower => _status.AttackPower;
    public float MoveSpeed => _status.MoveSpeed;
    public float ActionInterval => _status.ActionInterval;

    public event Action HealthChanged;

    // 맞고도 쓰러지지 않았을 때만 알린다
    public event Action Damaged;
    public event Action Died;

    private void Awake()
    {
        _hitReactions = GetComponents<IHitReaction>();

        GameData gameData = PlayerDataManager.GameData;
        IBossTable table = gameData != null && gameData.HasBoss ? gameData : (IBossTable)_localTable;
        _status = table.Status;
        Patterns = table.Patterns;
        CurrentHealth = MaxHealth;
    }

    public void Hit(ClickInfo clickInfo)
    {
        if (CurrentHealth <= 0f || !GameFlowManager.Instance.IsPlaying) return;

        foreach (IHitReaction hitReaction in _hitReactions)
        {
            hitReaction.React(clickInfo);
        }

        CurrentHealth = Mathf.Max(0f, CurrentHealth - (float)clickInfo.Damage);
        HealthChanged?.Invoke();
        if (CurrentHealth <= 0f) Died?.Invoke();
        else Damaged?.Invoke();
    }
}
