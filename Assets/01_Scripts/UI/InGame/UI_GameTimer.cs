using System;
using TMPro;
using UnityEngine;

// 파밍하는 동안에는 이번 회차에 흐른 시간을, 마왕전에서는 남은 시간을 보여 준다
public class UI_GameTimer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _timerText;
    [SerializeField] private DangerMeter _dangerMeter;

    // 파밍 제한 시간에 이르렀을 때의 글자색
    [SerializeField] private Color _dangerColor = new Color(0.94f, 0.27f, 0.47f);

    private Color _normalColor;

    private void Awake()
    {
        _normalColor = _timerText.color;
    }

    private void Update()
    {
        Refresh();
    }

    private void Refresh()
    {
        GameFlowManager gameFlow = GameFlowManager.Instance;
        if (gameFlow == null) return;

        if (gameFlow.IsBossBattle)
        {
            // 0초로 보이는 순간 시간이 다하도록 올림한다
            _timerText.text = Format(Math.Ceiling(gameFlow.BossTimeLeft));
            _timerText.color = _normalColor;
            return;
        }

        _timerText.text = Format(gameFlow.FarmingTimer);
        _timerText.color = Color.Lerp(_normalColor, _dangerColor, _dangerMeter.ImminentProgress);
    }

    private static string Format(double seconds)
    {
        TimeSpan timeSpan = TimeSpan.FromSeconds(seconds);
        return timeSpan.TotalHours < 1
            ? timeSpan.ToString(@"mm\:ss")
            : $"{(int)timeSpan.TotalHours}:{timeSpan:mm\\:ss}";
    }
}
