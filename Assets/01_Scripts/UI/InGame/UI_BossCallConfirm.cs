using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 마왕을 부르기 전에 확인하는 팝업. 떠 있는 동안 파밍 시간이 흐르지 않는다
public class UI_BossCallConfirm : MonoBehaviour
{
    [SerializeField] private GameObject _content;
    [SerializeField] private Button _cancelButton;
    [SerializeField] private Button _confirmButton;

    // 팝업을 닫고 게임을 이어 간 뒤에 알린다
    public event Action Confirmed;

    private void Awake()
    {
        _cancelButton.onClick.AddListener(Close);
        _confirmButton.onClick.AddListener(Confirm);
        _content.SetActive(false);
    }

    private void Update()
    {
        if (!_content.activeSelf || Keyboard.current == null) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame) Close();
    }

    public void Open()
    {
        if (!GameFlowManager.Instance.IsPlaying) return;

        GameFlowManager.Instance.Pause();
        _content.SetActive(true);
    }

    private void Close()
    {
        _content.SetActive(false);
        GameFlowManager.Instance.Resume();
    }

    private void Confirm()
    {
        Close();
        Confirmed?.Invoke();
    }
}
