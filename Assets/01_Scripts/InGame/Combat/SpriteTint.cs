using UnityEngine;

// 스프라이트의 색을 잠깐 바꾸는 연출. 맞으면 번쩍이고, 힘을 모으는 동안 깜빡이고, 쓰러지면 흐려진다
public class SpriteTint : MonoBehaviour, IHitReaction
{
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Color _hitColor = new Color(1f, 0.45f, 0.45f);
    [SerializeField] private float _hitDuration = 0.15f;
    [SerializeField] private Color _chargeColor = new Color(1f, 0.35f, 0.6f);
    [SerializeField] private float _chargeBlinkSpeed = 24f;

    private float _hitEndTime;

    public bool IsCharging { get; set; }
    public float Alpha { get; set; } = 1f;

    private void LateUpdate()
    {
        Color color = Color.white;
        if (IsCharging) color = Color.Lerp(color, _chargeColor, 0.5f + 0.5f * Mathf.Sin(Time.time * _chargeBlinkSpeed));

        float hit = Mathf.Clamp01((_hitEndTime - Time.time) / _hitDuration);
        color = Color.Lerp(color, _hitColor, hit);
        color.a = Alpha;
        _spriteRenderer.color = color;
    }

    public void React(ClickInfo clickInfo)
    {
        Flash();
    }

    public void Flash()
    {
        _hitEndTime = Time.time + _hitDuration;
    }
}
