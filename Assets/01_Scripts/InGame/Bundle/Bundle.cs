using System;
using UnityEngine;

// 필드에 놓인 보따리 하나. 등급에 맞는 스프라이트를 보여 주고, 클릭하면 한 번만 열린다. BundleSpawner가 돌려쓴다
[RequireComponent(typeof(Collider2D))]
public class Bundle : MonoBehaviour, IClickable, IPoolable<Bundle>
{
    [SerializeField] private SpriteRenderer _spriteRenderer;

    private Sprite _defaultSprite;
    private bool _isOpened;

    public BundleGrade Grade { get; private set; }

    // 열면 보따리가 하나 더 나온다
    public bool IsGlitch { get; private set; }

    // 나오는 아이템의 판매가가 오른다
    public bool IsHoly { get; private set; }

    // 돌려쓸 때마다 늘어난다. 잠시 뒤에 열려는 쪽이 그사이 다른 보따리로 바뀌었는지 가린다
    public int UseCount { get; private set; }

    // 새 보따리가 되었을 때. 연출이 지난번 상태를 지우고 다시 시작한다
    public event Action Initialized;
    public event Action<Bundle> Opened;
    public event Action<Bundle> Finished;

    private void Awake()
    {
        _defaultSprite = _spriteRenderer.sprite;
    }

    public void Initialize(BundleGrade grade, Sprite sprite, bool isGlitch, bool isHoly)
    {
        Grade = grade;
        IsGlitch = isGlitch;
        IsHoly = isHoly;
        UseCount++;
        _isOpened = false;

        // 스프라이트가 없으면 프리팹의 기본 스프라이트를 그대로 쓴다
        _spriteRenderer.sprite = sprite != null ? sprite : _defaultSprite;
        Initialized?.Invoke();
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

    // 여는 연출이 끝나면 부른다
    public void Finish()
    {
        // 다시 쓸 때 지난번에 구독한 쪽까지 불려 보상이 두 번 나오지 않게 한다
        Opened = null;
        Finished?.Invoke(this);
    }
}
