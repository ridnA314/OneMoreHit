using System.Collections.Generic;
using UnityEngine;

// 마왕의 유한 상태 머신. 쫓아가기 → (전조) → 패턴 → 쫓아가기를 되풀이한다. 패턴이 끊기면 그로기를 거쳐 쫓아간다.
// 패턴을 추가하려면 BossPatternType과 boss_patterns 테이블에 넣고, MawangPatternState를 상속해 _patternStates에 등록한다
[RequireComponent(typeof(Mawang))]
public class MawangController : MonoBehaviour
{
    // 마왕의 그리는 순서. Looty는 0, Looty의 그림자는 -1이다. 바로 뒤 번호는 마왕 뒤에 떨어진 운석이 쓴다
    private const int FrontOrder = 2;
    private const int BackOrder = -2;

    [SerializeField] private Looty _looty;
    [SerializeField] private MawangAnimation _animation;
    [SerializeField] private SpriteTint _tint;
    [SerializeField] private AreaWarning _warningPrefab;
    [SerializeField] private Meteor _meteorPrefab;
    [SerializeField] private NovaBeam _novaBeam;
    [SerializeField] private ShockWave _shockWavePrefab;

    // 기를 모으는 마왕을 때렸을 때 튀는 불꽃
    [SerializeField] private HitSpark _chargeCrackPrefab;

    // 마왕의 몸 바로 앞에 그리는 효과(손에 모이는 기운, 그로기의 파편과 별). 그림은 마왕의 클립이 바꾼다
    [SerializeField] private SpriteRenderer _frontEffect;
    [SerializeField] private CameraShaker _cameraShaker;

    // 발이 닿을 수 있는 바닥(월드 좌표)
    [SerializeField] private Rect _moveArea = new Rect(-8f, -3.7f, 16f, 4.9f);

    // Looty에게 이만큼 다가가면 멈춘다
    [SerializeField] private float _stopDistance = 1.8f;

    // 발끝에서 이 높이까지는 발이 차지하는 자리로 본다. Looty나 운석이 여기에 걸치면 마왕보다 앞에 그린다
    [SerializeField] private float _footDepth = 0.4f;
    [SerializeField] private float _deathDuration = 1.2f;

    private readonly Dictionary<BossPatternType, MawangPatternState> _patternStates =
        new Dictionary<BossPatternType, MawangPatternState>();
    private readonly Dictionary<BossPatternType, float> _readyTimes = new Dictionary<BossPatternType, float>();

    private SpriteRenderer _spriteRenderer;
    private MawangChaseState _chaseState;
    private MawangWindupState _windupState;
    private MawangGroggyState _groggyState;
    private MawangDeadState _deadState;
    private MawangState _current;

    public Mawang Mawang { get; private set; }
    public Looty Looty => _looty;
    public MawangAnimation Animation => _animation;
    public SpriteTint Tint => _tint;
    public Meteor MeteorPrefab => _meteorPrefab;
    public NovaBeam NovaBeam => _novaBeam;
    public ShockWave ShockWavePrefab => _shockWavePrefab;
    public HitSpark ChargeCrackPrefab => _chargeCrackPrefab;
    public SpriteRenderer SpriteRenderer => _spriteRenderer;
    public float DeathDuration => _deathDuration;

    // 스프라이트의 배율. 그림에서 잰 거리에 곱해 쓴다. 맞아서 찌그러진 만큼은 넣지 않는다
    public float Scale => transform.lossyScale.y * _animation.transform.localScale.y;

    public Vector2 Position
    {
        get => transform.position;
        set => transform.position = Clamp(value);
    }

    // 발이 바닥에서 떠 있는 높이(월드 좌표). 그림자는 바닥에 남는다
    public float Height
    {
        set => _animation.transform.localPosition = Vector3.up * (value / transform.lossyScale.y);
    }

    private void Awake()
    {
        Mawang = GetComponent<Mawang>();
        _spriteRenderer = _animation.GetComponent<SpriteRenderer>();

        _chaseState = new MawangChaseState(this);
        _windupState = new MawangWindupState(this);
        _groggyState = new MawangGroggyState(this);
        _deadState = new MawangDeadState(this);
        _patternStates[BossPatternType.Attack] = new MawangAttackState(this);
        _patternStates[BossPatternType.Stomp] = new MawangStompState(this);
        _patternStates[BossPatternType.MeteorFall] = new MawangMeteorFallState(this);
        _patternStates[BossPatternType.Breaker] = new MawangBreakerState(this);
        _patternStates[BossPatternType.Nova] = new MawangNovaState(this);
        _patternStates[BossPatternType.ShockWave] = new MawangShockWaveState(this);
    }

