using System;
using TMPro;
using UnityEngine;

// 보따리에서 나와 필드에 떠 있는 아이템 하나
public class Item : MonoBehaviour
{
    [Serializable]
    private struct GradeColor
    {
        public BundleGrade Grade;
        public Color Color;
    }

    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private TextMeshPro _nameText;
    [SerializeField] private GradeColor[] _nameColors;

    public ItemData Data { get; private set; }

    public void Initialize(ItemData data, Sprite sprite)
    {
        Data = data;

        // 스프라이트가 없으면 프리팹의 기본 스프라이트를 그대로 쓴다
        if (sprite != null) _spriteRenderer.sprite = sprite;

        _nameText.text = data.Name;
        foreach (GradeColor nameColor in _nameColors)
        {
            if (nameColor.Grade == data.Grade) _nameText.color = nameColor.Color;
        }
    }
}
