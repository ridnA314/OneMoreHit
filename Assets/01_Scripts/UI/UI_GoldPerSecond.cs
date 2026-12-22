using System;
using System.Globalization;
using TMPro;
using UnityEngine;

// 누적 획득 골드를 플레이 시간으로 나눈 초당 평균 골드를 보여 준다
public class UI_GoldPerSecond : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldPerSecText;

    // 골드가 그대로여도 시간이 흐르면 평균이 내려가므로 주기적으로 갱신한다
    [SerializeField] private float _refreshInterval = 0.25f;

    // 이 값부터는 단위를 붙여 줄여 쓴다
    private const double AbbreviateFrom = 1000;

    // 이 값부터는 소수 첫째 자리까지만 쓴다
    private const double OneDecimalFrom = 100;

    private static readonly string[] Units = { "K", "M", "B", "T" };

    private float _nextRefreshTime;

    private void Update()
    {
        if (Time.unscaledTime < _nextRefreshTime) return;

        _nextRefreshTime = Time.unscaledTime + _refreshInterval;
        Refresh();
    }

    private void Refresh()
    {
        if (CurrencyManager.Instance == null) return;
        if (!GameFlowManager.TryGetPlayTime(out float time)) return;

        double goldPerSecond = time > 0f ? CurrencyManager.Instance.AccumulatedGold / (double)time : 0;
        _goldPerSecText.text = Format(goldPerSecond);
    }

    private static string Format(double goldPerSecond)
    {
        if (goldPerSecond <= 0) return "0";
        if (goldPerSecond < OneDecimalFrom) return Truncate(goldPerSecond, 100).ToString("F2", CultureInfo.InvariantCulture);
        if (goldPerSecond < AbbreviateFrom) return Truncate(goldPerSecond, 10).ToString("F1", CultureInfo.InvariantCulture);

        double divisor = 1000;
        int unit = 0;
        while (unit < Units.Length - 1 && goldPerSecond / divisor >= 1000)
        {
            divisor *= 1000;
            unit++;
        }

        return Truncate(goldPerSecond / divisor, 10).ToString("F1", CultureInfo.InvariantCulture) + Units[unit];
    }

    // 실제보다 많아 보이지 않도록 나머지 자리는 버린다
    private static double Truncate(double value, double scale)
    {
        return Math.Floor(value * scale) / scale;
    }
}
