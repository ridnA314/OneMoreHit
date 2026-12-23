using UnityEngine;

// 스프라이트의 색을 잠깐 바꾸는 연출. 맞으면 한 색으로 번쩍이고, 힘을 모으는 동안 깜빡이고, 쓰러지면 흐려진다.
// 번쩍임은 Sprite-Lit-Flash 셰이더가 그리므로 SpriteRenderer에 그 머티리얼을 넣어야 한다
public class SpriteTint : MonoBehaviour
{
    private static readonly int FlashColorId = Shader.PropertyToID("_FlashColor");

    [SerializeField] private SpriteRenderer _spriteRenderer;

    // 알파는 번쩍임이 원래 그림을 덮는 정도다
    [SerializeField] private Color _hitColor = new Color(1f, 1f, 1f, 0.8f);
    [SerializeField] private float _hitDuration = 0.12f;
    [SerializeField] private Color _chargeColor = new Color(1f, 0.35f, 0.6f);
    [SerializeField] private float _chargeBlinkSpeed = 24f;

    private Material _material;
    private float _hitEndTime;
    private float _hitStrength;

    public bool IsCharging { get; set; }
    public float Alpha { get; set; } = 1f;

    private void Awake()
    {
        _material = _spriteRenderer.material;
    }

    private void OnDestroy()
    {
        Destroy(_material);
    }

    private void LateUpdate()
    {
        Color color = Color.white;
        if (IsCharging) color = Color.Lerp(color, _chargeColor, 0.5f + 0.5f * Mathf.Sin(Time.time * _chargeBlinkSpeed));
        color.a = Alpha;
        _spriteRenderer.color = color;

        // 게임 오버로 시간이 멈춰도 번쩍인 채로 남지 않게 한다
        Color flash = _hitColor;
        flash.a *= _hitStrength * Mathf.Clamp01((_hitEndTime - Time.unscaledTime) / _hitDuration);
        _material.SetColor(FlashColorId, flash);
    }

    // strength는 번쩍임의 세기(0~1)
    public void Flash(float strength = 1f)
    {
        _hitStrength = strength;
        _hitEndTime = Time.unscaledTime + _hitDuration;
    }
}
