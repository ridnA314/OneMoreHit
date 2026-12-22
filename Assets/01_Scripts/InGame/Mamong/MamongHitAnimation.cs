using UnityEngine;

// 피격 애니메이션을 처음부터 재생한다. Idle 복귀는 Animator Controller의 트랜지션이 맡는다
[RequireComponent(typeof(Animator))]
public class MamongHitAnimation : MonoBehaviour, IHitReaction
{
    private static readonly int HitStateHash = Animator.StringToHash("Base Layer.Mamong_Hit");

    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void React(ClickInfo clickInfo)
    {
        _animator.Play(HitStateHash, 0, 0f);
    }
}
