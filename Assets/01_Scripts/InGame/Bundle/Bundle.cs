using System;
using UnityEngine;

// 필드에 놓인 보따리 하나. 등급에 맞는 스프라이트를 보여 주고, 클릭하면 한 번만 열린다
[RequireComponent(typeof(Collider2D))]
public class Bundle : MonoBehaviour, IClickable
{
    [SerializeField] private SpriteRenderer _spriteRenderer;

    private bool _isOpened;

    public BundleGrade Grade { get; private set; }

    public event Action<Bundle> Opened;

    public void Initialize(BundleGrade grade, Sprite sprite)
    {
        Grade = grade;

        // 스프라이트가 없으면 프리팹의 기본 스프라이트를 그대로 쓴다
        if (sprite != null) _spriteRenderer.sprite = sprite;
    }

    public void Click()
    {
        Open();
    }

    public void Open()
    {
        // 열리는 동안의 클릭도 보따리가 받아 두어 공격으로 넘어가지 않게 한다
        if (_isOpened) return;

        _isOpened = true;
        Opened?.Invoke(this);
    }
}
