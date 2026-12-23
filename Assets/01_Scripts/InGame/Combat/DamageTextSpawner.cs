using System.Globalization;
using UnityEngine;

// 피격 시 자신의 콜라이더 영역 안 랜덤한 위치에 피해량을 띄운다. 치명타는 크게 띄운다
[RequireComponent(typeof(Collider2D))]
public class DamageTextSpawner : MonoBehaviour, IHitReaction
{
    [SerializeField] private HitText _textPrefab;
    [SerializeField] private float _criticalScale = 1.6f;

    private Collider2D _collider;

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
    }

    public void React(ClickInfo clickInfo)
    {
        Bounds bounds = _collider.bounds;
        Vector2 position = new Vector2(
            Random.Range(bounds.min.x, bounds.max.x),
            Random.Range(bounds.center.y, bounds.max.y));

        HitText text = Instantiate(_textPrefab, position, Quaternion.identity);
        text.Show(clickInfo.Damage.ToString("0.#", CultureInfo.InvariantCulture) + (clickInfo.IsCritical ? "!" : ""));
        if (clickInfo.IsCritical) text.transform.localScale *= _criticalScale;
    }
}
