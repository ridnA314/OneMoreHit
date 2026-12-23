// 강한 공격 전에 멈춰 서서 깜빡이며 힘을 모은다. 끝나면 정해 둔 패턴으로 넘어간다
public class MawangWindupState : MawangState
{
    private MawangPatternState _next;

    public MawangWindupState(MawangController boss) : base(boss)
    {
    }

    public void SetNext(MawangPatternState next)
    {
        _next = next;
    }

    public override void Exit()
    {
        Boss.Tint.IsCharging = false;
    }

    protected override void OnEnter()
    {
        Boss.Tint.IsCharging = true;
        Boss.Animation.Continue(MawangMotion.Idle, Boss.GetFacingToLooty());
        _next.OnWindup();
    }

    protected override void OnTick(float deltaTime)
    {
        if (Elapsed >= _next.Pattern.Windup) Boss.ChangeState(_next);
    }
}
