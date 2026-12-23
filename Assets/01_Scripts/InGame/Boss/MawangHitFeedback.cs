using UnityEngine;

// 마왕이 맞았을 때의 연출. 쉴 새 없이 맞으므로 평소에는 짧고 가볍게, 치명타만 화면까지 흔든다
[RequireComponent(typeof(Collider2D))]
public class MawangHitFeedback : MonoBehaviour, IHitReaction
{
    // 불꽃이 콜라이더 가장자리에서 몸 안쪽으로 들어가는 거리와, 흩어지는 반경
    private const float SparkDepth = 0.4f;
    private const float SparkSpread = 0.3f;

    [SerializeField] private Looty _looty;
    [SerializeField] private CameraShaker _cameraShaker;
    [SerializeField] private HitStop _hitStop;
    [SerializeField] private SpriteTint _tint;
    [SerializeField] private HitRecoil _recoil;
    [SerializeField] private DamageTextSpawner _damageText;
    [SerializeField] private HitSpark _sparkPrefab;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _hitClip;

    // 빠르게 때려도 눈이 부시거나 공격 동작이 가려지지 않을 만큼만 번쩍인다
    [SerializeField, Range(0f, 1f)] private float _flashStrength = 0.4f;
    [SerializeField] private float _recoilDistance = 0.08f;
    [SerializeField] private Color _sparkColor = new Color(1f, 1f, 0.75f);
    [SerializeField] private float _volume = 0.5f;

    [Header("치명타")]
    [SerializeField] private float _criticalRecoilDistance = 0.2f;
    [SerializeField] private Color _criticalSparkColor = new Color(1f, 0.8f, 0.55f);
    [SerializeField] private float _criticalSparkScale = 1.7f;
    [SerializeField] private float _criticalShake = 0.14f;
    [SerializeField] private float _criticalStop = 0.05f;

    private Collider2D _collider;

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
    }

    public void React(ClickInfo clickInfo)
    {
        bool isCritical = clickInfo.IsCritical;
        Vector2 attacker = _looty.transform.position;
        Vector2 direction = ((Vector2)_collider.bounds.center - attacker).normalized;

        _tint.Flash(isCritical ? 1f : _flashStrength);
        _recoil.Kick(direction * (isCritical ? _criticalRecoilDistance : _recoilDistance));
        _damageText.Show(clickInfo.Damage, isCritical, clickInfo.IsHoly);

        Vector2 contact = _collider.ClosestPoint(attacker) + direction * SparkDepth;
        _sparkPrefab.Show(contact + Random.insideUnitCircle * SparkSpread,
            isCritical ? _criticalSparkColor : _sparkColor, isCritical ? _criticalSparkScale : 1f);

        // 같은 소리가 기계처럼 반복되지 않게 높낮이를 조금씩 바꾼다
        _audioSource.pitch = isCritical ? 0.75f : Random.Range(0.92f, 1.12f);
        _audioSource.PlayOneShot(_hitClip, isCritical ? 1f : _volume);

        if (!isCritical) return;

        _cameraShaker.Shake(_criticalShake, 0.2f);
        _hitStop.Play(_criticalStop);
    }
}
