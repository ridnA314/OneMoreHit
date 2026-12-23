// 피격 시 일어나는 연출 하나를 나타낸다. 새 연출은 이 인터페이스를 구현해 맞는 대상(Mamong, Mawang) 오브젝트에 붙인다
public interface IHitReaction
{
    void React(ClickInfo clickInfo);
}
