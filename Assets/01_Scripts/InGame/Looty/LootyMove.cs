using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Looty))]
public class LootyMove : MonoBehaviour
{
    private CharacterController _characterController;
    private Looty _looty;

    private bool _canMove;

    private bool _isMoving;

    private FacingDirection _currentFacingDirection;

    public event Action<FacingDirection> StartMove;
    public event Action<FacingDirection> ChangedFacingDirection;
    public event Action StopMove;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        _looty = GetComponent<Looty>();

        SetActivationMove(true);
    }

    private void Update()
    {
        Move();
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

    public void SetActivationMove(bool activate)
    {
        _canMove = activate;
    }

    private void Move()
    {
        if (!_canMove) return;
        //playing 중이 아니거나 장소가 field가 아니라면 불가

        FacingDirection facingDirection = GetDirection(out Vector2 direction);
        if (direction.sqrMagnitude <= 0.01f)
        {
            if (!_isMoving) return;

            _isMoving = false;
            StopMove?.Invoke();
            return;
        }

        if (!_isMoving)
        {
            _isMoving = true;
            StartMove?.Invoke(facingDirection);
        }

        if (_currentFacingDirection != facingDirection)
        {
            ChangedFacingDirection?.Invoke(facingDirection);
            _currentFacingDirection = facingDirection;
        }

        //Move Process
        _characterController.Move(direction * (_looty.MoveSpeed * Time.deltaTime));
    }
}
