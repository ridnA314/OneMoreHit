using UnityEngine;

// 피격 시 자신의 콜라이더 영역 안 랜덤한 위치에 문자를 생성한다
[RequireComponent(typeof(Collider2D))]
public class HitTextSpawner : MonoBehaviour, IHitReaction
{
    [SerializeField] private HitText _hitTextPrefab;
    [SerializeField] private string _message = "톡";

    // 마왕을 부르려고 마구 때릴 때의 문자. 어두워지는 배경에서도 읽히도록 그림자가 있는 글자를 머리 쪽에 띄운다
    [SerializeField] private DamageText _bossCallTextPrefab;
    [SerializeField] private string _bossCallMessage = "깡!";
    [SerializeField] private Color _bossCallColor = new Color(1f, 0.82f, 0.25f);

    private Collider2D _collider;

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
    }

    public void React(ClickInfo clickInfo)
    {
        if (clickInfo.ClickType == ClickType.BossCall)
        {
            Vector2 position = GetRandomPosition() + Vector2.up * _collider.bounds.extents.y;
            Instantiate(_bossCallTextPrefab, position, Quaternion.identity).Show(_bossCallMessage, _bossCallColor, 1f);
            return;
        }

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
