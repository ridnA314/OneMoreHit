using System.Globalization;
using TMPro;
using UnityEngine;

public class UI_Gold : MonoBehaviour
{
    [SerializeField] private CurrencyManager _wallet;
    [SerializeField] private TextMeshProUGUI _goldText;

    // 이 값부터는 단위를 붙여 줄여 쓴다
    private const long AbbreviateFrom = 10000;

    private static readonly string[] Units = { "K", "M", "B", "T" };

    private void OnEnable()
    {
        _wallet.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        _wallet.Changed -= Refresh;
    }

    private void Refresh()
    {
        _goldText.text = Format(_wallet.Gold);
    }

    private static string Format(long gold)
    {
        if (gold < AbbreviateFrom) return gold.ToString(CultureInfo.InvariantCulture);

        // 가진 것보다 많아 보이지 않도록 소수 첫째 자리 아래는 버린다
        long divisor = 1000;
        int unit = 0;
        while (unit < Units.Length - 1 && gold / divisor >= 1000)
        {
            divisor *= 1000;
            unit++;
        }

        long tenths = gold / (divisor / 10);
        return $"{tenths / 10}.{tenths % 10}{Units[unit]}";
    }
}
