using TMPro;
using UnityEngine;

// 노드에 마우스를 올리면 옆에 뜨는 설명
public class UI_SkillTooltip : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _changeText;
    [SerializeField] private TextMeshProUGUI _footerText;

    // 노드와 띄울 거리
    [SerializeField] private float _gap = 12f;

    private readonly Vector3[] _corners = new Vector3[4];

    private void Awake()
    {
        Hide();
    }

    public void Show(RectTransform node, string skillName, string description, string change, string footer)
    {
        _nameText.text = skillName;
        _descriptionText.text = description;
        _changeText.text = change;
        _footerText.text = footer;
        gameObject.SetActive(true);
        Place(node);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    // 노드 위에 놓고, 화면 위로 넘치면 아래에 놓는다
    private void Place(RectTransform node)
    {
        RectTransform rectTransform = (RectTransform)transform;
        RectTransform parent = (RectTransform)rectTransform.parent;

        node.GetWorldCorners(_corners);
        Vector2 bottomLeft = parent.InverseTransformPoint(_corners[0]);
        Vector2 topRight = parent.InverseTransformPoint(_corners[2]);

        Vector2 half = rectTransform.rect.size / 2f;
        Rect area = parent.rect;
        float x = Mathf.Clamp((bottomLeft.x + topRight.x) / 2f, area.xMin + half.x, area.xMax - half.x);
        float y = topRight.y + _gap + half.y;
        if (y + half.y > area.yMax) y = bottomLeft.y - _gap - half.y;

        rectTransform.localPosition = new Vector2(x, y);
    }
}
