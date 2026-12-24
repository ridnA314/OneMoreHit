using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 배운 스킬을 모두 되돌리기 전에 확인하는 팝업. 떠 있는 동안 뒤쪽 입력은 어두운 배경이 막는다
public class UI_SkillResetConfirm : MonoBehaviour
{
    [SerializeField] private GameObject _content;
    [SerializeField] private TextMeshProUGUI _pointBeforeText;
    [SerializeField] private TextMeshProUGUI _pointAfterText;
    [SerializeField] private Button _cancelButton;
    [SerializeField] private Button _confirmButton;

    // 스킬을 되돌린 뒤에 알린다
    public event Action Confirmed;

    private void Awake()
    {
        _cancelButton.onClick.AddListener(Close);
        _confirmButton.onClick.AddListener(Confirm);
        Close();
    }

    private void Update()
    {
        if (!_content.activeSelf || Keyboard.current == null) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame) Close();
    }

    public void Open()
    {
        int point = CurrencyManager.Instance.SkillPoint;
        int refunded = point + SkillManager.Instance.GetSpentPoint();
        _pointBeforeText.text = point.ToString(CultureInfo.InvariantCulture);
        _pointAfterText.text = refunded.ToString(CultureInfo.InvariantCulture);
        _content.SetActive(true);
    }

    private void Close()
    {
        _content.SetActive(false);
    }

    private void Confirm()
    {
        Close();
        SkillManager.Instance.ResetAll();
        Confirmed?.Invoke();
    }
}
