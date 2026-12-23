using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 아이템 도감 화면. 왼쪽 장에 아이템을 등급순으로 늘어놓고, 고른 아이템을 오른쪽 장에 자세히 보여 준다
public class UI_CodexScreen : MonoBehaviour
{
    [SerializeField] private GameObject _content;
    [SerializeField] private Button _closeButton;
    [SerializeField] private TextMeshProUGUI _discoveredText;
    [SerializeField] private Transform _slotRoot;
    [SerializeField] private UI_CodexSlot _slotPrefab;
    [SerializeField] private ItemSpriteTableSO _slotIconTable;
    [SerializeField] private UI_CodexDetail _detail;

    private readonly List<UI_CodexSlot> _slots = new List<UI_CodexSlot>();
    private UI_CodexSlot _selected;

    private bool IsOpen => _content.activeSelf;

    private void Awake()
    {
        _closeButton.onClick.AddListener(Close);
        _content.SetActive(false);
    }

    private void OnEnable()
    {
        CodexManager.Instance.Changed += Refresh;
    }

    private void OnDisable()
    {
        CodexManager.Instance.Changed -= Refresh;
    }

    private void Update()
    {
        if (!IsOpen || Keyboard.current == null) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame) Close();
    }

    // 도감 메뉴 버튼의 OnClick에 연결한다
    public void Open()
    {
        // 한 번 누른 메뉴 버튼은 선택된 채로 남아, 일시 정지한 동안에도 Enter로 눌릴 수 있다
        if (!GameFlowManager.Instance.IsPlaying) return;

        GameFlowManager.Instance.Pause();
        _content.SetActive(true);
        if (_slots.Count == 0) BuildSlots();
        Refresh();
    }

    public void Close()
    {
        if (!IsOpen) return;

        _content.SetActive(false);
        GameFlowManager.Instance.Resume();
    }

    private void BuildSlots()
    {
        foreach (ItemData item in CodexManager.Instance.Items)
        {
            _slotIconTable.TryGetSprite(item.Id, out Sprite icon);
            UI_CodexSlot slot = Instantiate(_slotPrefab, _slotRoot);
            slot.Initialize(item, icon);
            slot.Clicked += Select;
            _slots.Add(slot);
        }

        _selected = _slots[0];
    }

    private void Select(UI_CodexSlot slot)
    {
        _selected = slot;
        Refresh();
    }

    private void Refresh()
    {
        if (!IsOpen) return;

        foreach (UI_CodexSlot slot in _slots)
        {
            RefreshSlot(slot);
        }

        int discoveredCount = _slots.Count(slot => CodexManager.Instance.IsDiscovered(slot.Item.Id));
        _discoveredText.text = $"{discoveredCount} / {_slots.Count}";
        _detail.Show(_selected.Item);
    }

    private void RefreshSlot(UI_CodexSlot slot)
    {
        string itemId = slot.Item.Id;
        bool isSelected = slot == _selected;
        if (!CodexManager.Instance.IsDiscovered(itemId))
        {
            slot.ShowUndiscovered(isSelected);
            return;
        }

        bool hasReward = CodexManager.Instance.GetReadySkillPoint(itemId) > 0;
        slot.ShowDiscovered(CodexManager.Instance.GetCount(itemId), hasReward, isSelected);
    }
}
