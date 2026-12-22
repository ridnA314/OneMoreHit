using UnityEngine;

// 눈물 게이지가 가득 차면 크게 우는 애니메이션을 재생한다. Idle 복귀는 Animator Controller의 트랜지션이 맡는다
[RequireComponent(typeof(Mamong))]
[RequireComponent(typeof(Animator))]
public class MamongCryAnimation : MonoBehaviour
{
    private static readonly int WailStateHash = Animator.StringToHash("Base Layer.Mamong_Wailing");

    // MamongWail 클립의 길이와 맞춘다
    [SerializeField] private float _duration = 2f;

    private Mamong _mamong;
    private Animator _animator;
    private float _endTime;

    public bool IsCrying => Time.time < _endTime;

    private void Awake()
    {
        _mamong = GetComponent<Mamong>();
        _animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        _mamong.OnMaxTear += Cry;
    }

    private void OnDisable()
    {
        _mamong.OnMaxTear -= Cry;
    }

    private void Cry()
    {
        _endTime = Time.time + _duration;
        _animator.Play(WailStateHash, 0, 0f);
    }
}
