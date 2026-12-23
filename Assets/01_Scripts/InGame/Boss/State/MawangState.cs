// 마왕의 상태 하나
public abstract class MawangState
{
    protected MawangController Boss { get; }

    // 상태에 들어온 뒤 흐른 시간(초)
    protected float Elapsed { get; private set; }

    protected MawangState(MawangController boss)
    {
        Boss = boss;
    }

    public void Enter()
    {
        Elapsed = 0f;
        OnEnter();
    }

    public void Tick(float deltaTime)
    {
        Elapsed += deltaTime;
        OnTick(deltaTime);
    }

    public virtual void Exit()
    {
    }

    protected abstract void OnEnter();
    protected abstract void OnTick(float deltaTime);
}
