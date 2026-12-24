// 마왕의 상태 하나
public abstract class MawangState
{
    private static readonly SoundCue[] NoSounds = new SoundCue[0];

    private int _nextSound;

    protected MawangController Boss { get; }

    // 상태에 들어온 뒤 흐른 시간(초)
    protected float Elapsed { get; private set; }

    // 상태에 들어온 뒤 정해진 시점에 내는 소리. 시점이 빠른 순서로 적는다
    protected virtual SoundCue[] Sounds => NoSounds;

    protected MawangState(MawangController boss)
    {
        Boss = boss;
    }

    public void Enter()
    {
        Elapsed = 0f;
        _nextSound = 0;
        OnEnter();
    }

    public void Tick(float deltaTime)
    {
        Elapsed += deltaTime;
        PlaySounds();
        OnTick(deltaTime);
    }

    public virtual void Exit()
    {
    }

    // 이 상태에서 맞을 때마다 부른다. 쓰러뜨린 타격에는 부르지 않는다
    public virtual void OnDamaged()
    {
    }

    protected abstract void OnEnter();
    protected abstract void OnTick(float deltaTime);

    private void PlaySounds()
    {
        while (_nextSound < Sounds.Length && Elapsed >= Sounds[_nextSound].Time)
        {
            SfxManager.Play(Sounds[_nextSound++].Sound);
        }
    }
}
