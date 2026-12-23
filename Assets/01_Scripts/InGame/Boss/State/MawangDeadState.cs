using UnityEngine;

// 쓰러진 마왕이 깜빡이다가 흐려지며 사라진다
public class MawangDeadState : MawangState
{
    public MawangDeadState(MawangController boss) : base(boss)
    {
    }

    protected override void OnEnter()
    {
        Boss.Tint.IsCharging = true;
        Boss.Animation.Continue(MawangMotion.Idle, Boss.Animation.Facing);
        Boss.PlayImpact(0.3f);
    }

    protected override void OnTick(float deltaTime)
    {
        Boss.Tint.Alpha = 1f - Mathf.Clamp01(Elapsed / Boss.DeathDuration);
    }
}
