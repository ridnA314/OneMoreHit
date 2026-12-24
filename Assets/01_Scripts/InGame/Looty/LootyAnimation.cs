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

    // 공격이 끝나면 돌아갈 대기 또는 이동 모션
    private StateType _locomotionState = StateType.Idle;
    private FacingDirection _locomotionFacing = FacingDirection.West;
    private bool _isAttacking;

    private void Awake()
    {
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
        _isAttacking = false;
    }

    private void Update()
    {
        if (!_isAttacking || _isDead) return;

        AnimatorStateInfo info = _animator.GetCurrentAnimatorStateInfo(0);
        if (info.fullPathHash != _lastHash || info.normalizedTime < 1f) return;

        _isAttacking = false;
        Refresh(_locomotionState, _locomotionFacing, false);
    }

    public void Initialize(Looty looty, LootyMove move)
    {
        _looty = looty;
        _move = move;
    }

    public void BeginInteraction()
    {
        _hasPlayed = false;
    }

    public void Refresh(StateType state, FacingDirection facing, bool isAttacking)
    {
        if (state == StateType.Dead) PlayDie();
        if (_isDead) return;

        if (isAttacking)
        {
            // 서서 공격했다면 끝난 뒤에도 같은 방향을 본다
            if (_locomotionState != StateType.Moving) _locomotionFacing = facing;
        }
        else
        {
            _locomotionState = state;
            _locomotionFacing = facing;

            // 공격 모션은 이동 때문에 끊기지 않고 끝까지 재생한다
            if (_isAttacking && (state is StateType.Idle or StateType.Moving)) return;
        }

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
            ? _move.Speed / _looty.BaseMoveSpeed
            : 1f;

        // 걷는 중 방향만 바뀌면 걸음을 이어 간다
        float normalizedTime = 0f;
        if (_hasPlayed && motion == LootyMotion.Walking && _lastMotion == LootyMotion.Walking)
        {
            normalizedTime = Mathf.Repeat(_animator.GetCurrentAnimatorStateInfo(0).normalizedTime, 1f);
        }

        _animator.Play(hash, 0, normalizedTime);
        _lastHash = hash;
        _lastMotion = motion;
        _isAttacking = motion == LootyMotion.Attacking;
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