using UnityEngine;

// 마왕의 두 손에서 뻗는 에너지포. 그림과 포구의 위치, 시계 방향 회전은 마왕의 동작과 어긋나지 않게 MawangNova 클립이
// 함께 움직인다. 클립이 이름으로 찾으므로 Visual 바로 아래에 NovaBeam이라는 이름으로 두고, 쓰지 않을 때는 꺼 둔다
[RequireComponent(typeof(SpriteRenderer))]
public class NovaBeam : MonoBehaviour
{
    // 배율이 1일 때 포구에서 빔 끝까지의 길이와, 두께의 절반
    private const float ArtLength = 3.9f;
    private const float ArtHalfWidth = 0.57f;

    // 빔이 이보다 위쪽을 향하면 마왕의 몸 뒤에 그린다
    private const float BehindDirectionY = 0.6f;

    private MawangController _boss;
    private SpriteRenderer _spriteRenderer;
    private int _frontLayer;
    private int _frontOrder;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _frontLayer = _spriteRenderer.sortingLayerID;
        _frontOrder = _spriteRenderer.sortingOrder;
    }

    // 마왕의 순서와 빔의 방향이 정해진 뒤에 맞춘다
    private void LateUpdate()
    {
        SortWithBoss();
    }

    // length는 빔의 길이(월드 좌표)다. 두께도 같은 비율로 바뀐다
    public void Show(MawangController boss, float length)
    {
        _boss = boss;
        transform.localScale = Vector3.one * (length / (ArtLength * boss.Scale));
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    // 끝까지 뻗은 빔이 이 위치(월드 좌표)를 덮고 있는지
    public bool Contains(Vector2 point)
    {
        Vector2 local = transform.InverseTransformPoint(point);
        return local.x >= -ArtHalfWidth && local.x <= ArtLength && Mathf.Abs(local.y) <= ArtHalfWidth;
    }

    // 평소에는 프리팹에 적힌 순서대로 모두의 앞에 그리고, 위쪽을 쏠 때는 마왕 바로 뒤에 그린다
    private void SortWithBoss()
    {
        bool isBehind = transform.right.y > BehindDirectionY;
        _spriteRenderer.sortingLayerID = isBehind ? _boss.SpriteRenderer.sortingLayerID : _frontLayer;
        _spriteRenderer.sortingOrder = isBehind ? _boss.SpriteRenderer.sortingOrder - 1 : _frontOrder;
    }
}
