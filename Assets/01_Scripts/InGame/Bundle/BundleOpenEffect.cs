using UnityEngine;

// 열린 보따리가 들썩이다가 부풀며 사라지는 연출. 끝나면 보따리를 풀로 돌려보낸다
[RequireComponent(typeof(Bundle))]
[RequireComponent(typeof(BundleAppearEffect))]
public class BundleOpenEffect : MonoBehaviour
{
    [SerializeField] private Transform _visual;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private float _duration = 0.4f;
    [SerializeField] private float _wobbleAngle = 14f;
    [SerializeField] private float _burstScale = 1.4f;

    // 전체 길이 중 들썩이는 구간의 비율. 나머지는 부풀며 사라진다
    private const float WobbleRatio = 0.65f;
    private const float WobbleCount = 2f;

    private Bundle _bundle;
    private bool _isPlaying;
    private float _elapsed;

    private void Awake()
    {
        _bundle = GetComponent<Bundle>();
        _bundle.Initialized += ResetState;
    }

    private void OnEnable()
    {
        _bundle.Opened += Play;
    }

    private void OnDisable()
    {
        _bundle.Opened -= Play;
    }

    private void Update()
    {
        if (!_isPlaying) return;

        _elapsed += Time.deltaTime;
        float progress = _elapsed / _duration;
        if (progress >= 1f)
        {
            _bundle.Finish();
            return;
        }

        if (progress < WobbleRatio)
        {
            Wobble(progress / WobbleRatio);
        }
        else
        {
            Burst((progress - WobbleRatio) / (1f - WobbleRatio));
        }
    }

    private void ResetState()
    {
        _isPlaying = false;
        _elapsed = 0f;
        _visual.localRotation = Quaternion.identity;
        SetAlpha(1f);
    }

    private void Play(Bundle bundle)
    {
        // 떨어지는 중에 열려도 두 연출이 겹치지 않게 한다
        GetComponent<BundleAppearEffect>().Finish();
        SfxManager.Play(SfxType.BundleOpen);
        _isPlaying = true;
    }

    private void Wobble(float t)
    {
        float angle = Mathf.Sin(t * WobbleCount * 2f * Mathf.PI) * _wobbleAngle;
        _visual.localRotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void Burst(float t)
    {
        _visual.localRotation = Quaternion.identity;
        _visual.localScale = Vector3.one * Mathf.Lerp(1f, _burstScale, t);
        SetAlpha(1f - t);
    }

    private void SetAlpha(float alpha)
    {
        Color color = _spriteRenderer.color;
        color.a = alpha;
        _spriteRenderer.color = color;
    }
}
