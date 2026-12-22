using UnityEngine;

[RequireComponent(typeof(Animator))]
public class LootyAnimation : MonoBehaviour
{
    private Looty _looty;
    private LootyMove _move;

    private const string BaseLayerName = "Base Layer";
    private Animator _animator;

    private readonly int[,] _hashes = new int[System.Enum.GetValues(typeof(LootyMotion)).Length,
        System.Enum.GetValues(typeof(FacingDirection)).Length];

    private int _lastHash;
    private LootyMotion _lastMotion;
    private bool _hasPlayed;
    private bool _isDead;

    private void Awake()
    {
        _looty = GetComponent<Looty>();
        _move = GetComponent<LootyMove>();

        _animator = GetComponent<Animator>();
        _animator.applyRootMotion = false;

        for (int m = 0; m < _hashes.GetLength(0); m++)
        {
            for (int d = 0; d < _hashes.GetLength(1); d++)
            {
                _hashes[m, d] = Animator.StringToHash($"{BaseLayerName}.{(LootyMotion)m}_{(FacingDirection)d}");
            }
        }
    }

    private void OnEnable()
    {
        _hasPlayed = false;
    }

    public void Initialize(Looty looty, LootyMove move)
    {
        _looty = looty;
        _move = move;

        SetAnimationEvent();
    }

    private void SetAnimationEvent()
    {
        _move.StartMove += StartMove;
        _move.StopMove += StopMove;
        _move.ChangedFacing += ChangedFacing;
    }

    public void BeginInteraction()
    {
        _hasPlayed = false;
    }

    private void StartMove(FacingDirection facing)
    {
        Refresh(StateType.Moving, facing, false);
    }

    private void StopMove()
    {
        Refresh(StateType.Idle, _move.CurrentFacingDirection, false);
    }

    private void ChangedFacing(FacingDirection facing)
    {
        Refresh(StateType.Moving, facing, false);
    }

    public void Refresh(StateType state, FacingDirection facing, bool isAttacking)
    {
        if (state == StateType.Dead) PlayDie();
        if (_isDead) return;

        LootyMotion locomotion = state == StateType.Moving ? LootyMotion.Walking : LootyMotion.Idle;
        LootyMotion motion = locomotion;
        if (state == StateType.Interacting)
        {
            motion = LootyMotion.Interacting;
        }
        else if (isAttacking)
        {
            motion = LootyMotion.Attacking;
        }

        int hash = _hashes[(int)motion, (int)facing];
        if (motion == LootyMotion.Interacting && !_animator.HasState(0, hash))
        {
            hash = _hashes[(int)motion, (int)FacingDirection.South];
        }

        if (!_animator.HasState(0, hash))
        {
            motion = locomotion;
            hash = _hashes[(int)motion, (int)facing];
        }

        if (!_animator.HasState(0, hash))
        {
            return;
        }

        _animator.speed = (motion == LootyMotion.Walking) && (_looty != null && _looty.BaseMoveSpeed != 0f)
            ? _looty.MoveSpeed / _looty.BaseMoveSpeed : 1f;

        bool attackMotion = motion == LootyMotion.Attacking;

        float normalizedTime = 0f;
        bool wasAttackMotion = _lastMotion == LootyMotion.Attacking;
        if (_hasPlayed && (motion == _lastMotion || (attackMotion && wasAttackMotion)))
        {
            AnimatorStateInfo info = _animator.GetCurrentAnimatorStateInfo(0);
            normalizedTime = info.loop
                ? Mathf.Repeat(info.normalizedTime, 1f)
                : Mathf.Clamp01(info.normalizedTime);
        }

        _animator.Play(hash, 0, normalizedTime);
        _lastHash = hash;
        _lastMotion = motion;
        _hasPlayed = true;
    }

    public void PlayDie()
    {
        if (_isDead) return;
        _isDead = true;
        _animator.updateMode = AnimatorUpdateMode.UnscaledTime;
        _animator.speed = 1f;
        _animator.Play(Animator.StringToHash($"{BaseLayerName}.Die"), 0, 0f);
    }

    public void Revive()
    {
        _isDead = false;
        _hasPlayed = false;
        _animator.updateMode = AnimatorUpdateMode.Normal;
        _animator.speed = 1f;

        Refresh(StateType.Idle, FacingDirection.South, false);
    }
}