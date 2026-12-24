using System.Collections;
using UnityEngine;

// 마왕을 부르는 연출. Looty가 마몽에게 달려가 마구 때리고, 마몽이 크게 울면 곧바로 마왕전으로 넘긴다
public class BossCallDirector : MonoBehaviour
{
    [SerializeField] private LootyMove _lootyMove;
    [SerializeField] private LootyAttack _lootyAttack;
    [SerializeField] private Mamong _mamong;
    [SerializeField] private CameraShaker _cameraShaker;

    [Header("달려가기")]
    // 때릴 때 서는 자리. 마몽의 오른쪽에 설 때 기준이고, 왼쪽에서 오면 좌우를 뒤집는다
    [SerializeField] private Vector2 _standOffset = new Vector2(1.45f, 0f);
    [SerializeField] private float _runSpeed = 10f;

    // 무언가에 막혀 자리에 닿지 못해도 이 시간이 지나면 때리기 시작한다
    [SerializeField] private float _maxRunDuration = 1.2f;

    [Header("때리기")]
    [SerializeField] private int _hitCount = 9;

    // 첫 타격과 마지막 타격의 간격(초). 때릴수록 빨라진다
    [SerializeField] private float _firstInterval = 0.3f;
    [SerializeField] private float _lastInterval = 0.14f;
    [SerializeField] private float _hitShake = 0.06f;

    [Header("울음")]
    // 울기 시작해서 화면이 어두워질 때까지
    [SerializeField] private float _bawlDuration = 1f;
    [SerializeField] private float _bawlShake = 0.22f;

    private void Start()
    {
        GameFlowManager.Instance.StateChanged += OnStateChanged;
    }

    private void OnDestroy()
    {
        if (GameFlowManager.Instance != null) GameFlowManager.Instance.StateChanged -= OnStateChanged;
    }

    private void OnStateChanged(GameState previous, GameState next)
    {
        if (next == GameState.BossCall) StartCoroutine(PlayCall());
    }

    private IEnumerator PlayCall()
    {
        yield return RunToMamong();
        yield return Beat();

        _mamong.Bawl();
        _cameraShaker.Shake(_bawlShake, _bawlDuration);
        yield return new WaitForSeconds(_bawlDuration);

        GameFlowManager.Instance.StartBossIntro();
    }

    private IEnumerator RunToMamong()
    {
        Vector2 target = _mamong.transform.position;
        float side = _lootyMove.transform.position.x < target.x ? -1f : 1f;
        _lootyMove.RunTo(target + new Vector2(_standOffset.x * side, _standOffset.y), _runSpeed);

        float limitTime = Time.time + _maxRunDuration;
        yield return new WaitUntil(() => !_lootyMove.IsRunning || Time.time >= limitTime);
        _lootyMove.StopRunning();
    }

    private IEnumerator Beat()
    {
        Vector2 target = _mamong.transform.position;
        ClickInfo clickInfo = new ClickInfo(0, target, ClickType.BossCall);
        for (int i = 0; i < _hitCount; i++)
        {
            _lootyAttack.Swing(_mamong, target, clickInfo);
            yield return new WaitForSeconds(_lootyAttack.ImpactDelay);

            _cameraShaker.Shake(_hitShake, 0.12f);
            float interval = Mathf.Lerp(_firstInterval, _lastInterval, i / (_hitCount - 1f));
            yield return new WaitForSeconds(interval - _lootyAttack.ImpactDelay);
        }
    }
}
