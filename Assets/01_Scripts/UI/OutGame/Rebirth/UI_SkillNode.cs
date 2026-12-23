using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 스킬 트리의 노드 하나. 상태에 맞는 테두리와 현재 레벨을 보여 주고, 누르거나 올려놓으면 알린다
public class UI_SkillNode : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Serializable]
    private struct Frame
    {
        public Sprite Normal;
        public Sprite Hover;
        public Sprite Click;
    }

    [SerializeField] private Image _frame;
    [SerializeField] private Image _icon;
    [SerializeField] private Button _button;
    [SerializeField] private TextMeshProUGUI _levelText;

    // SkillState의 순서대로 넣는다
    [SerializeField] private Frame[] _basicFrames;
    [SerializeField] private Frame[] _keystoneFrames;
    [SerializeField] private Color _lockedIconColor = new Color(0.55f, 0.55f, 0.6f);

    private bool _isKeystone;

    public RectTransform RectTransform => (RectTransform)transform;

    public event Action<UI_SkillNode> Clicked;
    public event Action<UI_SkillNode> Entered;
    public event Action<UI_SkillNode> Exited;

    private void Awake()
    {
        _button.onClick.AddListener(() => Clicked?.Invoke(this));
    }

    public void Initialize(Sprite icon, bool isKeystone)
    {
        _icon.sprite = icon;
        _isKeystone = isKeystone;
    }

    public void Show(SkillState state, string level)
    {
        Frame frame = (_isKeystone ? _keystoneFrames : _basicFrames)[(int)state];
        _frame.sprite = frame.Normal;
        _button.spriteState = new SpriteState
        {
            highlightedSprite = frame.Hover,
            pressedSprite = frame.Click,
            selectedSprite = frame.Normal,
        };
        _icon.color = state == SkillState.Locked ? _lockedIconColor : Color.white;
        _levelText.text = level;
    }

    // 확인 팝업이 같은 모양을 그릴 때 쓴다
    public void CopyTo(Image frame, Image icon)
    {
        frame.sprite = _frame.sprite;
        icon.sprite = _icon.sprite;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Entered?.Invoke(this);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Exited?.Invoke(this);
    }
}
