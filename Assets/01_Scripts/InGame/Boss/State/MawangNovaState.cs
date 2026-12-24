// 발악. 두 손에 에너지를 모아 오른쪽으로 쏜 뒤, 빔을 켠 채 시계 방향으로 한 바퀴 돈다. 빔에 닿으면 한 번만 맞는다
public class MawangNovaState : MawangPatternState
{
    // Maou_Nova_Cast: 32fps, 112장 중 24번에서 쏘고 27번에서 빔이 끝까지 뻗는다. 28번부터 돌아 92번에서 한 바퀴를 마친다
    private const float FrameRate = 32f;
    private const float FireTime = 24f / FrameRate;
    private const float SweepStartTime = 27f / FrameRate;
    private const float SweepEndTime = 92f / FrameRate;
    private const float FireShakeStrength = 0.3f;
    private const float SweepShakeStrength = 0.08f;

    private static readonly SoundCue[] BeamSounds =
    {
        new SoundCue(0f, SfxType.MeteorSummon),
        new SoundCue(FireTime, SfxType.MeteorImpact),
    };

    private bool _hasBurned;

    protected override MawangMotion Motion => MawangMotion.NovaCasting;
    protected override FacingDirection StartFacing => FacingDirection.East;
    protected override float Duration => 112f / FrameRate;
    protected override float HitTime => FireTime;
    protected override SoundCue[] Sounds => BeamSounds;

    public MawangNovaState(MawangController boss) : base(boss)
    {
    }

    public override void Exit()
    {
        Boss.NovaBeam.Hide();
    }

    protected override void OnEnter()
    {
        _hasBurned = false;
        base.OnEnter();
        Boss.NovaBeam.Show(Boss, Pattern.HitRange);
    }

    protected override void OnTick(float deltaTime)
    {
        if (Elapsed >= SweepStartTime && Elapsed < SweepEndTime) Sweep();

        base.OnTick(deltaTime);
    }

    protected override void Hit()
    {
        Boss.ShakeGround(FireShakeStrength);
    }

    // 빔은 바닥이 아니라 손 높이에서 돌기 때문에, 다른 패턴과 달리 화면에 보이는 빔이 몸에 닿았는지로 가린다
    private void Sweep()
    {
        Boss.ShakeGround(SweepShakeStrength);
        if (_hasBurned || !Boss.NovaBeam.Contains(Boss.Looty.transform.position)) return;

        _hasBurned = true;
        Boss.Looty.TakeDamage(Boss.GetDamage(Pattern), Boss.Position);
    }
}
