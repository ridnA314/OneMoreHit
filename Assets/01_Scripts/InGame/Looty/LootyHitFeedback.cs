using UnityEngine;

// Looty가 맞았을 때의 연출. 최대 체력에 비해 크게 잃을수록 강해진다. 화면 가장자리의 붉은빛은 UI_DamageVignette가 맡는다
[RequireComponent(typeof(Looty))]
[RequireComponent(typeof(LootyMove))]
public class LootyHitFeedback : MonoBehaviour
{
    // 최대 체력의 이만큼을 한 번에 잃으면 가장 강한 연출이 나온다
    private const float HeavyDamageRatio = 0.3f;

    // 불꽃이 몸 가운데에서 공격이 온 쪽으로 치우치는 거리
    private const float SparkOffset = 0.4f;

    [SerializeField] private CameraShaker _cameraShaker;
    [SerializeField] private HitStop _hitStop;
    [SerializeField] private SpriteTint _tint;
    [SerializeField] private DamageTextSpawner _damageText;
    [SerializeField] private HitSpark _sparkPrefab;
    [SerializeField] private Color _sparkColor = new Color(1f, 0.75f, 0.75f);

    // 약한 타격과 가장 강한 타격의 값. 그 사이는 잃은 체력에 비례한다
    [SerializeField] private Vector2 _knockbackSpeed = new Vector2(4f, 9f);
    [SerializeField] private Vector2 _shake = new Vector2(0.12f, 0.32f);
    [SerializeField] private Vector2 _stopDuration = new Vector2(0.04f, 0.1f);
    [SerializeField] private Vector2 _sparkScale = new Vector2(0.8f, 1.3f);

    // 타격의 세기(0~1)가 이보다 크면 강하게 맞은 소리를 낸다
    [SerializeField, Range(0f, 1f)] private float _heavySoundPower = 0.45f;

    [Header("여신의 가호")]
    [SerializeField] private string _reviveMessage = "여신의 가호!";
    [SerializeField] private Color _reviveColor = new Color(1f, 0.85f, 0.35f);
    [SerializeField] private float _reviveSparkScale = 2.5f;

    private Looty _looty;
    private LootyMove _move;

    private void Awake()
    {
        _looty = GetComponent<Looty>();
        _move = GetComponent<LootyMove>();
    }

    private void OnEnable()
    {
        _looty.Damaged += React;
        _looty.Revived += ShowRevive;
    }

    private void OnDisable()
    {
        _looty.Damaged -= React;
        _looty.Revived -= ShowRevive;
    }

    private void React(float damage, Vector2 source)
    {
        float power = Mathf.Clamp01(damage / _looty.MaxHealth / HeavyDamageRatio);

        _tint.Flash();
        _damageText.Show(damage);

        Vector2 away = _looty.GroundPosition - source;
        Vector2 contact = (Vector2)transform.position - away.normalized * SparkOffset;
        _sparkPrefab.Show(contact, _sparkColor, Pick(_sparkScale, power));
        _move.Knockback(away, Pick(_knockbackSpeed, power));

        SfxType sound = power >= _heavySoundPower ? SfxType.LootyHeavyHit : SfxType.LootyHit;
        SfxManager.Play(sound, 1f, Mathf.Lerp(1.1f, 0.85f, power));
        _cameraShaker.Shake(Pick(_shake, power), 0.3f);
        _hitStop.Play(Pick(_stopDuration, power));
    }

    private void ShowRevive()
    {
        _damageText.ShowMessage(_reviveMessage, _reviveColor);
        _sparkPrefab.Show(transform.position, _reviveColor, _reviveSparkScale);
    }

    private static float Pick(Vector2 range, float power)
    {
        return Mathf.Lerp(range.x, range.y, power);
    }
}
