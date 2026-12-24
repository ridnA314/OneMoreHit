// 공격 패턴 하나. 모션을 재생하다가 정해진 시점에 한 번 때리고, 모션이 끝나면 다시 쫓아간다
public abstract class MawangPatternState : MawangState
{
    private static readonly SoundCue[] NoSounds = new SoundCue[0];

    private bool _hasHit;
    private int _nextSound;

    public BossPattern Pattern { get; private set; }

    protected abstract MawangMotion Motion { get; }

    // 모션을 시작할 때 바라보는 방향
    protected virtual FacingDirection StartFacing => Boss.GetFacingToLooty();

    // 모션의 길이와, 모션을 시작한 뒤 때리는 시점(초)
    protected abstract float Duration { get; }
    protected abstract float HitTime { get; }

    // 모션에 맞춰 내는 소리. 시점이 빠른 순서로 적는다
    protected virtual SoundCue[] Sounds => NoSounds;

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
        _nextSound = 0;
        Boss.Animation.Play(Motion, StartFacing);
    }

    protected override void OnTick(float deltaTime)
    {
        while (_nextSound < Sounds.Length && Elapsed >= Sounds[_nextSound].Time)
        {
            SfxManager.Play(Sounds[_nextSound++].Sound);
        }

        if (!_hasHit && Elapsed >= HitTime)
        {
            _hasHit = true;
            Hit();
        }

        if (Elapsed >= Duration) Boss.Chase();
    }

    protected abstract void Hit();
}
