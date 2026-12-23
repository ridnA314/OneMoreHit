using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 강화 화면. 왼쪽 목록에서 강화를 사고, 결과를 오른쪽의 리벳에게 전한다
public class UI_UpgradeScreen : MonoBehaviour
{
    [SerializeField] private GameObject _content;
    [SerializeField] private Button _closeButton;
    [SerializeField] private ScrollRect _scrollRect;
    [SerializeField] private UI_UpgradeSlot _slotPrefab;
    [SerializeField] private UpgradeSpriteTableSO _spriteTable;
    [SerializeField] private UI_Rivet _rivet;

    private readonly List<UI_UpgradeSlot> _slots = new List<UI_UpgradeSlot>();
    private IReadOnlyList<UpgradeSpec> _shownSpecs;

    private bool IsOpen => _content.activeSelf;

    private void Awake()
    {
        _closeButton.onClick.AddListener(Close);
        _content.SetActive(false);
    }

    private void OnEnable()
    {
        CurrencyManager.Instance.Changed += Refresh;
        UpgradeManager.Instance.Changed += Refresh;
    }

    private void OnDisable()
    {
        CurrencyManager.Instance.Changed -= Refresh;
        UpgradeManager.Instance.Changed -= Refresh;
    }

    private void Update()
    {
        if (!IsOpen || Keyboard.current == null) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame) Close();
    }

    // 강화 메뉴 버튼의 OnClick에 연결한다
    public void Open()
    {
        // 한 번 누른 메뉴 버튼은 선택된 채로 남아, 일시 정지한 동안에도 Enter로 눌릴 수 있다
        if (!GameFlowManager.Instance.IsPlaying) return;

        GameFlowManager.Instance.Pause();
        _content.SetActive(true);
        Refresh();
        _scrollRect.verticalNormalizedPosition = 1f;
        _rivet.Say(GetGreeting());
    }

    public void Close()
    {
        if (!IsOpen) return;

        _content.SetActive(false);
        GameFlowManager.Instance.Resume();
    }

    private void Refresh()
    {
        if (!IsOpen) return;

        // 서버 테이블로 바뀌면 목록을 새로 만든다
        if (_shownSpecs != UpgradeManager.Instance.Specs) BuildSlots();

        for (int i = _slots.Count - 1; i >= 0; i--)
        {
            UI_UpgradeSlot slot = _slots[i];
            if (UpgradeManager.Instance.IsStageCompleted(slot.Type, slot.Stage))
            {
                // 끝낸 단계는 목록에서 뺀다
                _slots.RemoveAt(i);
                Destroy(slot.gameObject);
                continue;
            }

            RefreshSlot(slot);
        }

        SortSlots();
    }

    private void RefreshSlot(UI_UpgradeSlot slot)
    {
        UpgradeManager.Instance.TryGetNext(slot.Type, out UpgradeSpec next);
        if (next.Stage != slot.Stage)
        {
            slot.ShowLocked(GetFirstSpec(slot.Type, slot.Stage), "이전 단계 완료 시 해금");
            return;
        }

        if (!UpgradeManager.Instance.IsConditionMet(next.UnlockCondition))
        {
            slot.ShowLocked(next, UpgradeText.GetCondition(next.UnlockCondition));
            return;
        }

        slot.ShowOpen(next, UpgradeManager.GetBonus(next.Effect, next.Grade), CurrencyManager.Instance.Gold);
    }

    // 지금 진행 중인 단계를 위에, 아직 차례가 아닌 단계를 아래에 둔다
    private void SortSlots()
    {
        List<UI_UpgradeSlot> sorted = _slots
            .OrderBy(slot => IsCurrentStage(slot) ? 0 : slot.Stage)
            .ThenBy(slot => slot.Type)
            .ToList();
        for (int i = 0; i < sorted.Count; i++)
        {
            sorted[i].transform.SetSiblingIndex(i);
        }
    }

    private void BuildSlots()
    {
        foreach (UI_UpgradeSlot slot in _slots)
        {
            Destroy(slot.gameObject);
        }

        _slots.Clear();
        _shownSpecs = UpgradeManager.Instance.Specs;
        foreach (var stage in _shownSpecs.GroupBy(spec => (spec.Type, spec.Stage)))
        {
            _spriteTable.TryGetSprite(stage.Key.Type, stage.Key.Stage, out Sprite icon);
            UI_UpgradeSlot slot = Instantiate(_slotPrefab, _scrollRect.content);
            slot.Initialize(stage.Key.Type, stage.Key.Stage, stage.Max(spec => spec.Level), icon);
            slot.BuyClicked += Buy;
            _slots.Add(slot);
        }
    }

    private void Buy(UI_UpgradeSlot slot)
    {
        if (!IsCurrentStage(slot))
        {
            _rivet.Say(RivetSituation.Locked);
            return;
        }

        switch (UpgradeManager.Instance.TryPurchase(slot.Type))
        {
            case UpgradeResult.Success:
                SfxManager.Play(SfxType.UpgradeSuccess);
                _rivet.Say(RivetSituation.Purchased);
                break;
            case UpgradeResult.StageCompleted:
                SfxManager.Play(SfxType.UpgradeSuccess);
                _rivet.Say(_slots.Count == 0 ? RivetSituation.AllCompleted : RivetSituation.Completed);
                break;
            case UpgradeResult.NotEnoughGold:
                _rivet.Say(RivetSituation.NotEnoughGold);
                break;
            case UpgradeResult.Locked:
                _rivet.Say(RivetSituation.Locked);
                break;
        }
    }

    private RivetSituation GetGreeting()
    {
        if (_slots.Count == 0) return RivetSituation.AllCompleted;

        return _slots.Any(slot => slot.IsAffordable) ? RivetSituation.GreetAffordable : RivetSituation.GreetPoor;
    }

    private UpgradeSpec GetFirstSpec(UpgradeType type, int stage)
    {
        return _shownSpecs.First(spec => spec.Type == type && spec.Stage == stage);
    }

    private static bool IsCurrentStage(UI_UpgradeSlot slot)
    {
        return UpgradeManager.Instance.TryGetNext(slot.Type, out UpgradeSpec next) && next.Stage == slot.Stage;
    }
}
