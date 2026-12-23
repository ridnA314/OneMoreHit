// 스탬프. 발을 굴러 마왕 주변을 모두 때린다
public class MawangStompState : MawangPatternState
{
    // Maou_Stomp_{방향}: 16fps, 16장 중 8번에서 발이 땅에 닿는다
    private const float FrameRate = 16f;
    private const float ShakeStrength = 0.22f;

    protected override MawangMotion Motion => MawangMotion.Stomping;
    protected override float Duration => 16f / FrameRate;
    protected override float HitTime => 8f / FrameRate;

    public MawangStompState(MawangController boss) : base(boss)
    {
    }

    public override void OnWindup()
    {
        Boss.ShowWarning(Boss.Position, Pattern.HitRange, Pattern.Windup + HitTime);
    }

    protected override void Hit()
    {
        Boss.ShakeGround(ShakeStrength);
        SfxManager.Play(SfxType.MawangStomp);
        if (!GroundArea.Contains(Boss.Position, Pattern.HitRange, Boss.Looty.GroundPosition)) return;

        Boss.Looty.TakeDamage(Boss.GetDamage(Pattern), Boss.Position);
    }
}
