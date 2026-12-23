using UnityEngine;

// 일반 공격. 바라보는 쪽의 가까운 거리를 할퀸다
public class MawangAttackState : MawangPatternState
{
    // Maou_Attack_4dir: 16fps, 16장 중 8번에서 손톱이 닿는다
    private const float FrameRate = 16f;

    protected override MawangMotion Motion => MawangMotion.Attacking;
    protected override float Duration => 16f / FrameRate;
    protected override float HitTime => 8f / FrameRate;

    public MawangAttackState(MawangController boss) : base(boss)
    {
    }

    protected override void Hit()
    {
        Vector2 target = Boss.Looty.GroundPosition;
        bool isInFront = Vector2.Dot(target - Boss.Position, GetDirection(Boss.Animation.Facing)) >= 0f;
        if (!isInFront || !GroundArea.Contains(Boss.Position, Pattern.HitRange, target)) return;

        Boss.Looty.TakeDamage(Boss.GetDamage(Pattern));
    }

    private static Vector2 GetDirection(FacingDirection facing)
    {
        switch (facing)
        {
            case FacingDirection.North:
                return Vector2.up;
            case FacingDirection.East:
                return Vector2.right;
            case FacingDirection.South:
                return Vector2.down;
            default:
                return Vector2.left;
        }
    }
}
