using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Gauge : MonoBehaviour
{
    [SerializeField] private Mamong _mamong;
    [SerializeField] private TextMeshProUGUI _chargeText;
    [SerializeField] private Image _chargeFill;

    private const string TearGaugeText = "{0} / {1}";

    private void Awake()
    {
        if (_mamong == null)
        {
            Debug.LogWarning("UI_Gauge: _mamong == null");
            Destroy(gameObject);
            return;
        }
    }

    private void OnEnable()
    {
        _mamong.OnChargeTear += Refresh;
    }

    private void OnDisable()
    {
        _mamong.OnChargeTear -= Refresh;
    }

    private void Start()
    {
        Refresh();
    }

    private void Refresh()
    {
        int currentTearGauge = _mamong.TearGauge;
        int maxTearGauge = _mamong.MaxTearGauge;

        _chargeText.text = string.Format(TearGaugeText, currentTearGauge, maxTearGauge);
        _chargeFill.fillAmount = (float)currentTearGauge / maxTearGauge;
    }
}