using UnityEngine;

// 글리치 보따리, 신성 보따리와 그 아이템을 색으로 구분한다. 전용 그림이 생기면 이 컴포넌트를 바꾼다
public class SpecialGlow : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Color _glitchColorA = new Color(0.35f, 1f, 1f);
    [SerializeField] private Color _glitchColorB = new Color(1f, 0.4f, 1f);
    [SerializeField] private float _glitchSpeed = 10f;
    [SerializeField] private Color _holyColor = new Color(1f, 0.85f, 0.3f);
    [SerializeField] private float _holySpeed = 4f;

    private bool _isGlitch;
    private bool _isHoly;

    private void Awake()
    {
        if (TryGetComponent(out Bundle bundle)) bundle.Initialized += () => Show(bundle.IsGlitch, bundle.IsHoly);
        else if (TryGetComponent(out Item item)) item.Initialized += () => Show(false, item.IsHoly);
    }

    private void LateUpdate()
    {
        Color color = Color.white;

        // 글리치는 두 색을 뚝뚝 끊어 오가고, 신성은 천천히 금빛으로 물든다
        if (_isGlitch) color = Mathf.Repeat(Time.time * _glitchSpeed, 2f) < 1f ? _glitchColorA : _glitchColorB;
        if (_isHoly) color = Color.Lerp(color, _holyColor, 0.65f + 0.35f * Mathf.Sin(Time.time * _holySpeed));

        SetColor(color);
    }

    private void Show(bool isGlitch, bool isHoly)
    {
        _isGlitch = isGlitch;
        _isHoly = isHoly;
        enabled = isGlitch || isHoly;

        // 돌려쓰기 전에 물든 색을 지운다
        SetColor(Color.white);
    }

    // 투명도는 사라지는 연출이 쓴다
    private void SetColor(Color color)
    {
        color.a = _spriteRenderer.color.a;
        _spriteRenderer.color = color;
    }
}
