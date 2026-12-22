using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 이메일이나 비밀번호 입력칸. 틀린 칸은 테두리로 알리고, 비밀번호 칸은 눈 버튼으로 글자를 보이거나 가린다
public class UI_AuthField : MonoBehaviour
{
    [SerializeField] private TMP_InputField _input;
    [SerializeField] private Image _frame;
    [SerializeField] private Sprite _normalSprite;
    [SerializeField] private Sprite _focusSprite;
    [SerializeField] private Sprite _errorSprite;

    [Header("비밀번호 칸에만 연결한다")]
    [SerializeField] private Button _showButton;
    [SerializeField] private Button _hideButton;

    public string Text => _input.text;
    public bool IsFocused => _input.isFocused;

    public event Action Changed;
    public event Action Submitted;

    private void Awake()
    {
        _input.onValueChanged.AddListener(_ => Changed?.Invoke());
        _input.onSubmit.AddListener(_ => Submitted?.Invoke());

        if (_showButton == null) return;

        _showButton.onClick.AddListener(() => SetPasswordVisible(true));
        _hideButton.onClick.AddListener(() => SetPasswordVisible(false));
    }

    public void ResetText(string text)
    {
        _input.SetTextWithoutNotify(text);
        SetError(false);
        if (_showButton != null) SetPasswordVisible(false);
    }

    public void SetError(bool hasError)
    {
        // 선택된 칸은 버튼 상태의 스프라이트가 덮으므로 함께 바꾼다
        _frame.sprite = hasError ? _errorSprite : _normalSprite;
        SpriteState state = _input.spriteState;
        state.selectedSprite = hasError ? _errorSprite : _focusSprite;
        _input.spriteState = state;
    }

    public void SetInteractable(bool isInteractable)
    {
        _input.interactable = isInteractable;
        if (_showButton == null) return;

        _showButton.interactable = isInteractable;
        _hideButton.interactable = isInteractable;
    }

    public void Focus()
    {
        _input.ActivateInputField();
    }

    private void SetPasswordVisible(bool isVisible)
    {
        _input.contentType = isVisible ? TMP_InputField.ContentType.Standard : TMP_InputField.ContentType.Password;
        _input.ForceLabelUpdate();
        _showButton.gameObject.SetActive(!isVisible);
        _hideButton.gameObject.SetActive(isVisible);
    }
}