    private void OnEnable()
    {
        Mawang.Damaged += OnDamaged;
        Mawang.Died += Die;
    }

    private void OnDisable()
    {
        Mawang.Damaged -= OnDamaged;
        Mawang.Died -= Die;
    }

    private void Start()
    {
        _animation.Play(MawangMotion.Idle, GetFacingToLooty());
    }

    private void Update()
    {
        SortWithLooty();

        // 등장 연출이 끝나고 전투가 시작될 때까지 서서 기다린다. 쓰러지는 연출은 클리어한 뒤에 이어진다
        if (!GameFlowManager.Instance.IsPlaying && _current != _deadState) return;

        if (_current == null) Chase();
        _current.Tick(Time.deltaTime);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(_moveArea.center, _moveArea.size);
    }

    public void Chase()
    {
        ChangeState(_chaseState);
    }

    // 쓰던 패턴을 끊고 한동안 움직이지 못하게 한다
    public void Stagger(float duration)
    {
        _groggyState.SetDuration(duration);
        ChangeState(_groggyState);
    }

    // 전조가 있는 패턴은 먼저 멈춰 서서 힘을 모은다
    public void StartPattern(BossPattern pattern)
    {
        _readyTimes[pattern.Pattern] = Time.time + pattern.Cooldown;

        MawangPatternState next = _patternStates[pattern.Pattern];
        next.SetPattern(pattern);
        if (pattern.Windup <= 0f)
        {
            ChangeState(next);
            return;
        }

        _windupState.SetNext(next);
        ChangeState(_windupState);
    }

    public void ChangeState(MawangState next)
    {
        _current?.Exit();
        _current = next;
        _current.Enter();
    }

    public bool TryPickPattern(out BossPattern pattern)
    {
        float distance = GroundArea.GetDistance(Position, _looty.GroundPosition);
        return BossPatternPicker.TryPick(Mawang.Patterns, distance, Mawang.HealthRatio, IsReady, out pattern);
    }

    // 멈출 거리까지 다가갔으면 false
    public bool TryMoveToLooty(float deltaTime)
    {
        if (GroundArea.GetDistance(Position, _looty.GroundPosition) <= _stopDistance) return false;

        Position = Vector2.MoveTowards(Position, _looty.GroundPosition, Mawang.MoveSpeed * deltaTime);
        return true;
    }

    public FacingDirection GetFacingToLooty()
    {
        return (_looty.GroundPosition - Position).ToFacing();
    }

    // 바닥의 이 위치가 마왕의 발 뒤로 완전히 넘어갔는지
    public bool IsBehind(Vector2 groundPosition)
    {
        return Position.y + _footDepth < groundPosition.y;
    }

    public float GetDamage(BossPattern pattern)
    {
        return Mawang.AttackPower * pattern.DamageMultiplier;
    }

    public void ShowWarning(Vector2 center, float radius, float duration)
    {
        Instantiate(_warningPrefab, center, Quaternion.identity).Show(radius, duration);
    }

    // 땅을 울리는 공격이 닿는 순간의 연출
    public void ShakeGround(float strength)
    {
        _cameraShaker.Shake(strength, 0.35f);
    }

    public Vector2 Clamp(Vector2 position)
    {
        return new Vector2(
            Mathf.Clamp(position.x, _moveArea.xMin, _moveArea.xMax),
            Mathf.Clamp(position.y, _moveArea.yMin, _moveArea.yMax));
    }

    // 움직일 수 있는 바닥에서 이 위치의 오른쪽이 더 넓은지
    public bool IsRoomOnRight(Vector2 position)
    {
        return position.x < _moveArea.center.x;
    }

    private bool IsReady(BossPatternType pattern)
    {
        // 서버에만 있고 아직 구현하지 않은 패턴은 고르지 않는다
        if (!_patternStates.ContainsKey(pattern)) return false;

        return !_readyTimes.TryGetValue(pattern, out float readyTime) || Time.time >= readyTime;
    }

    private void OnDamaged()
    {
        _current?.OnDamaged();
    }

    private void Die()
    {
        ChangeState(_deadState);
        GameFlowManager.Instance.GameClear();
    }

    // Looty가 발 뒤로 완전히 넘어갔을 때만 마왕을 앞에 그린다. 뒤로 갈 때는 Looty의 그림자(-1)보다도 뒤에 둔다.
    // 순서를 견주려면 스프라이트의 소팅 레이어가 Looty와 같아야 한다
    private void SortWithLooty()
    {
        _spriteRenderer.sortingOrder = IsBehind(_looty.GroundPosition) ? FrontOrder : BackOrder;
        _frontEffect.sortingOrder = _spriteRenderer.sortingOrder + 1;
    }
}
