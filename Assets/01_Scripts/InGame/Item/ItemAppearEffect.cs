using UnityEngine;

// 아이템이 보따리 위로 솟았다가 놓일 자리로 내려와 둥실거리는 연출
public class ItemAppearEffect : MonoBehaviour
{
    [SerializeField] private Transform _visual;
    [SerializeField] private GroundShadow _shadow;
    [SerializeField] private float _duration = 0.45f;
    [SerializeField] private float _riseHeight = 1f;
    [SerializeField] private float _floatHeight = 0.06f;
    [SerializeField] private float _floatSpeed = 3f;

    // 전체 길이 중 커지는 구간의 비율
    private const float PopRatio = 0.4f;

    private Vector3 _restPosition;
    private Vector3 _launchOffset;
    private float _elapsed;

    private void Awake()
    {
        _restPosition = _visual.localPosition;
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(_elapsed / _duration);

        _visual.localScale = Vector3.one * Mathf.SmoothStep(0f, 1f, progress / PopRatio);

        // 솟아오르는 동안은 포물선, 이후에는 제자리에서 위아래로 움직인다
        float height = progress < 1f
            ? 4f * _riseHeight * progress * (1f - progress)
            : _floatHeight * Mathf.Sin((_elapsed - _duration) * _floatSpeed);
        Vector3 offset = _launchOffset * (1f - progress);
        _visual.localPosition = _restPosition + offset + Vector3.up * height;
        _shadow.Place(offset, height);
    }

    // 이 위치(월드 좌표)에서 튀어나와 제자리로 날아간다
    public void LaunchFrom(Vector2 position)
    {
        _launchOffset = position - (Vector2)transform.position;
        _elapsed = 0f;
        _visual.localScale = Vector3.zero;
        enabled = true;
    }

    public void Finish()
    {
        _visual.localScale = Vector3.one;
        enabled = false;
    }
}
