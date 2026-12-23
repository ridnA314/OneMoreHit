using UnityEngine;
using UnityEngine.UI;

// 두 노드를 잇는 선. 뒤쪽 노드의 상태 색을 따르고, 가운데에 마름모를 얹는다
public class UI_SkillLink : MonoBehaviour
{
    [SerializeField] private Image _line;
    [SerializeField] private RectTransform _lineTransform;
    [SerializeField] private Image _joint;

    // SkillState의 순서대로 넣는다
    [SerializeField] private Sprite[] _lineSprites;
    [SerializeField] private Sprite[] _jointSprites;

    public void Connect(Vector2 from, Vector2 to)
    {
        Vector2 offset = to - from;
        ((RectTransform)transform).anchoredPosition = (from + to) / 2f;
        _lineTransform.sizeDelta = new Vector2(offset.magnitude, _lineTransform.sizeDelta.y);
        _lineTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg);
    }

    public void Show(SkillState state)
    {
        _line.sprite = _lineSprites[(int)state];
        _joint.sprite = _jointSprites[(int)state];
    }
}
