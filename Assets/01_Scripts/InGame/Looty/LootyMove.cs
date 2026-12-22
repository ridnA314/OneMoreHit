using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class LootyMove : MonoBehaviour
{
    private CharacterController _characterController;
    private Looty _looty;
    private LootyStateMachine _lootyStateMachine;

    private bool _isMoving;

    private FacingDirection _currentFacingDirection;
    public FacingDirection CurrentFacingDirection => _currentFacingDirection;

    public event Action<FacingDirection> StartMove;
    public event Action<FacingDirection> ChangedFacing;
    public event Action StopMove;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        Move();
    }

    public void Initialize(Looty looty, LootyStateMachine lootyStateMachine)
    {
        _looty = looty;
        _lootyStateMachine = lootyStateMachine;
    }

    private FacingDirection GetDirection(out Vector2 direction)
    {
        Keyboard keyboard = Keyboard.current;

        direction = Vector2.zero;
        FacingDirection facingDirection = FacingDirection.North;

        if (keyboard.wKey.isPressed)
        {
            direction.y = 1f;
            facingDirection = FacingDirection.North;
        }
        else if (keyboard.sKey.isPressed)
        {
            direction.y = -1f;
            facingDirection = FacingDirection.South;
        }

        if (keyboard.aKey.isPressed)
        {
            direction.x = -1f;
            facingDirection = FacingDirection.West;
        }
        else if (keyboard.dKey.isPressed)
        {
            direction.x = 1f;
            facingDirection = FacingDirection.East;
        }

        return facingDirection;
    }

    private void Move()
    {
        if (!_lootyStateMachine.CanMove) return;
        //playing 중이 아니거나 장소가 field가 아니라면 불가

        FacingDirection facingDirection = GetDirection(out Vector2 direction);
        if (direction.sqrMagnitude <= 0.01f)
        {
            if (!_isMoving) return;
            if (!_lootyStateMachine.TryChangeState(StateType.Idle)
                && _lootyStateMachine.CurrentState != StateType.Idle) return;

            _isMoving = false;
            StopMove?.Invoke();
            return;
        }

        if (!_lootyStateMachine.TryChangeState(StateType.Moving)
            && _lootyStateMachine.CurrentState != StateType.Moving) return;

        if (!_isMoving)
        {
            _isMoving = true;
            StartMove?.Invoke(facingDirection);
        }

        if (_currentFacingDirection != facingDirection)
        {
            ChangedFacing?.Invoke(facingDirection);
            _currentFacingDirection = facingDirection;
        }

        //Move Process
        _characterController.Move(direction * (_looty.MoveSpeed * Time.deltaTime));
    }
}
