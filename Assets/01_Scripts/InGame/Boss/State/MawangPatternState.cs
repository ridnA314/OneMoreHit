// 공격 패턴 하나. 모션을 재생하다가 정해진 시점에 한 번 때리고, 모션이 끝나면 다시 쫓아간다
public abstract class MawangPatternState : MawangState
{
    private bool _hasHit;

    public BossPattern Pattern { get; private set; }

    protected abstract MawangMotion Motion { get; }

    // 모션을 시작할 때 바라보는 방향
    protected virtual FacingDirection StartFacing => Boss.GetFacingToLooty();

    // 모션의 길이와, 모션을 시작한 뒤 때리는 시점(초)
    protected abstract float Duration { get; }
    protected abstract float HitTime { get; }

    protected MawangPatternState(MawangController boss) : base(boss)
    {
    }

    public void SetPattern(BossPattern pattern)
    {
        Pattern = pattern;
    }

    // 전조가 시작될 때 부른다
    public virtual void OnWindup()
    {
    }

    protected override void OnEnter()
    {
        _hasHit = false;
        Boss.Animation.Play(Motion, StartFacing);
    }

    protected override void OnTick(float deltaTime)
    {
        if (!_hasHit && Elapsed >= HitTime)
        {
            _hasHit = true;
            Hit();
        }

        if (Elapsed >= Duration) Boss.Chase();
    }

    protected abstract void Hit();
}
