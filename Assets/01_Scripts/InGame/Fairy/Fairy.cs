using UnityEngine;

// 마몽 둘레를 맴돌다가 정해진 간격마다 달려들어 때리는 요정 하나
public class Fairy : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;

    // 마몽을 중심으로 도는 타원의 크기와 속도(도/초)
    [SerializeField] private Vector2 _orbitRadius = new Vector2(1.5f, 0.7f);
    [SerializeField] private Vector2 _orbitCenter = new Vector2(0f, 0.6f);
    [SerializeField] private float _orbitSpeed = 50f;
    [SerializeField] private float _bobHeight = 0.12f;
    [SerializeField] private float _bobSpeed = 5f;

    // 때리기 전 달려드는 시간과, 때린 뒤 돌아오는 시간(초)
    [SerializeField] private float _dashDuration = 0.15f;
    [SerializeField] private float _returnDuration = 0.25f;

    private Mamong _mamong;
    private float _interval;
    private float _angle;
    private float _timeToHit;
    private float _timeSinceHit = float.PositiveInfinity;

    // 여럿이면 자리와 때리는 시점을 고르게 나눈다
    public void Initialize(Mamong mamong, int index, int count, float interval)
    {
        _mamong = mamong;
        _interval = interval;
        _angle = 360f * index / count;
        _timeToHit = interval * (index + 1) / count;
        Move();
    }

    private void Update()
    {
        if (GameFlowManager.Instance == null) return;

        // 강화나 도감 화면을 연 동안에는 멈추고, 마왕을 부르는 동안에는 때리지 않고 맴돌기만 한다
        bool canHit = GameFlowManager.Instance.IsPlaying;
        if (!canHit && GameFlowManager.Instance.CurrentState != GameState.BossCall) return;

        _angle += _orbitSpeed * Time.deltaTime;
        _timeSinceHit += Time.deltaTime;
        if (canHit) _timeToHit -= Time.deltaTime;
        if (_timeToHit <= 0f)
        {
            _timeToHit += _interval;
            _timeSinceHit = 0f;
            _mamong.Hit(new ClickInfo(1, GetTarget(), ClickType.Auto));
        }

        Move();
    }

    private void Move()
    {
        Vector2 target = GetTarget();
        float radian = _angle * Mathf.Deg2Rad;
        Vector2 orbit = target + new Vector2(Mathf.Cos(radian) * _orbitRadius.x, Mathf.Sin(radian) * _orbitRadius.y);
        orbit.y += Mathf.Sin(Time.time * _bobSpeed) * _bobHeight;

        float dash = Mathf.Clamp01(1f - _timeToHit / _dashDuration);
        float back = Mathf.Clamp01(1f - _timeSinceHit / _returnDuration);
        transform.position = Vector2.Lerp(orbit, target, Mathf.Max(dash * dash, back * back));
        _spriteRenderer.flipX = orbit.x > target.x;
    }

    private Vector2 GetTarget()
    {
        return (Vector2)_mamong.transform.position + _orbitCenter;
    }
}
