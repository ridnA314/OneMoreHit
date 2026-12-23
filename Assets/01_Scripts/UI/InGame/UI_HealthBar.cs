using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 마왕전의 체력 바. 체력이 있는 오브젝트(Looty, Mawang)를 하나 골라 보여 준다
public class UI_HealthBar : MonoBehaviour
{
    [SerializeField] private GameObject _target;
    [SerializeField] private Image _fill;
    [SerializeField] private TextMeshProUGUI _valueText;

    private IHealth _health;

    private void OnEnable()
    {
        _health = _target.GetComponent<IHealth>();
        _health.HealthChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        _health.HealthChanged -= Refresh;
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
