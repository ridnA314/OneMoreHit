using UnityEngine;

// 백스텝 투사체. 뒤로 크게 뛰어 달라붙은 Looty를 떼어 내고, 도약의 정점에서 마법탄을 부채꼴로 쏜다. 피해는 탄이 준다
public class MawangRetreatShotState : MawangPatternState
{
    // Maou_Retreat_WithFX: 25fps, 방향마다 48장 중 10번에서 뛰어오르고 20번에서 쏜다.
    // 32번에서 손으로 땅을 짚으며 내려앉아 37번까지 조금 더 미끄러진다
    private const float FrameRate = 25f;
    private const float LeapTime = 10f / FrameRate;
    private const float LandTime = 32f / FrameRate;
    private const float StopTime = 37f / FrameRate;

    // 땅을 짚을 때까지 물러난 비율. 나머지는 미끄러진다
    private const float LandProgress = 0.977f;

    // Looty에게서 LandDistance만큼 떨어진 곳에 내린다. 뒤가 막혀 MinTravel도 물러나지 못하면 옆으로 뛴다. 둘 다 GroundArea로 잰다
    private const float LandDistance = 8f;
    private const float MinTravel = 4f;
    private const float LeapHeight = 1.4f;
    private const float LandShakeStrength = 0.15f;

    private static readonly SoundCue[] RetreatSounds =
    {
        new SoundCue(LeapTime, SfxType.RetreatLeap),
        new SoundCue(20f / FrameRate, SfxType.RetreatVolley),
        new SoundCue(LandTime, SfxType.RetreatLand),
    };

    private Vector2 _start;
    private Vector2 _landing;
    private float _height;
    private bool _isLeaping;
    private bool _hasLanded;

    protected override MawangMotion Motion => MawangMotion.Retreating;
    protected override float Duration => 48f / FrameRate;
    protected override float HitTime => 20f / FrameRate;
    protected override SoundCue[] Sounds => RetreatSounds;

    public MawangRetreatShotState(MawangController boss) : base(boss)
    {
    }

    public override void Exit()
    {
        Boss.Height = 0f;
    }

    protected override void OnEnter()
    {
        _isLeaping = false;
        _hasLanded = false;
        base.OnEnter();
    }

    protected override void OnTick(float deltaTime)
    {
        if (!_isLeaping && Elapsed >= LeapTime) StartLeap();
        if (_isLeaping) Retreat();
        if (!_hasLanded && Elapsed >= LandTime) Land();

        base.OnTick(deltaTime);
    }

    // 쏘는 순간의 Looty를 노리고 그 뒤로는 방향을 바꾸지 않으므로, 탄 사이로 비켜서면 피할 수 있다
    protected override void Hit()
    {
        FacingDirection facing = Boss.Animation.Facing;
        Vector2 muzzle = Boss.Position + Vector2.up * _height + GetMuzzleOffset(facing) * Boss.Scale;
        Vector2 aim = (Vector2)Boss.Looty.transform.position - muzzle;
        if (aim.sqrMagnitude < 0.01f) aim = facing.ToVector();

        Object.Instantiate(Boss.VolleyPrefab, muzzle, Quaternion.identity)
            .Fire(Boss, aim, Boss.GetDamage(Pattern), Pattern.HitRange);
    }

    private void StartLeap()
    {
        _isLeaping = true;
        _start = Boss.Position;

        FacingDirection facing = Boss.GetFacingToLooty();
        _landing = GetLanding(facing);

        // 구석에 몰렸으면 Looty를 넘어 자리가 넓은 쪽으로 뛴다. 내려앉아서도 Looty를 바라본다.
        // Looty가 위쪽에 있으면 아래로 물러나도 마왕의 키만큼 망치가 닿으므로, 이때도 옆으로 뛴다
        if (facing == FacingDirection.North || GroundArea.GetDistance(_start, _landing) < MinTravel)
        {
            bool isRoomOnRight = Boss.IsRoomOnRight(Boss.Looty.GroundPosition);
            facing = isRoomOnRight ? FacingDirection.West : FacingDirection.East;
            _landing = GetLanding(facing);
        }

        Boss.Animation.Continue(Motion, facing);
        ShowDust();
    }

    // 이 방향을 바라보며 뒤로 뛰었을 때 내리는 자리. 위쪽(North)을 바라보며 뛰는 일은 없다
    private Vector2 GetLanding(FacingDirection facing)
    {
        Vector2 landing = _start;
        if (facing == FacingDirection.West) landing.x = Boss.Looty.GroundPosition.x + LandDistance;
        else if (facing == FacingDirection.East) landing.x = Boss.Looty.GroundPosition.x - LandDistance;
        else landing.y = Boss.Looty.GroundPosition.y + LandDistance * GroundArea.HeightRatio;

        return Boss.Clamp(landing);
    }

    // 처음에는 빠르게 물러나고 갈수록 느려진다. 그림의 발이 미끄러져 보이지 않는 속도다
    private void Retreat()
    {
        float leap = Mathf.InverseLerp(LeapTime, LandTime, Elapsed);
        float slide = Mathf.InverseLerp(LandTime, StopTime, Elapsed);
        float progress = LandProgress * leap * (1.86f - 0.86f * leap) + (1f - LandProgress) * slide;

        _height = 4f * LeapHeight * leap * (1f - leap);
        Boss.Position = Vector2.Lerp(_start, _landing, progress);
        Boss.Height = _height;
    }

    private void Land()
    {
        _hasLanded = true;
        Boss.ShakeGround(LandShakeStrength);
        ShowDust();
    }

    private void ShowDust()
    {
        Boss.LeapDustPrefab.Show(Boss.Position, Color.white, Boss.Scale);
    }

    // 배율이 1일 때 20번 그림에서 발밑부터 탄을 쏘는 손까지의 거리
    private static Vector2 GetMuzzleOffset(FacingDirection facing)
    {
        switch (facing)
        {
            case FacingDirection.East:
                return new Vector2(0.62f, 1.105f);
            case FacingDirection.South:
                return new Vector2(-0.46f, 0.955f);
            default:
                return new Vector2(-0.62f, 1.105f);
        }
    }
}
