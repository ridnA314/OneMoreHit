using UnityEngine;

// 보따리가 커지면서 떨어져 바닥에서 통통 튀는 등장 연출
[RequireComponent(typeof(Bundle))]
public class BundleAppearEffect : MonoBehaviour
{
    [SerializeField] private Transform _visual;
    [SerializeField] private GroundShadow _shadow;
    [SerializeField] private float _duration = 0.7f;
    [SerializeField] private float _dropHeight = 1.2f;
    [SerializeField] private float _squash = 0.3f;

    // 전체 길이 중 커지는 구간의 비율
    private const float PopRatio = 0.25f;

    // 바닥에 닿는 시점(0~1)과 그때 찌그러지는 세기
    private static readonly Vector2[] Landings =
    {
        new Vector2(1f / 2.75f, 1f), new Vector2(2f / 2.75f, 0.5f), new Vector2(2.5f / 2.75f, 0.2f),
    };

    private const float SquashWidth = 0.09f;

    private Vector3 _restPosition;
    private float _elapsed;

    private void Awake()
    {
        _restPosition = _visual.localPosition;
        GetComponent<Bundle>().Initialized += Play;
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(_elapsed / _duration);
        Apply(progress);

        if (progress >= 1f) enabled = false;
    }

    public void Finish()
    {
        Apply(1f);
        enabled = false;
    }

    private void Play()
    {
        _elapsed = 0f;
        Apply(0f);
        enabled = true;
        SfxManager.Play(SfxType.BundleSpawn);
    }

    private void Apply(float progress)
    {
        float height = _dropHeight * (1f - EaseOutBounce(progress));
        _visual.localPosition = _restPosition + Vector3.up * height;
        _shadow.Place(Vector2.zero, height);

        float pop = Mathf.SmoothStep(0f, 1f, progress / PopRatio);
        float squash = GetSquash(progress);
        _visual.localScale = new Vector3(pop * (1f + squash), pop * (1f - squash), 1f);
    }

    private float GetSquash(float progress)
    {
        float squash = 0f;
        foreach (Vector2 landing in Landings)
        {
            float closeness = Mathf.Clamp01(1f - Mathf.Abs(progress - landing.x) / SquashWidth);
            squash = Mathf.Max(squash, closeness * landing.y);
        }

        return squash * _squash;
    }

    private static float EaseOutBounce(float t)
    {
        const float N = 7.5625f;
        const float D = 2.75f;

        if (t < 1f / D) return N * t * t;
        if (t < 2f / D) return N * (t -= 1.5f / D) * t + 0.75f;
        if (t < 2.5f / D) return N * (t -= 2.25f / D) * t + 0.9375f;
        return N * (t -= 2.625f / D) * t + 0.984375f;
    }
}
