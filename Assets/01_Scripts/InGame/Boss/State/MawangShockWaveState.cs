using UnityEngine;

// 충격파. 기를 모아 두 주먹으로 땅을 내려치면 파동이 넓게 퍼진다. 피해는 파동이 준다.
// 기를 모으는 동안 정해진 횟수만큼 맞으면 끊기고 그로기에 빠진다
public class MawangShockWaveState : MawangPatternState
{
    // Maou_GroundSlam_Cast: 25fps, 100장 중 57번부터 내려치고 60번에서 주먹이 땅에 닿는다
    private const float FrameRate = 25f;
    private const float ChargeEndTime = 57f / FrameRate;
    private const float ShakeStrength = 0.4f;
    private const float ShatterShakeStrength = 0.25f;

    // 배율이 1일 때 발밑부터 기가 모이는 두 손까지의 거리. 불꽃은 두 손을 오가며 튄다
    private static readonly Vector2 HandOffset = new Vector2(0.18f, 0.91f);

    // 끊기기 직전에 불꽃이 내는 소리의 높이. 처음은 1이다
    private const float MaxCrackPitch = 1.5f;

    private static readonly SoundCue[] ChargeSounds = { new SoundCue(0f, SfxType.ShockWaveCharge) };

    private ShockWave _wave;
    private int _hitCount;

    protected override MawangMotion Motion => MawangMotion.ShockWaving;
    protected override FacingDirection StartFacing => FacingDirection.South;
    protected override float Duration => 100f / FrameRate;
    protected override float HitTime => 60f / FrameRate;
    protected override SoundCue[] Sounds => ChargeSounds;

    public MawangShockWaveState(MawangController boss) : base(boss)
    {
    }

    public override void Exit()
    {
        SfxManager.Stop(SfxType.ShockWaveCharge);
        if (_wave != null) _wave.Cancel();
    }

    public override void OnDamaged()
    {
        if (Pattern.BreakHits <= 0 || Elapsed >= ChargeEndTime) return;

        _hitCount++;
        Crack();
        if (_hitCount < Pattern.BreakHits) return;

        Boss.ShakeGround(ShatterShakeStrength);
        Boss.Stagger(Pattern.GroggyDuration);
    }

    protected override void OnEnter()
    {
        _hitCount = 0;
        base.OnEnter();
        _wave = Object.Instantiate(Boss.ShockWavePrefab, Boss.Position, Quaternion.identity);
        _wave.Begin(Boss, Boss.GetDamage(Pattern), Pattern.HitRange);
    }

    protected override void Hit()
    {
        SfxManager.Stop(SfxType.ShockWaveCharge);
        SfxManager.Play(SfxType.ShockWaveBurst);
        Boss.ShakeGround(ShakeStrength);
    }

    // 끊기기까지 얼마나 남았는지 소리의 높이로 알려 준다
    private void Crack()
    {
        Vector2 offset = HandOffset;
        if (_hitCount % 2 == 0) offset.x = -offset.x;
        Boss.ChargeCrackPrefab.Show(Boss.Position + offset * Boss.Scale, Color.white, Boss.Scale);

        float progress = (float)_hitCount / Pattern.BreakHits;
        SfxManager.Play(SfxType.ShockWaveCrack, 1f, Mathf.Lerp(1f, MaxCrackPitch, progress));
    }
}
