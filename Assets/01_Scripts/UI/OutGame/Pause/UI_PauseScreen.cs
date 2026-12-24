using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// ESC를 누르면 게임을 멈추고 뜨는 일시 정지 화면. ESC를 다시 누르거나 계속하기를 누르면 이어서 한다.
// 강화나 도감을 닫은 ESC가 이 화면까지 열지 않도록 그 화면들보다 먼저 실행한다
[DefaultExecutionOrder(-10)]
public class UI_PauseScreen : MonoBehaviour
{
    [SerializeField] private GameObject _content;
    [SerializeField] private Button _resumeButton;
    [SerializeField] private Button _consentButton;
    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _quitButton;
    [SerializeField] private UI_PlayLogConsentScreen _consentScreen;
    [SerializeField] private UI_RestartConfirm _restartConfirm;

    private bool IsOpen => _content.activeSelf;

    private void Awake()
    {
        _resumeButton.onClick.AddListener(Close);
        _consentButton.onClick.AddListener(_consentScreen.Open);
        _restartButton.onClick.AddListener(_restartConfirm.Open);
        _quitButton.onClick.AddListener(GameQuitter.Quit);
        _content.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

        // 위에 뜬 화면부터 닫는다
        if (_consentScreen.IsOpen) _consentScreen.Cancel();
        else if (_restartConfirm.IsOpen) _restartConfirm.Cancel();
        else if (IsOpen) Close();
        else if (GameFlowManager.Instance.IsPlaying) Open();
    }

    private void Open()
    {
        GameFlowManager.Instance.Pause(stopTime: true);
        _consentButton.interactable = PlayLogManager.Instance != null && PlayLogManager.Instance.IsAvailable;
        _content.SetActive(true);
    }

    private void Close()
    {
        _content.SetActive(false);
        GameFlowManager.Instance.Resume();
    }
}
