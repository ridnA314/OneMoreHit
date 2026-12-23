using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 로그인 창이나 회원가입 창 하나. 빈칸처럼 화면에서 알 수 있는 것만 검사하고 제출을 알린다
public class UI_AuthForm : MonoBehaviour
{
    [SerializeField] private UI_AuthField _emailField;
    [SerializeField] private UI_AuthField _passwordField;

    // 회원가입 창에만 있다
    [SerializeField] private UI_AuthField _confirmField;
    [SerializeField] private Button _submitButton;
    [SerializeField] private Button _switchButton;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Color _noticeColor;
    [SerializeField] private Color _errorColor;
    [SerializeField] private SfxType _failSound;

    private UI_AuthField[] _fields;

    public string Email => _emailField.Text;
    public string Password => _passwordField.Text;

    public event Action Submitted;
    public event Action SwitchClicked;

    private void Awake()
    {
        _submitButton.onClick.AddListener(Submit);
        _switchButton.onClick.AddListener(() => SwitchClicked?.Invoke());

        _fields = _confirmField == null
            ? new[] { _emailField, _passwordField }
            : new[] { _emailField, _passwordField, _confirmField };
        foreach (UI_AuthField field in _fields)
        {
            field.Changed += ClearMessage;
            field.Submitted += Submit;
        }
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.tabKey.wasPressedThisFrame) return;

        FocusNextField();
    }

    public void Open(string email, string notice)
    {
        // 처음 켜질 때 Awake가 먼저 돌도록 활성화부터 한다
        gameObject.SetActive(true);
        foreach (UI_AuthField field in _fields)
        {
            field.ResetText(string.Empty);
        }

        _emailField.ResetText(email);
        SetInteractable(true);
        ShowMessage(notice, _noticeColor);
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    public void SetInteractable(bool isInteractable)
    {
        foreach (UI_AuthField field in _fields)
        {
            field.SetInteractable(isInteractable);
        }

        _submitButton.interactable = isInteractable;
        _switchButton.interactable = isInteractable;
    }

    public void ShowFail(AuthFailReason reason)
    {
        ShowError(AuthText.GetFailMessage(reason), GetField(reason));
    }

    private void Submit()
    {
        if (string.IsNullOrWhiteSpace(Email))
        {
            ShowError(AuthText.EmptyEmail, _emailField);
            return;
        }

        if (Password.Length == 0)
        {
            ShowError(AuthText.EmptyPassword, _passwordField);
            return;
        }

        if (_confirmField != null && _confirmField.Text != Password)
        {
            ShowError(AuthText.PasswordMismatch, _confirmField);
            return;
        }

        ClearMessage();
        Submitted?.Invoke();
    }

    // 특정 칸의 문제가 아니면 null
    private UI_AuthField GetField(AuthFailReason reason)
    {
        switch (reason)
        {
            case AuthFailReason.InvalidEmail:
            case AuthFailReason.EmailAlreadyExists:
                return _emailField;
            case AuthFailReason.InvalidPassword:
                return _passwordField;
            default:
                return null;
        }
    }

    private void ShowError(string message, UI_AuthField wrongField)
    {
        foreach (UI_AuthField field in _fields)
        {
            field.SetError(field == wrongField);
        }

        SfxManager.Play(_failSound);
        ShowMessage(message, _errorColor);
    }

    private void ClearMessage()
    {
        foreach (UI_AuthField field in _fields)
        {
            field.SetError(false);
        }

        ShowMessage(string.Empty, _noticeColor);
    }

    private void ShowMessage(string message, Color color)
    {
        _messageText.text = message;
        _messageText.color = color;
    }

    private void FocusNextField()
    {
        int focused = Array.FindIndex(_fields, field => field.IsFocused);
        _fields[(focused + 1) % _fields.Length].Focus();
    }
}
