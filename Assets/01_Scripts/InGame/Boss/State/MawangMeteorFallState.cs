using UnityEngine;

// 메테오 폴. 손을 끌어당기는 순간 Looty가 있던 자리를 노려 운석을 떨어뜨린다. 피해는 운석이 준다
public class MawangMeteorFallState : MawangPatternState
{
    // Maou_MeteorPull_{방향}: 16fps, 32장 중 19번에서 주먹이 번쩍이며 바닥에 표적이 나타난다
    private const float FrameRate = 16f;
    private const float ShakeStrength = 0.25f;

    private static readonly SoundCue[] SummonSounds = { new SoundCue(0f, SfxType.MeteorSummon) };

    protected override MawangMotion Motion => MawangMotion.MeteorPulling;
    protected override float Duration => 32f / FrameRate;
    protected override float HitTime => 19f / FrameRate;
    protected override SoundCue[] Sounds => SummonSounds;

    public MawangMeteorFallState(MawangController boss) : base(boss)
    {
    }

    protected override void Hit()
    {
        Meteor meteor = Object.Instantiate(Boss.MeteorPrefab, Boss.Looty.GroundPosition, Quaternion.identity);
        meteor.Fall(Boss, Boss.GetDamage(Pattern), Pattern.HitRange, PlayImpact);
    }

    private void PlayImpact()
    {
        Boss.ShakeGround(ShakeStrength);
        SfxManager.Play(SfxType.MeteorImpact);
    }
}
