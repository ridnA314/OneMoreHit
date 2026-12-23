using UnityEngine;

// 일반 공격. 바라보는 쪽의 가까운 거리를 할퀸다
public class MawangAttackState : MawangPatternState
{
    // Maou_Attack_4dir: 16fps, 16장 중 8번에서 손톱이 닿는다
    private const float FrameRate = 16f;
    private const float ClawTime = 8f / FrameRate;

    // 휘두르는 소리는 0.23초 뒤에 가장 크다. 손톱이 닿는 순간과 맞춘다
    private static readonly SoundCue[] SwingSounds = { new SoundCue(ClawTime - 0.23f, SfxType.MawangAttack) };

    protected override MawangMotion Motion => MawangMotion.Attacking;
    protected override float Duration => 16f / FrameRate;
    protected override float HitTime => ClawTime;
    protected override SoundCue[] Sounds => SwingSounds;

    public MawangAttackState(MawangController boss) : base(boss)
    {
    }

    protected override void Hit()
    {
        Vector2 target = Boss.Looty.GroundPosition;
        bool isInFront = Vector2.Dot(target - Boss.Position, Boss.Animation.Facing.ToVector()) >= 0f;
        if (!isInFront || !GroundArea.Contains(Boss.Position, Pattern.HitRange, target)) return;

        Boss.Looty.TakeDamage(Boss.GetDamage(Pattern), Boss.Position);
    }
}
