using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class LootyMove : MonoBehaviour
{
    [SerializeField] private float _acceleration = 30f;
    [SerializeField] private float _deceleration = 40f;

    // 마왕전에서 벗어날 수 없는 영역(월드 좌표). 발이 닿는 바닥이 MawangController의 _moveArea와 같아야 한다
    [SerializeField] private Rect _battleArea = new Rect(-8f, -3.02f, 16f, 4.1f);

    private Looty _looty;
    private LootyStateMachine _lootyStateMachine;
    private Rigidbody2D _rigidbody;

    private bool _isInBattle;
    private bool _isMoving;
    private Vector2 _direction;

    // 연출이 정해 준 목적지. 닿을 때까지 입력을 받지 않고 스스로 달려간다
    private Vector2? _destination;
    private float _runSpeed;

    private FacingDirection _currentFacingDirection = FacingDirection.West;
    public FacingDirection CurrentFacingDirection => _currentFacingDirection;

    public bool IsRunning => _destination.HasValue;
    public float Speed => IsRunning ? _runSpeed : _looty.MoveSpeed;

    public event Action<FacingDirection> StartMove;
    public event Action<FacingDirection> ChangedFacing;
    public event Action StopMove;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        _direction = Vector2.zero;
        Move();
    }

    private void FixedUpdate()
    {
        if (IsRunning)
        {
            Run();
            return;
        }

        // 목표 속도까지 서서히 가감속한다
        Vector2 targetVelocity = _direction * _looty.MoveSpeed;
        float rate = _direction == Vector2.zero ? _deceleration : _acceleration;
        _rigidbody.linearVelocity =
            Vector2.MoveTowards(_rigidbody.linearVelocity, targetVelocity, rate * Time.fixedDeltaTime);

        if (_isInBattle) KeepInBattleArea();
    }

    public void Initialize(Looty looty, LootyStateMachine lootyStateMachine)
    {
        _looty = looty;
        _lootyStateMachine = lootyStateMachine;
    }

    public void RunTo(Vector2 destination, float speed)
    {
        _destination = destination;
        _runSpeed = speed;
    }

    public void StopRunning()
    {
        _destination = null;
        _rigidbody.linearVelocity = Vector2.zero;
    }

    public void EnterBattle(Vector2 position)
    {
        _isInBattle = true;
        _rigidbody.linearVelocity = Vector2.zero;
        _rigidbody.position = position;
        transform.position = position;
    }

    // 맞은 방향으로 밀려난다. 밀린 속도는 평소의 가감속으로 잦아든다
    public void Knockback(Vector2 direction, float speed)
    {
        // 바로 머리 위에서 맞으면 바라보던 반대쪽으로 밀려난다
        if (direction.sqrMagnitude < 0.01f) direction = -_currentFacingDirection.ToVector();

        _rigidbody.linearVelocity = direction.normalized * speed;
    }

    // 목적지를 지나치지 않도록 다음 물리 프레임에 갈 만큼만 속도를 준다
    private void Run()
    {
        Vector2 offset = _destination.Value - _rigidbody.position;
        if (offset.sqrMagnitude < 0.0001f)
        {
            StopRunning();
            return;
        }

        _rigidbody.linearVelocity = Vector2.ClampMagnitude(offset / Time.fixedDeltaTime, _runSpeed);
    }

    // 다음 물리 프레임에 영역을 벗어나지 않도록 속도를 줄인다
    private void KeepInBattleArea()
    {
        Vector2 position = _rigidbody.position;
        Vector2 next = position + _rigidbody.linearVelocity * Time.fixedDeltaTime;
        next.x = Mathf.Clamp(next.x, _battleArea.xMin, _battleArea.xMax);
        next.y = Mathf.Clamp(next.y, _battleArea.yMin, _battleArea.yMax);
        _rigidbody.linearVelocity = (next - position) / Time.fixedDeltaTime;
    }

    private FacingDirection GetDirection(out Vector2 direction)
    {
        Keyboard keyboard = Keyboard.current;

        direction = Vector2.zero;
        FacingDirection facingDirection = _currentFacingDirection;
        if (IsRunning)
        {
            direction = (_destination.Value - _rigidbody.position).normalized;
            return direction == Vector2.zero ? facingDirection : direction.ToFacing();
        }

        if (keyboard == null) return facingDirection;

        // 강화 화면처럼 게임이 멈춘 동안에는 멈춰 선다
        if (GameFlowManager.Instance != null && !GameFlowManager.Instance.IsPlaying) return facingDirection;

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

        // 대각선 이동이 더 빨라지지 않게 한다
        direction.Normalize();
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

        bool isFacingChanged = _currentFacingDirection != facingDirection;
        _currentFacingDirection = facingDirection;

        if (!_isMoving)
        {
            _isMoving = true;
            StartMove?.Invoke(facingDirection);
        }
        else if (isFacingChanged)
        {
            ChangedFacing?.Invoke(facingDirection);
        }

        // 실제 이동은 FixedUpdate에서 처리한다
        _direction = direction;
    }
}
