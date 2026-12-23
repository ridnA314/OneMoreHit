using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 도감의 오른쪽 장. 고른 아이템의 설명과 획득 보상을 보여 주고, 버튼을 누르면 받을 수 있는 보상을 모두 받는다
public class UI_CodexDetail : MonoBehaviour
{
    [Serializable]
    private struct GradeSprites
    {
        public BundleGrade Grade;
        public Sprite Frame;
        public Sprite Label;
    }

    [Header("Item")]
    [SerializeField] private Image _frame;
    [SerializeField] private Image _icon;
    [SerializeField] private Image _gradeLabel;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private ItemSpriteTableSO _iconTable;
    [SerializeField] private Sprite _undiscoveredFrame;
    [SerializeField] private Sprite _undiscoveredIcon;
    [SerializeField] private Sprite _undiscoveredLabel;
    [SerializeField] private GradeSprites[] _gradeSprites;

    [Header("Reward")]
    [SerializeField] private Transform _rewardRoot;
    [SerializeField] private UI_CodexReward _rewardPrefab;
    [SerializeField] private Button _claimButton;
    [SerializeField] private TextMeshProUGUI _claimPointText;
    [SerializeField] private TextMeshProUGUI _nextRewardText;
    [SerializeField] private Sprite _readyButton;
    [SerializeField] private Sprite _waitingButton;
    [SerializeField] private Sprite _undiscoveredButton;
    [SerializeField] private Sprite _claimedButton;

    private const string UndiscoveredName = "미발견 아이템";
    private const string UndiscoveredDescription = "아직 발견하지 못한 아이템입니다.\n보따리를 열어 찾아보세요.";

    private readonly List<UI_CodexReward> _rewards = new List<UI_CodexReward>();
    private ItemData _item;

    private void Awake()
    {
        _claimButton.onClick.AddListener(() => CodexManager.Instance.TryClaim(_item.Id));
    }

    public void Show(ItemData item)
    {
        _item = item;
        bool isDiscovered = CodexManager.Instance.IsDiscovered(item.Id);
        if (isDiscovered) ShowDiscovered();
        else ShowUndiscovered();

        ShowRewards();
        ShowClaimButton(isDiscovered);
    }

    private void ShowDiscovered()
    {
        GradeSprites sprites = Array.Find(_gradeSprites, candidate => candidate.Grade == _item.Grade);
        _iconTable.TryGetSprite(_item.Id, out Sprite icon);
        _frame.sprite = sprites.Frame;
        _icon.sprite = icon;
        _gradeLabel.sprite = sprites.Label;
        _nameText.text = _item.Name;
        _descriptionText.text = _item.Description;
    }

    private void ShowUndiscovered()
    {
        _frame.sprite = _undiscoveredFrame;
        _icon.sprite = _undiscoveredIcon;
        _gradeLabel.sprite = _undiscoveredLabel;
        _nameText.text = UndiscoveredName;
        _descriptionText.text = UndiscoveredDescription;
    }

    private void ShowRewards()
    {
        IReadOnlyList<CodexReward> rewards = CodexManager.Instance.Rewards;
        while (_rewards.Count < rewards.Count)
        {
            _rewards.Add(Instantiate(_rewardPrefab, _rewardRoot));
        }

        for (int i = 0; i < rewards.Count; i++)
        {
            _rewards[i].Show(rewards[i], CodexManager.Instance.GetRewardState(_item.Id, rewards[i]));
        }
    }

    private void ShowClaimButton(bool isDiscovered)
    {
        int skillPoint = CodexManager.Instance.GetReadySkillPoint(_item.Id);
        _claimButton.interactable = skillPoint > 0;
        _claimPointText.text = skillPoint > 0 ? $"+{skillPoint}" : string.Empty;
        _nextRewardText.text = string.Empty;

        if (skillPoint > 0)
        {
            _claimButton.image.sprite = _readyButton;
            return;
        }

        if (!isDiscovered)
        {
            _claimButton.image.sprite = _undiscoveredButton;
            return;
        }

        List<CodexReward> locked = CodexManager.Instance.Rewards
            .Where(reward => CodexManager.Instance.GetRewardState(_item.Id, reward) == CodexRewardState.Locked)
            .ToList();
        if (locked.Count == 0)
        {
            _claimButton.image.sprite = _claimedButton;
            return;
        }

        _claimButton.image.sprite = _waitingButton;
        _nextRewardText.text = $"다음 보상 {CodexManager.Instance.GetCount(_item.Id)} / {locked[0].RequiredCount}";
    }
}
