using UnityEngine;

// 마왕에게 지면 환생 포인트를 정산하고, 환생하면 회차를 초기화한다. GameScene과 RebirthScene에 하나씩 둔다
[DefaultExecutionOrder(-100)]
public class RebirthManager : SingletonBehaviour<RebirthManager>
{
    // 마왕의 최대 체력을 이만큼 깎을 때마다 1포인트
    private const float DamageRatioPerPoint = 0.1f;
    private const int MinPoint = 1;

    // GameScene에만 있다
    [SerializeField] private Mawang _mawang;

    private bool _isRunReset;

    // 정산을 마치고 아직 새 회차를 시작하지 않았는지
    public bool IsRebirthing { get; private set; }

    // 이번 정산에서 받은 포인트
    public int EarnedPoint { get; private set; }

    protected override void Awake()
    {
        base.Awake();

        if (PlayerDataManager.Progress != null) IsRebirthing = PlayerDataManager.Progress.IsRebirthing;
    }

    public void WriteTo(PlayerProgress progress)
    {
        progress.IsRebirthing = IsRebirthing;
        if (_isRunReset) progress.RunTime = 0;
    }

    // 한 회차에 한 번만 정산한다. 저장은 부른 쪽이 한다
    public void Settle()
    {
        if (IsRebirthing || CurrencyManager.Instance == null) return;

        IsRebirthing = true;
        int bossPoint = GetBossPoint();
        CurrencyManager.Instance.AddSkillPoint(bossPoint);

        // 회차를 초기화하면 사라지므로 받지 않은 도감 보상도 함께 준다
        int codexPoint = CodexManager.Instance == null ? 0 : CodexManager.Instance.ClaimAll();
        EarnedPoint = bossPoint + codexPoint;
    }

    // 스킬과 남은 포인트만 들고 새 회차를 시작한다
    public void StartNextRun()
    {
        _isRunReset = true;
        IsRebirthing = false;
        CurrencyManager.Instance.ResetRun(Mathf.RoundToInt(SkillManager.GetValue(SkillType.StartGold)));
        UpgradeManager.Instance.ResetRun();
        CodexManager.Instance.ResetRun();
        PlayRecordManager.Instance.StartNextRun();

        if (PlayerDataManager.Instance != null) PlayerDataManager.Instance.Save();
    }

    private int GetBossPoint()
    {
        if (_mawang == null) return MinPoint;

        // 딱 10%를 깎았을 때 소수 오차로 1포인트를 잃지 않게 한다
        float damageRatio = 1f - _mawang.CurrentHealth / _mawang.MaxHealth;
        return Mathf.Max(MinPoint, Mathf.FloorToInt(damageRatio / DamageRatioPerPoint + 0.0001f));
    }
}
