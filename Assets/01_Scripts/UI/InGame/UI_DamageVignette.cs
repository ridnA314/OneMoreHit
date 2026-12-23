using UnityEngine;
using UnityEngine.UI;

// Looty가 맞으면 화면 가장자리가 붉게 번쩍였다가 사라진다. 게임 오버로 시간이 멈춰도 끝까지 사라진다
[RequireComponent(typeof(Image))]
public class UI_DamageVignette : MonoBehaviour
{
    // 최대 체력의 이만큼을 한 번에 잃으면 가장 진하다
    private const float HeavyDamageRatio = 0.3f;

    [SerializeField] private Looty _looty;
    [SerializeField] private float _duration = 0.45f;

    // 약한 타격과 가장 강한 타격의 진하기
    [SerializeField, Range(0f, 1f)] private float _minAlpha = 0.35f;
    [SerializeField, Range(0f, 1f)] private float _maxAlpha = 0.75f;

    private Image _image;
    private float _alpha;
    private float _remaining;

    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    private void OnEnable()
    {
        _looty.Damaged += Flash;
        _remaining = 0f;
        Refresh();
    }

    private void OnDisable()
    {
        _looty.Damaged -= Flash;
    }

    private void Update()
    {
        if (_remaining <= 0f) return;

        _remaining -= Time.unscaledDeltaTime;
        Refresh();
    }

    private void Flash(float damage, Vector2 source)
    {
        _alpha = Mathf.Lerp(_minAlpha, _maxAlpha, damage / _looty.MaxHealth / HeavyDamageRatio);
        _remaining = _duration;
        Refresh();
    }

    private void Refresh()
    {
        Color color = _image.color;
        color.a = _alpha * Mathf.Clamp01(_remaining / _duration);
        _image.color = color;
        _image.enabled = color.a > 0f;
    }
}
