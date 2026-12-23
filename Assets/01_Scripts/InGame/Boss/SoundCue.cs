// 모션을 시작한 뒤 정해진 시점(초)에 내는 소리
public readonly struct SoundCue
{
    public float Time { get; }
    public SfxType Sound { get; }

    public SoundCue(float time, SfxType sound)
    {
        Time = time;
        Sound = sound;
    }
}
