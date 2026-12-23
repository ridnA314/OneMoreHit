using System.Globalization;
using TMPro;
using UnityEngine;

public class UI_SkillPoint : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _skillPointText;

    private void OnEnable()
    {
        CurrencyManager.Instance.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        CurrencyManager.Instance.Changed -= Refresh;
    }

    private void Refresh()
    {
        _skillPointText.text = CurrencyManager.Instance.SkillPoint.ToString(CultureInfo.InvariantCulture);
    }
}
