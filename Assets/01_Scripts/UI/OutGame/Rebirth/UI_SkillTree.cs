using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

// 배치 데이터로 노드와 연결선을 만들고, 스킬이나 포인트가 바뀌면 다시 그린다. 결과는 오른쪽의 여신에게 전한다
public class UI_SkillTree : MonoBehaviour
{
    [SerializeField] private UI_SkillTreeViewport _viewport;
    [SerializeField] private RectTransform _content;

    // 선이 노드 뒤에 그려지도록 부모를 나눈다
    [SerializeField] private RectTransform _linkRoot;
    [SerializeField] private RectTransform _nodeRoot;
    [SerializeField] private UI_SkillNode _nodePrefab;
    [SerializeField] private UI_SkillLink _linkPrefab;
    [SerializeField] private UI_SkillTooltip _tooltip;
    [SerializeField] private UI_SkillConfirm _confirm;
    [SerializeField] private Button _resetButton;
    [SerializeField] private UI_SkillResetConfirm _resetConfirm;
    [SerializeField] private UI_Goddess _goddess;

    // 가장자리 노드의 중심에서 트리 끝까지의 여백
    [SerializeField] private Vector2 _padding = new Vector2(100f, 120f);

    private readonly Dictionary<UI_SkillNode, SkillType> _types = new Dictionary<UI_SkillNode, SkillType>();
    private readonly Dictionary<SkillType, UI_SkillLink> _links = new Dictionary<SkillType, UI_SkillLink>();
    private UI_SkillNode _star;
    private UI_SkillNode _hovered;

    private void Awake()
    {
        _resetButton.onClick.AddListener(_resetConfirm.Open);
        _confirm.Learned += OnLearned;
        _resetConfirm.Confirmed += OnReset;
    }

    private void Start()
    {
        Build(SkillManager.Instance.Layout);
        SkillManager.Instance.Changed += Refresh;
        _viewport.Moved += HideTooltip;
        Refresh();
        _viewport.Fit();
        _goddess.Say(GetGreeting());
    }

    private void OnDestroy()
    {
        if (SkillManager.Instance != null) SkillManager.Instance.Changed -= Refresh;
    }

    private void Build(SkillTreeLayoutSO layout)
    {
        Rect bounds = GetBounds(layout);
        _content.sizeDelta = bounds.size + _padding * 2f;

        // 배치는 환생의 별이 원점이므로 트리의 가운데가 원점이 되게 옮긴다
        Vector2 origin = -bounds.center;
        _star = CreateNode(origin, layout.StarIcon, true);
        foreach (SkillTreeLayoutSO.Node node in layout.Nodes)
        {
            // 서버가 아직 수치를 보내지 않는 스킬은 살 수 없으므로 보여 주지 않는다
            if (SkillManager.Instance.GetMaxLevel(node.Type) == 0) continue;

            Vector2 position = origin + node.Position;
            Vector2 parentPosition = origin;
            if (node.HasParent && layout.TryGetNode(node.Parent, out SkillTreeLayoutSO.Node parent))
            {
                parentPosition += parent.Position;
            }

            UI_SkillLink link = Instantiate(_linkPrefab, _linkRoot);
            link.Connect(parentPosition, position);
            _links[node.Type] = link;

            UI_SkillNode view = CreateNode(position, layout.GetIcon(node), node.IsKeystone);
            view.Clicked += OpenConfirm;
            _types[view] = node.Type;
        }
    }

    private UI_SkillNode CreateNode(Vector2 position, Sprite icon, bool isKeystone)
    {
        UI_SkillNode node = Instantiate(_nodePrefab, _nodeRoot);
        node.RectTransform.anchoredPosition = position;
        node.Initialize(icon, isKeystone);
        node.Entered += ShowTooltip;
        node.Exited += OnExited;
        return node;
    }

