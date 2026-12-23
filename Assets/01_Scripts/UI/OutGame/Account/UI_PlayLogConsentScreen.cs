using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 플레이 기록을 제공할지 묻는 화면. 타이틀에서는 처음 로그인한 계정에 묻고, 일시 정지 화면에서는 답을 바꿀 때 연다
public class UI_PlayLogConsentScreen : MonoBehaviour
{
    [SerializeField] private GameObject _content;
    [SerializeField] private Button _agreeButton;
    [SerializeField] private Button _declineButton;

    // 지금의 답이나 실패를 알린다
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Color _noticeColor;
    [SerializeField] private Color _errorColor;
    [SerializeField] private SfxType _failSound;

    private const string AgreedNotice = "지금은 플레이 기록을 제공하고 있습니다.";
    private const string DeclinedNotice = "지금은 플레이 기록을 제공하지 않습니다.";

    private bool _isWaiting;

    public bool IsOpen => _content.activeSelf;

    // 답을 서버에 저장하고 닫힌 뒤에 부른다
    public event Action Answered;

    private void Awake()
    {
        _agreeButton.onClick.AddListener(() => Answer(true));
        _declineButton.onClick.AddListener(() => Answer(false));
        _content.SetActive(false);
    }

    public void Open()
    {
        SetWaiting(false);
        if (PlayLogManager.Instance.NeedsAnswer) ShowMessage(string.Empty, _noticeColor);
        else ShowMessage(PlayLogManager.Instance.IsAgreed ? AgreedNotice : DeclinedNotice, _noticeColor);

        _content.SetActive(true);
    }

    // 답하지 않고 닫는다. 서버의 응답을 기다리는 동안에는 닫지 않는다
    public void Cancel()
    {
        if (!_isWaiting) _content.SetActive(false);
    }

    private async void Answer(bool isAgreed)
    {
        SetWaiting(true);
        ShowMessage(string.Empty, _noticeColor);
        bool isSaved = await PlayLogManager.Instance.Answer(isAgreed);

        // 기다리는 사이 씬이 바뀌었으면 그만둔다
        if (this == null) return;

        SetWaiting(false);
        if (!isSaved)
        {
            SfxManager.Play(_failSound);
            ShowMessage(AuthText.GetFailMessage(AuthFailReason.ServiceUnavailable), _errorColor);
            return;
        }

        _content.SetActive(false);
        Answered?.Invoke();
    }

    private void SetWaiting(bool isWaiting)
    {
        _isWaiting = isWaiting;
        _agreeButton.interactable = !isWaiting;
        _declineButton.interactable = !isWaiting;
    }

    private void ShowMessage(string message, Color color)
    {
        _messageText.text = message;
        _messageText.color = color;
    }
}
