using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 스킬을 배우거나 강화하기 전에 확인하는 팝업. 떠 있는 동안 뒤쪽 입력은 어두운 배경이 막는다
public class UI_SkillConfirm : MonoBehaviour
{
    [Serializable]
    private struct Mode
    {
        public Sprite Panel;
        public Sprite ButtonNormal;
        public Sprite ButtonHover;
        public Sprite ButtonClick;
        public Sprite ButtonDisable;
    }

    [SerializeField] private GameObject _content;
    [SerializeField] private Image _panel;
    [SerializeField] private Mode _learnMode;
    [SerializeField] private Mode _upgradeMode;

    [SerializeField] private Image _nodeFrame;
    [SerializeField] private Image _nodeIcon;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _currentLevelText;
    [SerializeField] private TextMeshProUGUI _nextLevelText;
    [SerializeField] private TextMeshProUGUI _pointBeforeText;
    [SerializeField] private TextMeshProUGUI _pointAfterText;
    [SerializeField] private TextMeshProUGUI _costText;
    [SerializeField] private Button _cancelButton;
    [SerializeField] private Button _confirmButton;

    private SkillType _type;

    // 스킬을 배우거나 레벨을 올린 뒤에 알린다
    public event Action<SkillType> Learned;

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

    public void Open(SkillType type, SkillSpec next, UI_SkillNode node)
    {
        _type = type;
        int level = SkillManager.Instance.GetLevel(type);
        SetMode(level == 0 ? _learnMode : _upgradeMode);

        node.CopyTo(_nodeFrame, _nodeIcon);
        _nameText.text = SkillText.GetName(type);
        _currentLevelText.text = SkillText.GetLevel(level);
        _nextLevelText.text = SkillText.GetLevel(next.Level);

        int point = CurrencyManager.Instance.SkillPoint;
        bool isAffordable = point >= next.Cost;
        _pointBeforeText.text = point.ToString(CultureInfo.InvariantCulture);
        _pointAfterText.text = isAffordable ? (point - next.Cost).ToString(CultureInfo.InvariantCulture) : "-";
        _costText.text = "-" + next.Cost.ToString(CultureInfo.InvariantCulture);
        _confirmButton.interactable = isAffordable;

        _content.SetActive(true);
    }

    private void Close()
    {
        _content.SetActive(false);
    }

    private void Confirm()
    {
        Close();
        if (SkillManager.Instance.TryLearn(_type)) Learned?.Invoke(_type);
    }

    private void SetMode(Mode mode)
    {
        _panel.sprite = mode.Panel;
        _confirmButton.image.sprite = mode.ButtonNormal;
        _confirmButton.spriteState = new SpriteState
        {
            highlightedSprite = mode.ButtonHover,
            pressedSprite = mode.ButtonClick,
            selectedSprite = mode.ButtonNormal,
            disabledSprite = mode.ButtonDisable,
        };
    }
}
