using System.Globalization;
using TMPro;
using UnityEngine;

public class UI_UpgradeCount : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _countText;

    private void OnEnable()
    {
        UpgradeManager.Instance.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        UpgradeManager.Instance.Changed -= Refresh;
    }

    private void Refresh()
    {
        _countText.text = UpgradeManager.Instance.PurchaseCount.ToString(CultureInfo.InvariantCulture);
    }
}
