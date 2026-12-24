// 그로기. 모으던 기가 깨지며 무릎을 꿇고, 정해진 시간 동안 움직이지 못하다가 일어난다. 그동안에도 맞는다
public class MawangGroggyState : MawangState
{
    // Maou_Groggy_Cast: 25fps, 70장 중 0~19번에서 무너지고 20~49번을 되풀이하다가 50~69번에서 일어난다
    private const float FrameRate = 25f;
    private const float CollapseDuration = 20f / FrameRate;
    private const float RecoverDuration = 20f / FrameRate;

    // 2번에서 파편이 튀고 12번에서 무릎이 땅에 닿는다
    private static readonly SoundCue[] CollapseSounds =
    {
        new SoundCue(2f / FrameRate, SfxType.MawangShatter),
        new SoundCue(12f / FrameRate, SfxType.MawangKneel),
    };

    private float _duration;

    private float RecoverTime => CollapseDuration + _duration;

    protected override SoundCue[] Sounds => CollapseSounds;

    public MawangGroggyState(MawangController boss) : base(boss)
    {
    }

    public void SetDuration(float duration)
    {
        _duration = duration;
    }

    protected override void OnEnter()
    {
        Boss.Animation.Play(MawangMotion.Collapsing, FacingDirection.South);
    }

    protected override void OnTick(float deltaTime)
    {
        if (Elapsed >= RecoverTime + RecoverDuration)
        {
            Boss.Chase();
            return;
        }

        if (Elapsed >= RecoverTime) Boss.Animation.Continue(MawangMotion.Recovering, FacingDirection.South);
        else if (Elapsed >= CollapseDuration) Boss.Animation.Continue(MawangMotion.Groggy, FacingDirection.South);
    }
}
