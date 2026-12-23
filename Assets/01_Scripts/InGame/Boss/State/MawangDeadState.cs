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
        Boss.ShakeGround(0.3f);

        // 준비하던 공격의 소리가 쓰러진 뒤에 터지지 않게 한다
        SfxManager.Stop(SfxType.MawangAttack);
        SfxManager.Stop(SfxType.MeteorSummon);
        SfxManager.Stop(SfxType.SwordSummon);
        SfxManager.Stop(SfxType.SwordSlam);
        SfxManager.Play(SfxType.MawangFall);
    }

    protected override void OnTick(float deltaTime)
    {
        Boss.Tint.Alpha = 1f - Mathf.Clamp01(Elapsed / Boss.DeathDuration);
    }
}