    private void Refresh()
    {
        SkillManager skills = SkillManager.Instance;
        _star.Show(SkillState.Max, string.Empty);
        foreach (KeyValuePair<UI_SkillNode, SkillType> pair in _types)
        {
            SkillState state = skills.GetState(pair.Value);
            pair.Key.Show(state, $"{skills.GetLevel(pair.Value)} / {skills.GetMaxLevel(pair.Value)}");
            _links[pair.Value].Show(state);
        }

        // 배운 스킬이 없으면 돌려받을 포인트도 없다
        _resetButton.interactable = skills.GetSpentPoint() > 0;

        if (_hovered != null) ShowTooltip(_hovered);
    }

    private void OpenConfirm(UI_SkillNode node)
    {
        SkillType type = _types[node];
        if (SkillManager.Instance.GetState(type) == SkillState.Locked)
        {
            _goddess.Say(GoddessSituation.Locked);
            return;
        }

        if (!SkillManager.Instance.TryGetNext(type, out SkillSpec next)) return;

        HideTooltip();
        _confirm.Open(type, next, node);
        if (!IsAffordable(type)) _goddess.Say(GoddessSituation.NotEnoughPoint);
    }

    private void OnLearned(SkillType type)
    {
        _goddess.Say(GetPraise(type));
    }

    private void OnReset()
    {
        _goddess.Say(GoddessSituation.Reset);
    }

    private GoddessSituation GetGreeting()
    {
        if (IsAllCompleted()) return GoddessSituation.AllCompleted;

        return _types.Values.Any(IsAffordable) ? GoddessSituation.GreetAffordable : GoddessSituation.GreetPoor;
    }

    private GoddessSituation GetPraise(SkillType type)
    {
        if (IsAllCompleted()) return GoddessSituation.AllCompleted;
        if (SkillManager.Instance.GetState(type) == SkillState.Max) return GoddessSituation.Completed;

        return SkillManager.Instance.GetLevel(type) == 1 ? GoddessSituation.Learned : GoddessSituation.Upgraded;
    }

    private bool IsAllCompleted()
    {
        return _types.Values.All(type => SkillManager.Instance.GetState(type) == SkillState.Max);
    }

    private static bool IsAffordable(SkillType type)
    {
        return SkillManager.Instance.GetState(type) != SkillState.Locked
            && SkillManager.Instance.TryGetNext(type, out SkillSpec next)
            && CurrencyManager.Instance.SkillPoint >= next.Cost;
    }

    private void ShowTooltip(UI_SkillNode node)
    {
        _hovered = node;
        if (!_types.TryGetValue(node, out SkillType type))
        {
            _tooltip.Show(node.RectTransform, SkillText.StarName, SkillText.StarDescription, string.Empty, string.Empty);
            return;
        }

        bool hasNext = SkillManager.Instance.TryGetNext(type, out SkillSpec next);
        string change = SkillText.GetChange(type, SkillManager.GetValue(type), hasNext, next.Value);
        _tooltip.Show(node.RectTransform, SkillText.GetName(type), SkillText.GetDescription(type), change,
            GetFooter(type, next));
    }

    private void OnExited(UI_SkillNode node)
    {
        if (_hovered == node) HideTooltip();
    }

    private void HideTooltip()
    {
        _hovered = null;
        _tooltip.Hide();
    }

    private static string GetFooter(SkillType type, SkillSpec next)
    {
        switch (SkillManager.Instance.GetState(type))
        {
            case SkillState.Locked:
                SkillManager.Instance.Layout.TryGetNode(type, out SkillTreeLayoutSO.Node node);
                return SkillText.GetCondition(node.Parent);
            case SkillState.Max:
                return SkillText.MaxLevel;
            default:
                return SkillText.GetCost(next.Cost);
        }
    }

    // 환생의 별까지 담은 노드 중심들의 범위
    private static Rect GetBounds(SkillTreeLayoutSO layout)
    {
        Vector2 min = Vector2.zero;
        Vector2 max = Vector2.zero;
        foreach (SkillTreeLayoutSO.Node node in layout.Nodes)
        {
            min = Vector2.Min(min, node.Position);
            max = Vector2.Max(max, node.Position);
        }

        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }
}
