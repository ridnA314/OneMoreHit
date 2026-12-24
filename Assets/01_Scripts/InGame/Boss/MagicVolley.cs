using UnityEngine;

// 마왕이 부채꼴로 쏘는 마법탄 한 무리. 쏜 방향으로 곧게 날아가고, 여러 발에 닿아도 한 번만 맞는다.
// 탄의 수는 프리팹의 _bolts로 정한다
public class MagicVolley : MonoBehaviour
{
    // Maou_Retreat_Bolt: 25fps, 16장을 되풀이한다. 쏜 뒤 6장 동안 커진다
    private const float FrameRate = 25f;
    private const float GrowDuration = 6f / FrameRate;
    private const float StartScale = 0.32f;
    private const float FullScale = 0.74f;

    // 끝까지 날아간 탄이 흐려지기 시작하는 거리
    private const float FadeDistance = 1f;

    [SerializeField] private SpriteRenderer[] _bolts;
    [SerializeField] private Sprite[] _frames;
    [SerializeField] private HitSpark _hitPrefab;

    // 양 끝에 있는 두 탄 사이의 각도
    [SerializeField] private float _spreadAngle = 96f;
    [SerializeField] private float _speed = 9f;

    // 탄의 보석과 Looty의 몸 가운데가 이만큼 가까워지면 맞는다
    [SerializeField] private float _hitDistance = 0.45f;

    private MawangController _boss;
    private float _damage;
    private float _range;
    private float _elapsed;
    private bool _hasHit;

    private void Update()
    {
        _elapsed += Time.deltaTime;
        float distance = _speed * _elapsed;
        if (distance >= _range)
        {
            Destroy(gameObject);
            return;
        }

        Fly(distance);
        if (!_hasHit) CheckHit();
    }

    // range는 탄이 날아가는 거리다
    public void Fire(MawangController boss, Vector2 aim, float damage, float range)
    {
        _boss = boss;
        _damage = damage;
        _range = range;
        transform.localScale = Vector3.one * boss.Scale;

        float center = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;
        for (int i = 0; i < _bolts.Length; i++)
        {
            float offset = _spreadAngle * (i / (_bolts.Length - 1f) - 0.5f);
            _bolts[i].transform.rotation = Quaternion.Euler(0f, 0f, center + offset);
        }

        Fly(0f);
    }

    private void Fly(float distance)
    {
        Sprite frame = _frames[(int)(_elapsed * FrameRate) % _frames.Length];
        Vector3 scale = Vector3.one * Mathf.Lerp(StartScale, FullScale, _elapsed / GrowDuration);
        Color color = new Color(1f, 1f, 1f, Mathf.Clamp01((_range - distance) / FadeDistance));
        foreach (SpriteRenderer bolt in _bolts)
        {
            bolt.sprite = frame;
            bolt.color = color;
            bolt.transform.localScale = scale;
            bolt.transform.position = transform.position + bolt.transform.right * distance;
        }
    }

    // 탄은 바닥이 아니라 공중을 날기 때문에, 화면에 보이는 탄이 몸에 닿았는지로 가린다
    private void CheckHit()
    {
        if (!GameFlowManager.Instance.IsPlaying) return;

        Vector2 body = _boss.Looty.transform.position;
        foreach (SpriteRenderer bolt in _bolts)
        {
            Vector2 position = bolt.transform.position;
            if (Vector2.Distance(position, body) > _hitDistance) continue;

            _hasHit = true;
            bolt.enabled = false;
            _hitPrefab.Show(position, Color.white, _boss.Scale * FullScale);
            _boss.Looty.TakeDamage(_damage, transform.position);
            return;
        }
    }
}
