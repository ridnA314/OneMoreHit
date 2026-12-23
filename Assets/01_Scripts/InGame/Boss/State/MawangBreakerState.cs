using UnityEngine;

// 양단. 검을 불러내 치켜든 뒤, Looty가 있던 자리로 포물선을 그리며 뛰어올라 내려친다
public class MawangBreakerState : MawangPatternState
{
    // Maou_Breaker_4dir: 32fps, 100장 중 64번에서 뛰어오르고 82번에서 검이 땅에 닿는다
    private const float FrameRate = 32f;
    private const float LeapTime = 64f / FrameRate;
    private const float ShakeStrength = 0.32f;

    // 멀리 뛸수록 높이 뜬다
    private const float BaseHeight = 1.2f;
    private const float HeightPerDistance = 0.18f;

    private Vector2 _start;
    private Vector2 _landing;
    private Vector2 _target;
    private float _height;
    private bool _isLeaping;

    protected override MawangMotion Motion => MawangMotion.Breaking;
    protected override float Duration => 100f / FrameRate;
    protected override float HitTime => 82f / FrameRate;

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
        Boss.PlayImpact(ShakeStrength);
        if (!GroundArea.Contains(_target, Pattern.HitRange, Boss.Looty.GroundPosition)) return;

        Boss.Looty.TakeDamage(Boss.GetDamage(Pattern));
    }

    // 뛰는 순간의 자리를 노리므로, 그 뒤에 비키면 피할 수 있다
    private void StartLeap()
    {
        _isLeaping = true;
        Boss.Animation.Continue(Motion, Boss.GetFacingToLooty());

        // 검이 표적에 떨어지도록 검이 닿는 거리만큼 앞에 내린다
        Vector2 swordOffset = GetSwordOffset(Boss.Animation.Facing) * Boss.Scale;
        _start = Boss.Position;
        _landing = Boss.Clamp(Boss.Looty.GroundPosition - swordOffset);
        _target = _landing + swordOffset;
        _height = BaseHeight + Vector2.Distance(_start, _landing) * HeightPerDistance;
        Boss.ShowWarning(_target, Pattern.HitRange, HitTime - Elapsed);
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
