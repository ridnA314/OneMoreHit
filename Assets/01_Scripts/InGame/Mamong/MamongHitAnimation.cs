using UnityEngine;

// 피격 애니메이션을 처음부터 재생한다. Idle 복귀는 Animator Controller의 트랜지션이 맡는다
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(MamongCryAnimation))]
public class MamongHitAnimation : MonoBehaviour, IHitReaction
{
    private static readonly int HitStateHash = Animator.StringToHash("Base Layer.Mamong_Hit");

    private Animator _animator;
    private MamongCryAnimation _cryAnimation;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _cryAnimation = GetComponent<MamongCryAnimation>();
    }

    public void React(ClickInfo clickInfo)
    {
        // 크게 우는 연출은 피격으로 끊기지 않는다
        if (_cryAnimation.IsCrying) return;

        _animator.Play(HitStateHash, 0, 0f);
    }
}
