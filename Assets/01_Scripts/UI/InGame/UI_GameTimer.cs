using System;
using TMPro;
using UnityEngine;

public class UI_GameTimer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _timerText;

    private void Update()
    {
        Refresh();
    }

    private void Refresh()
    {
        if (!GameFlowManager.TryGetPlayTime(out double playTime)) return;

        TimeSpan timeSpan = TimeSpan.FromSeconds(playTime);
        _timerText.text = timeSpan.TotalHours < 1
            ? timeSpan.ToString(@"mm\:ss")
            : $"{(int)timeSpan.TotalHours}:{timeSpan:mm\\:ss}";
    }
}