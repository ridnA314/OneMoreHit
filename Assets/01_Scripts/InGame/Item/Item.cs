using System;
using TMPro;
using UnityEngine;

// 보따리에서 나와 필드에 떠 있는 아이템 하나. 클릭하면 한 번만 팔린다. ItemSpawner가 돌려쓴다
[RequireComponent(typeof(Collider2D))]
public class Item : MonoBehaviour, IClickable, IPoolable<Item>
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

    private Sprite _defaultSprite;
    private Color _defaultNameColor;
    private bool _isSold;

    public ItemData Data { get; private set; }

    // 신성 보따리에서 나왔는지
    public bool IsHoly { get; private set; }

    // 돌려쓸 때마다 늘어난다. 잠시 뒤에 팔려는 쪽이 그사이 다른 아이템으로 바뀌었는지 가린다
    public int UseCount { get; private set; }

    // 새 아이템이 되었을 때. 연출이 지난번 상태를 지운다
    public event Action Initialized;
    public event Action<Item> Sold;
    public event Action<Item> Finished;

    private void Awake()
    {
        _defaultSprite = _spriteRenderer.sprite;
        _defaultNameColor = _nameText.color;
    }

    public void Initialize(ItemData data, Sprite sprite, bool isHoly)
    {
        Data = data;
        IsHoly = isHoly;
        UseCount++;
        _isSold = false;

        // 스프라이트가 없으면 프리팹의 기본 스프라이트를 그대로 쓴다
        _spriteRenderer.sprite = sprite != null ? sprite : _defaultSprite;

        _nameText.text = data.Name;
        _nameText.color = _defaultNameColor;
        foreach (GradeColor nameColor in _nameColors)
        {
            if (nameColor.Grade == data.Grade) _nameText.color = nameColor.Color;
        }

        Initialized?.Invoke();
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

    // 팔리는 연출이 끝나면 부른다
    public void Finish()
    {
        // 다시 쓸 때 지난번에 구독한 쪽까지 불려 골드를 두 번 주지 않게 한다
        Sold = null;
        Finished?.Invoke(this);
    }
}
