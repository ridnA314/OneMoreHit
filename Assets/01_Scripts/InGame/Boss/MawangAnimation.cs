using System;
using UnityEngine;

// 마왕의 모션을 방향에 맞춰 재생한다. 상태 전환은 MawangController가 맡아서 Animator에는 트랜지션이 없다
[RequireComponent(typeof(Animator))]
public class MawangAnimation : MonoBehaviour
{
    private readonly int[,] _hashes =
        new int[Enum.GetValues(typeof(MawangMotion)).Length, Enum.GetValues(typeof(FacingDirection)).Length];

    private Animator _animator;
    private MawangMotion _motion;
    private bool _hasPlayed;

    public FacingDirection Facing { get; private set; }

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        for (int m = 0; m < _hashes.GetLength(0); m++)
        {
            for (int d = 0; d < _hashes.GetLength(1); d++)
            {
                _hashes[m, d] = Animator.StringToHash($"Base Layer.{(MawangMotion)m}_{(FacingDirection)d}");
            }
        }
    }

    // 처음부터 재생한다
    public void Play(MawangMotion motion, FacingDirection facing)
    {
        Play(motion, facing, 0f);
    }

    // 같은 모션이면 이어 가고, 방향만 바뀌면 진행된 만큼에서 방향을 바꾼다
    public void Continue(MawangMotion motion, FacingDirection facing)
    {
        if (_hasPlayed && _motion == motion && Facing == facing) return;

        bool isSameMotion = _hasPlayed && _motion == motion;
        Play(motion, facing, isSameMotion ? _animator.GetCurrentAnimatorStateInfo(0).normalizedTime : 0f);
    }

    private void Play(MawangMotion motion, FacingDirection facing, float normalizedTime)
    {
        _motion = motion;
        Facing = facing;
        _hasPlayed = true;
        _animator.Play(_hashes[(int)motion, (int)facing], 0, normalizedTime);
    }
}
