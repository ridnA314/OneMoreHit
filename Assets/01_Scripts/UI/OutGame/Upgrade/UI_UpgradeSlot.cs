using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 강화 목록의 한 줄로, 강화 한 단계를 맡는다. 살 수 있으면 버튼이 반짝이고, 잠겨 있으면 해금 조건을 보여 준다
public class UI_UpgradeSlot : MonoBehaviour
{
    [SerializeField] private Image _icon;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _effectText;
    [SerializeField] private TextMeshProUGUI _costText;
    [SerializeField] private Button _buyButton;
    [SerializeField] private Sprite _affordableSprite;
    [SerializeField] private Sprite _unaffordableSprite;
    [SerializeField] private Color _affordableColor = Color.black;
    [SerializeField] private Color _unaffordableColor = Color.red;

    private const float PulseSpeed = 5f;
    private const float PulseScale = 0.04f;

    private int _maxLevel;

    public UpgradeType Type { get; private set; }
    public int Stage { get; private set; }
    public bool IsAffordable { get; private set; }

    public event Action<UI_UpgradeSlot> BuyClicked;

    private void Awake()
    {
        _buyButton.onClick.AddListener(() => BuyClicked?.Invoke(this));
    }

    private void Update()
    {
        float pulse = IsAffordable ? PulseScale * Mathf.Abs(Mathf.Sin(Time.unscaledTime * PulseSpeed)) : 0f;
        _buyButton.transform.localScale = Vector3.one * (1f + pulse);
    }

    public void Initialize(UpgradeType type, int stage, int maxLevel, Sprite icon)
    {
        Type = type;
        Stage = stage;
        _maxLevel = maxLevel;
        _nameText.text = $"{UpgradeText.GetTypeName(type)} {stage}단계";

        // 아이콘이 없으면 프리팹의 기본 아이콘을 그대로 쓴다
        if (icon != null) _icon.sprite = icon;
    }

    // 지금 살 수 있는 레벨의 비용과 전후 수치를 보여 준다
    public void ShowOpen(UpgradeSpec spec, float currentValue, long gold)
    {
        string current = UpgradeText.GetValue(spec.Effect, currentValue);
        string next = UpgradeText.GetValue(spec.Effect, currentValue + spec.Value);
        string cost = spec.Cost.ToString("N0", CultureInfo.InvariantCulture) + "G";
        Show(spec, $"{UpgradeText.GetDescription(spec)}  {current} → {next}", cost, gold >= spec.Cost);
    }

    public void ShowLocked(UpgradeSpec spec, string condition)
    {
        Show(spec, $"{UpgradeText.GetDescription(spec)} · {condition}", "잠김", false);
    }

    private void Show(UpgradeSpec spec, string effect, string button, bool isAffordable)
    {
        IsAffordable = isAffordable;
        _levelText.text = $"Lv.{spec.Level - 1} / {_maxLevel}";
        _effectText.text = effect;
        _costText.text = button;
        _costText.color = isAffordable ? _affordableColor : _unaffordableColor;

        // 살 수 없어도 누르면 리벳이 이유를 알려 주므로 버튼은 막지 않고 모양만 바꾼다
        _buyButton.image.sprite = isAffordable ? _affordableSprite : _unaffordableSprite;
        _buyButton.transition = isAffordable ? Selectable.Transition.SpriteSwap : Selectable.Transition.None;

        // SpriteSwap이 누르거나 가리킬 때 덮어씌운 그림은 None으로 바꿔도 남아 있어 직접 지운다
        if (!isAffordable) _buyButton.image.overrideSprite = null;
    }
}
