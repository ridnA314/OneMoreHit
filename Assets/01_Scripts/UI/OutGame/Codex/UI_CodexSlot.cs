using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 도감의 한 칸. 발견한 아이템은 아이콘과 이번 회차에 얻은 횟수를, 아직이면 물음표를 보여 준다
public class UI_CodexSlot : MonoBehaviour
{
    [Serializable]
    private struct GradeSprites
    {
        public BundleGrade Grade;
        public Sprite Normal;
        public Sprite Hover;
        public Sprite Click;
        public Sprite Selected;
    }

    [SerializeField] private Button _button;
    [SerializeField] private Image _icon;
    [SerializeField] private GameObject _countTag;
    [SerializeField] private TextMeshProUGUI _countText;
    [SerializeField] private GameObject _selection;
    [SerializeField] private GameObject _rewardMark;
    [SerializeField] private Sprite _undiscoveredFrame;
    [SerializeField] private Sprite _undiscoveredIcon;
    [SerializeField] private GradeSprites[] _gradeSprites;

    private Sprite _itemIcon;
    private GradeSprites _frames;

    public ItemData Item { get; private set; }

    public event Action<UI_CodexSlot> Clicked;

    private void Awake()
    {
        _button.onClick.AddListener(() => Clicked?.Invoke(this));
    }

    public void Initialize(ItemData item, Sprite icon)
    {
        Item = item;
        _itemIcon = icon;
        _frames = Array.Find(_gradeSprites, sprites => sprites.Grade == item.Grade);
    }

    public void ShowUndiscovered(bool isSelected)
    {
        _icon.sprite = _undiscoveredIcon;
        _countTag.SetActive(false);
        _rewardMark.SetActive(false);
        _selection.SetActive(isSelected);
        _button.image.sprite = _undiscoveredFrame;
        _button.spriteState = default;
    }

    public void ShowDiscovered(int count, bool hasReward, bool isSelected)
    {
        _icon.sprite = _itemIcon;
        _countTag.SetActive(true);
        _countText.text = "X" + count.ToString(CultureInfo.InvariantCulture);
        _rewardMark.SetActive(hasReward);
        _selection.SetActive(isSelected);
        _button.image.sprite = isSelected ? _frames.Selected : _frames.Normal;

        // 고른 칸은 포인터를 올려도 고른 모양을 유지한다
        _button.spriteState = isSelected
            ? default
            : new SpriteState { highlightedSprite = _frames.Hover, pressedSprite = _frames.Click };
    }
}
