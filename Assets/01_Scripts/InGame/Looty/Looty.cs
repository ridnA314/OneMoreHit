using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class Looty : MonoBehaviour, IHealth
{
    // 초기 능력치. 서버의 기획 데이터가 있으면 그 값으로 바뀐다
    [SerializeField] private LootyStatus _status;

    // 치명타가 터졌을 때의 기본 피해 배수. 강화하면 더 커진다
    [SerializeField] private float _criticalMultiplier = 1.5f;
    [SerializeField] private Collider2D _footCollider;

    // 신성 공격의 피해 배수와, 되살아난 뒤 피해를 받지 않는 시간(초)
    private const float HolyMultiplier = 2f;
    private const float ReviveProtection = 1f;

    private readonly LootyStatus _statusModifier = new LootyStatus();
    private readonly LootyStatus _statusMultiplier = new LootyStatus();

    private float _damageReduction;
    private float _criticalChance;
    private float _criticalDamageBonus;
    private float _healthRegen;
    private float _holyChance;
    private float _reviveRatio;
    private float _protectedUntil;

    public float MoveSpeed => _status.MoveSpeed * (1 + _statusMultiplier.MoveSpeed) + _statusModifier.MoveSpeed;
    public float AttackPower => _status.AttackPower * (1 + _statusMultiplier.AttackPower) + _statusModifier.AttackPower;
    public float MaxHealth => _status.MaxHealth * (1 + _statusMultiplier.MaxHealth) + _statusModifier.MaxHealth;
    public float CurrentHealth => _status.CurrentHealth;

    public float BaseMoveSpeed => _status.MoveSpeed;

    // 발밑의 위치. 공격을 맞았는지는 이 점으로 가린다
    public Vector2 GroundPosition => transform.TransformPoint(_footCollider.offset);

    public event Action HealthChanged;

    // 잃은 체력과 공격이 온 위치
    public event Action<float, Vector2> Damaged;
    public event Action Revived;
    public event Action Died;

    private void Awake()
    {
        if (PlayerDataManager.GameData == null) return;

        // 현재 체력이 기획 데이터에 섞이지 않게 복사해서 쓴다
        LootyStatus initial = PlayerDataManager.GameData.Looty;
        _status = new LootyStatus
        {
            MaxHealth = initial.MaxHealth,
            AttackPower = initial.AttackPower,
            MoveSpeed = initial.MoveSpeed,
        };
    }

    private void Start()
    {
        //Test
        OnSpawn();
    }

    private void Update()
    {
        if (_healthRegen <= 0f || CurrentHealth >= MaxHealth || !GameFlowManager.Instance.IsPlaying) return;

        SetHealth(CurrentHealth + _healthRegen * Time.deltaTime);
    }

    public void OnSpawn()
    {
        ResetStatus();
    }

    // 전투 효과는 마왕전에서만 적용한다
    public void EnterBattle(Vector2 position)
    {
        _statusMultiplier.AttackPower = UpgradeManager.GetBonus(UpgradeCombatEffect.Damage);
        _statusMultiplier.MaxHealth = UpgradeManager.GetBonus(UpgradeCombatEffect.MaxHealth);
        _statusMultiplier.MoveSpeed = UpgradeManager.GetBonus(UpgradeCombatEffect.MoveSpeed);
        _damageReduction = Mathf.Clamp01(UpgradeManager.GetBonus(UpgradeCombatEffect.DamageReduction));
        _criticalChance = UpgradeManager.GetBonus(UpgradeCombatEffect.CriticalChance);
        _criticalDamageBonus = UpgradeManager.GetBonus(UpgradeCombatEffect.CriticalDamage);
        _healthRegen = UpgradeManager.GetBonus(UpgradeCombatEffect.HealthRegen);

        _statusModifier.MaxHealth = SkillManager.GetValue(SkillType.MaxHealth);
        _statusModifier.AttackPower = SkillManager.GetValue(SkillType.AttackPower);
        _holyChance = SkillManager.GetValue(SkillType.HolyAttack);
        _reviveRatio = SkillManager.GetValue(SkillType.Revive);

        GetComponent<LootyMove>().EnterBattle(position);
        ResetStatus();
    }

    // 이번 타격의 피해량을 정한다. 치명타와 신성 공격은 따로 뽑고 함께 터지면 곱한다
    public float RollDamage(out bool isCritical, out bool isHoly)
    {
        isCritical = Random.value < _criticalChance;
        isHoly = Random.value < _holyChance;

        float damage = AttackPower;
        if (isCritical) damage *= _criticalMultiplier + _criticalDamageBonus;
        if (isHoly) damage *= HolyMultiplier;
        return damage;
    }

    // source는 공격이 온 위치다. 그 반대쪽으로 밀려난다
    public void TakeDamage(float damage, Vector2 source)
    {
        if (CurrentHealth <= 0f || !GameFlowManager.Instance.IsPlaying || Time.time < _protectedUntil) return;

        damage *= 1f - _damageReduction;
        SetHealth(CurrentHealth - damage);
        Damaged?.Invoke(damage, source);
        if (CurrentHealth > 0f) return;

        if (_reviveRatio > 0f) Revive();
        else Died?.Invoke();
    }

    // 마왕전마다 한 번만 되살아난다
    private void Revive()
    {
        SetHealth(MaxHealth * _reviveRatio);
        _reviveRatio = 0f;
        _protectedUntil = Time.time + ReviveProtection;
        Revived?.Invoke();
    }

    private void ResetStatus()
    {
        if (_status == null)
        {
            _status = new LootyStatus();
        }

        SetHealth(MaxHealth);
    }

    private void SetHealth(float health)
    {
        _status.CurrentHealth = Mathf.Clamp(health, 0f, MaxHealth);
        HealthChanged?.Invoke();
    }
}
