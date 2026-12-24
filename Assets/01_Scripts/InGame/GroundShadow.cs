using UnityEngine;

// 물체가 떠 있어도 바닥에 남는 그림자. 물체의 크기와 투명도를 따라가고, 물체가 높이 뜰수록 작고 옅어진다
[RequireComponent(typeof(SpriteRenderer))]
public class GroundShadow : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _target;

    // 이 높이까지 뜨면 그림자의 크기와 진하기가 _minRatio배로 줄어든다
    [SerializeField] private float _maxHeight = 1.2f;
    [SerializeField, Range(0f, 1f)] private float _minRatio = 0.5f;

    private SpriteRenderer _spriteRenderer;
    private Vector3 _restPosition;
    private Vector3 _restScale;
    private float _restAlpha;
    private Vector3 _offset;
    private float _height;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _restPosition = transform.localPosition;
        _restScale = transform.localScale;
        _restAlpha = _spriteRenderer.color.a;

        // 물체는 커지면서 나타나므로 그 전에 그림자만 먼저 보이지 않게 한다
        transform.localScale = Vector3.zero;
    }

    // 등장과 퇴장 연출이 물체를 움직인 다음에 맞춘다
    private void LateUpdate()
    {
        float ratio = Mathf.Lerp(1f, _minRatio, _height / _maxHeight);
        transform.localPosition = _restPosition + _offset;
        transform.localScale = _restScale * (_target.transform.localScale.x * ratio);

        Color color = _spriteRenderer.color;
        color.a = _restAlpha * _target.color.a * ratio;
        _spriteRenderer.color = color;
    }

    // 물체가 제자리에서 바닥을 따라 벗어난 거리와, 바닥에서 뜬 높이를 알려 준다
    public void Place(Vector2 offset, float height)
    {
        _offset = offset;
        _height = height;
    }
}
