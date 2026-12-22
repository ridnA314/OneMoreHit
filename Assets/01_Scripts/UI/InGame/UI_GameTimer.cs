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
        if (!GameFlowManager.TryGetPlayTime(out float playTime)) return;

        TimeSpan timeSpan = TimeSpan.FromSeconds(playTime);
        _timerText.text = timeSpan.ToString(@"mm\:ss");
    }
}