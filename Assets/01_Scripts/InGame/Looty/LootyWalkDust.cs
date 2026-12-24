using UnityEngine;

// Looty가 걸을 때 발밑에서 이는 약한 먼지. 한 걸음마다 가는 방향의 반대쪽으로 양옆으로 갈라져 날린다
[RequireComponent(typeof(LootyMove))]
public class LootyWalkDust : MonoBehaviour
{
    [SerializeField] private ParticleSystem _dust;

    // 한 걸음의 거리. 걷는 모션이 이동 속도에 맞춰 빨라지므로 속도를 강화해도 그대로다
    [SerializeField] private float _stepDistance = 1.05f;

    // 몸 가운데에서 먼지가 이는 곳까지의 거리
    [SerializeField] private float _footSpread = 0.2f;

    // 먼지가 뒤로 밀리고, 옆으로 퍼지고, 위로 떠오르는 속도의 범위
    [SerializeField] private Vector2 _kickSpeed = new Vector2(0.2f, 0.7f);
    [SerializeField] private Vector2 _spreadSpeed = new Vector2(0.3f, 0.9f);
    [SerializeField] private Vector2 _riseSpeed = new Vector2(0.1f, 0.35f);

    // 옆으로 걸으면 양옆이 화면의 앞뒤가 되어 간격이 이만큼 좁아 보인다
    private const float DepthRatio = 0.25f;

    private LootyMove _move;
    private Vector2 _previousPosition;
    private float _walkedDistance;
    private bool _isWalking;

    private void Awake()
    {
        _move = GetComponent<LootyMove>();
        _previousPosition = transform.position;
    }

    private void OnEnable()
    {
        _move.StartMove += Begin;
        _move.StopMove += End;
    }

    private void OnDisable()
    {
        _move.StartMove -= Begin;
        _move.StopMove -= End;
    }

    private void Update()
    {
        Vector2 position = transform.position;
        Vector2 movement = position - _previousPosition;
        _previousPosition = position;
        if (!_isWalking) return;

        _walkedDistance += movement.magnitude;
        if (_walkedDistance < _stepDistance) return;

        _walkedDistance = 0f;
        Vector2 backward = -movement.normalized;
        Vector2 side = new Vector2(-backward.y, backward.x * DepthRatio);
        Kick(backward, side);
        Kick(backward, -side);
    }

    // 첫 발은 반걸음만 가도 닿는다
    private void Begin(FacingDirection facing)
    {
        _isWalking = true;
        _walkedDistance = _stepDistance * 0.5f;
    }

    private void End()
    {
        _isWalking = false;
    }

    private void Kick(Vector2 backward, Vector2 side)
    {
        ParticleSystem.EmitParams puff = new ParticleSystem.EmitParams
        {
            position = (Vector2)_dust.transform.position + side * _footSpread,
            velocity = backward * Pick(_kickSpeed) + side * Pick(_spreadSpeed) + Vector2.up * Pick(_riseSpeed),
        };
        _dust.Emit(puff, 1);
    }

    private static float Pick(Vector2 range)
    {
        return Random.Range(range.x, range.y);
    }
}
