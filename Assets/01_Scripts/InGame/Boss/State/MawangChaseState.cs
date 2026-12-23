// Looty에게 다가간다. 패턴 사이의 쉬는 시간이 지나면 쓸 수 있는 패턴을 고른다
public class MawangChaseState : MawangState
{
    public MawangChaseState(MawangController boss) : base(boss)
    {
    }

    protected override void OnEnter()
    {
    }

    protected override void OnTick(float deltaTime)
    {
        if (Elapsed >= Boss.Mawang.ActionInterval && Boss.TryPickPattern(out BossPattern pattern))
        {
            Boss.StartPattern(pattern);
            return;
        }

        bool isMoving = Boss.TryMoveToLooty(deltaTime);
        Boss.Animation.Continue(isMoving ? MawangMotion.Walking : MawangMotion.Idle, Boss.GetFacingToLooty());
    }
}
