using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 마왕전의 체력 바. 체력이 있는 오브젝트(Looty, Mawang)를 하나 골라 보여 준다.
// 체력이 줄면 흔들리고, 방금 잃은 만큼이 잠깐 남았다가 따라 줄어든다. 게임 오버로 시간이 멈춰도 끝까지 나온다
public class UI_HealthBar : MonoBehaviour
{
    [SerializeField] private GameObject _target;
    [SerializeField] private Image _fill;
    [SerializeField] private TextMeshProUGUI _valueText;

    [SerializeField] private Image _trail;
    [SerializeField] private float _trailDelay = 0.35f;

    // 1초에 줄어드는 비율
    [SerializeField] private float _trailSpeed = 0.6f;

    [SerializeField] private float _shakeDistance = 8f;
    [SerializeField] private float _shakeDuration = 0.2f;

    private IHealth _health;
    private RectTransform _rectTransform;
    private Vector2 _restPosition;
    private float _trailStartTime;
    private float _shakeEndTime;

    private void Awake()
    {
        _rectTransform = (RectTransform)transform;
        _restPosition = _rectTransform.anchoredPosition;
    }

    private void OnEnable()
    {
        _health = _target.GetComponent<IHealth>();
        _health.HealthChanged += OnHealthChanged;
        Refresh();
        _trail.fillAmount = _fill.fillAmount;
    }

    private void OnDisable()
    {
        _health.HealthChanged -= OnHealthChanged;
        _rectTransform.anchoredPosition = _restPosition;
    }

    private void Update()
    {
        // 회복하면 바로 맞추고, 줄었으면 잠시 뒤에 따라간다
        if (_trail.fillAmount < _fill.fillAmount)
        {
            _trail.fillAmount = _fill.fillAmount;
        }
        else if (Time.unscaledTime >= _trailStartTime)
        {
            _trail.fillAmount = Mathf.MoveTowards(_trail.fillAmount, _fill.fillAmount, _trailSpeed * Time.unscaledDeltaTime);
        }

        float shake = Mathf.Clamp01((_shakeEndTime - Time.unscaledTime) / _shakeDuration);
        _rectTransform.anchoredPosition = _restPosition + Random.insideUnitCircle * (_shakeDistance * shake);
    }

    private void OnHealthChanged()
    {
        float previous = _fill.fillAmount;
        Refresh();
        if (_fill.fillAmount >= previous) return;

        _trailStartTime = Time.unscaledTime + _trailDelay;
        _shakeEndTime = Time.unscaledTime + _shakeDuration;
    }

    private void Refresh()
    {
        _fill.fillAmount = _health.CurrentHealth / _health.MaxHealth;
        _valueText.text = Format(_health.CurrentHealth) + " / " + Format(_health.MaxHealth);
    }

    // 조금이라도 남았으면 0으로 보이지 않게 올림한다
    private static string Format(float health)
    {
        return Mathf.CeilToInt(health).ToString("N0", CultureInfo.InvariantCulture);
    }
}
