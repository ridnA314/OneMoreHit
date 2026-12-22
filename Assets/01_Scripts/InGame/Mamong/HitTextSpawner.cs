using UnityEngine;

// 피격 시 자신의 콜라이더 영역 안 랜덤한 위치에 문자를 생성한다
[RequireComponent(typeof(Collider2D))]
public class HitTextSpawner : MonoBehaviour, IHitReaction
{
    [SerializeField] private HitText _hitTextPrefab;
    [SerializeField] private string _message = "톡";

    private Collider2D _collider;

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
    }

    public void React(ClickInfo clickInfo)
    {
        HitText hitText = Instantiate(_hitTextPrefab, GetRandomPosition(), Quaternion.identity);
        hitText.Show(_message);
    }

    private Vector2 GetRandomPosition()
    {
        Bounds bounds = _collider.bounds;
        return new Vector2(
            Random.Range(bounds.min.x, bounds.max.x),
            Random.Range(bounds.min.y, bounds.max.y));
    }
}
