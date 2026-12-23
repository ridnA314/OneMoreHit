using UnityEngine;

[RequireComponent(typeof(Looty))]
[RequireComponent(typeof(LootyMove))]
[RequireComponent(typeof(LootyAttack))]
[RequireComponent(typeof(LootyAnimation))]
[RequireComponent(typeof(LootyStateMachine))]
[RequireComponent(typeof(SpriteTint))]
public class LootyController : MonoBehaviour
{
    private Looty _looty;
    private LootyMove _move;
    private LootyAttack _attack;
    private LootyAnimation _animation;
    private LootyStateMachine _stateMachine;

    private void Awake()
    {
        _looty = GetComponent<Looty>();
        _move = GetComponent<LootyMove>();
        _attack = GetComponent<LootyAttack>();
        _animation = GetComponent<LootyAnimation>();
        _stateMachine = GetComponent<LootyStateMachine>();

        if (_looty == null)
        {
            Debug.LogError("No Looty component found on " + gameObject.name);
            Destroy(this);
            return;
        }

        if (_move == null)
        {
            Debug.LogError("No LootyMove component found on " + gameObject.name);
            Destroy(this);
            return;
        }

        if (_attack == null)
        {
            Debug.LogError("No LootyAttack component found on " + gameObject.name);
            Destroy(this);
            return;
        }

        if (_animation == null)
        {
            Debug.LogError("No LootyAnimation component found on " + gameObject.name);
            Destroy(this);
            return;
        }

        if (_stateMachine == null)
        {
            Debug.LogError("No LootyStateMahcine component found on " + gameObject.name);
            Destroy(this);
            return;
        }

        Initialize();
    }

    private void Initialize()
    {
        _move.Initialize(_looty, _stateMachine);
        _attack.Initialize(_looty);
        _animation.Initialize(_looty, _move);

        _attack.OnAttack += OnAttack;
        _looty.Damaged += GetComponent<SpriteTint>().Flash;
        _looty.Died += OnDied;
        SetMoveAnimationEvent();
    }

    private void StartMove(FacingDirection facing)
    {
        _animation.Refresh(StateType.Moving, facing, false);
    }

    private void StopMove()
    {
        _animation.Refresh(StateType.Idle, _move.CurrentFacingDirection, false);
    }

    private void ChangedFacing(FacingDirection facing)
    {
        _animation.Refresh(StateType.Moving, facing, false);
    }

    private void OnAttack(Vector2 targetPosition)
    {
        _animation.Refresh(StateType.Attacking, GetFacingTo(targetPosition), true);
    }

    private void OnDied()
    {
        _stateMachine.TryChangeState(StateType.Dead);
        GameFlowManager.Instance.GameOver();
    }

    private FacingDirection GetFacingTo(Vector2 targetPosition)
    {
        Vector2 offset = targetPosition - (Vector2)transform.position;
        if (Mathf.Abs(offset.x) >= Mathf.Abs(offset.y))
        {
            return offset.x < 0f ? FacingDirection.West : FacingDirection.East;
        }

        return offset.y < 0f ? FacingDirection.South : FacingDirection.North;
    }

    private void SetMoveAnimationEvent()
    {
        _move.StartMove += StartMove;
        _move.StopMove += StopMove;
        _move.ChangedFacing += ChangedFacing;
    }
}