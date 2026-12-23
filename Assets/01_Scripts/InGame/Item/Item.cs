using System;
using TMPro;
using UnityEngine;

// 보따리에서 나와 필드에 떠 있는 아이템 하나. 클릭하면 한 번만 팔린다
[RequireComponent(typeof(Collider2D))]
public class Item : MonoBehaviour, IClickable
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

    private bool _isSold;

    public ItemData Data { get; private set; }

    // 신성 보따리에서 나왔는지
    public bool IsHoly { get; private set; }

    public event Action<Item> Sold;

    public void Initialize(ItemData data, Sprite sprite, bool isHoly)
    {
        Data = data;
        IsHoly = isHoly;

        // 스프라이트가 없으면 프리팹의 기본 스프라이트를 그대로 쓴다
        if (sprite != null) _spriteRenderer.sprite = sprite;

        _nameText.text = data.Name;
        foreach (GradeColor nameColor in _nameColors)
        {
            if (nameColor.Grade == data.Grade) _nameText.color = nameColor.Color;
        }
    }

    public void Click()
    {
        Sell();
    }

    public void Sell()
    {
        // 사라지는 동안의 클릭도 아이템이 받아 두어 공격으로 넘어가지 않게 한다
        if (_isSold) return;

        _isSold = true;
        Sold?.Invoke(this);
    }
}
