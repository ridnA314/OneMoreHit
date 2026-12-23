using UnityEngine;

// 양단. 검을 불러내 치켜든 뒤, Looty가 있던 자리로 포물선을 그리며 뛰어올라 내려친다
public class MawangBreakerState : MawangPatternState
{
    // Maou_Breaker_{방향}: 32fps, 100장 중 64번에서 뛰어오르고 82번에서 검이 땅에 닿는다
    private const float FrameRate = 32f;
    private const float LeapTime = 64f / FrameRate;
    private const float ShakeStrength = 0.32f;

    // 멀리 뛸수록 높이 뜬다
    private const float BaseHeight = 1.2f;
    private const float HeightPerDistance = 0.18f;

    // 5번에서 검이 나타나고 24번에서 땅에 박힌다. 45번에서 뽑으면 소리의 충격이 82번과 맞는다
    private static readonly SoundCue[] SwordSounds =
    {
        new SoundCue(5f / FrameRate, SfxType.SwordSummon),
        new SoundCue(24f / FrameRate, SfxType.SwordPlant),
        new SoundCue(45f / FrameRate, SfxType.SwordSlam),
    };

    private Vector2 _start;
    private Vector2 _landing;
    private Vector2 _target;
    private float _height;
    private bool _isLeaping;

    protected override MawangMotion Motion => MawangMotion.Breaking;
    protected override float Duration => 100f / FrameRate;
    protected override float HitTime => 82f / FrameRate;
    protected override SoundCue[] Sounds => SwordSounds;

    public MawangBreakerState(MawangController boss) : base(boss)
    {
    }

    public override void Exit()
    {
        Boss.Height = 0f;
    }

    protected override void OnEnter()
    {
        _isLeaping = false;
        base.OnEnter();
    }

    protected override void OnTick(float deltaTime)
    {
        if (!_isLeaping && Elapsed >= LeapTime) StartLeap();
        if (_isLeaping) Leap(Mathf.InverseLerp(LeapTime, HitTime, Elapsed));

        base.OnTick(deltaTime);
    }

    protected override void Hit()
    {
        Boss.ShakeGround(ShakeStrength);
        if (!GroundArea.Contains(_target, Pattern.HitRange, Boss.Looty.GroundPosition)) return;

        Boss.Looty.TakeDamage(Boss.GetDamage(Pattern), Boss.Position);
    }

    // 뛰는 순간의 자리를 노리므로, 그 뒤에 비키면 피할 수 있다
    private void StartLeap()
    {
        _isLeaping = true;
        _start = Boss.Position;

        Vector2 aim = Boss.Looty.GroundPosition;
        FacingDirection facing = Boss.GetFacingToLooty();
        SetLanding(aim, facing);

        // 구석에 막혀 검이 표적에서 벗어나면, 자리가 넓은 쪽에서 내려친다
        if (GroundArea.GetDistance(_target, aim) > Pattern.HitRange * 0.5f)
        {
            facing = Boss.IsRoomOnRight(aim) ? FacingDirection.West : FacingDirection.East;
            SetLanding(aim, facing);
        }

        Boss.Animation.Continue(Motion, facing);
        _height = BaseHeight + Vector2.Distance(_start, _landing) * HeightPerDistance;
        Boss.ShowWarning(_target, Pattern.HitRange, HitTime - Elapsed);
    }

    // 검이 표적에 떨어지도록 검이 닿는 거리만큼 앞에 내린다
    private void SetLanding(Vector2 aim, FacingDirection facing)
    {
        Vector2 swordOffset = GetSwordOffset(facing) * Boss.Scale;
        _landing = Boss.Clamp(aim - swordOffset);
        _target = _landing + swordOffset;
    }

    private void Leap(float progress)
    {
        Boss.Position = Vector2.Lerp(_start, _landing, progress);
        Boss.Height = 4f * _height * progress * (1f - progress);
    }

    // 82번 그림에서 발밑부터 검이 땅에 닿은 곳까지의 거리
    private static Vector2 GetSwordOffset(FacingDirection facing)
    {
        switch (facing)
        {
            case FacingDirection.North:
                return new Vector2(1.2f, 0.28f);
            case FacingDirection.East:
                return new Vector2(1.24f, 0f);
            case FacingDirection.South:
                return new Vector2(-1.15f, -0.17f);
            default:
                return new Vector2(-1.24f, 0f);
        }
    }
}
