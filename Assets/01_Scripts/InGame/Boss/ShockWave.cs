using UnityEngine;

// 마왕의 발밑에서 퍼지는 충격파. 범위 표시부터 파동, 남은 균열까지 한 번에 재생하고 스스로 사라진다
[RequireComponent(typeof(SpriteRenderer))]
public class ShockWave : MonoBehaviour
{
    // Maou_GroundSlam_Field: 25fps, 100장 중 60번에서 퍼지기 시작해 80번에서 끝까지 퍼진다
    private const float FrameRate = 25f;
    private const float BurstTime = 60f / FrameRate;
    private const float SpreadTime = 20f / FrameRate;

    // 배율이 1일 때 끝까지 퍼진 파동의 가로 반지름과, 그림에 그려진 타원의 세로 길이 / 가로 길이
    private const float ArtRadius = 3.32f;
    private const float ArtHeightRatio = 0.82f;

    // 끊겼을 때 흐려지며 사라지는 시간(초)
    private const float FadeDuration = 0.2f;

    [SerializeField] private Sprite[] _frames;

    private SpriteRenderer _spriteRenderer;
    private MawangController _boss;
    private float _damage;
    private float _radius;

    private float _elapsed;
    private float _fadeElapsed;
    private bool _isCanceled;

    // 파동이 Looty를 지나갔거나 끝까지 퍼졌으면 true. 그 뒤로는 맞지 않는다
    private bool _hasPassed;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _spriteRenderer.sprite = _frames[0];
    }

    private void Update()
    {
        if (_isCanceled)
        {
            Fade();
            return;
        }

        _elapsed += Time.deltaTime;
        int frame = (int)(_elapsed * FrameRate);
        if (frame >= _frames.Length)
        {
            Destroy(gameObject);
            return;
        }

        _spriteRenderer.sprite = _frames[frame];
        if (_elapsed >= BurstTime) Spread();
    }

    // radius는 끝까지 퍼진 파동의 반경이다
    public void Begin(MawangController boss, float damage, float radius)
    {
        _boss = boss;
        _damage = damage;
        _radius = radius;

        // 보이는 범위와 맞는 범위가 같도록 그림의 타원을 바닥의 비율로 눕힌다
        float scale = radius / ArtRadius;
        transform.localScale = new Vector3(scale, scale * GroundArea.HeightRatio / ArtHeightRatio, 1f);
    }

    // 퍼지기 전에 끊기면 그 자리에서 흐려진다. 다 퍼진 뒤에는 남은 균열을 끝까지 보여 준다
    public void Cancel()
    {
        if (_elapsed < BurstTime + SpreadTime) _isCanceled = true;
    }

    // 파동이 지나가는 순간에 한 번만 맞는다. 다 퍼진 뒤에 들어온 것은 맞지 않는다
    private void Spread()
    {
        if (_hasPassed) return;

        // 처음에는 빠르고 갈수록 느려진다. 그림의 파동이 퍼지는 속도와 같다
        float progress = Mathf.Clamp01((_elapsed - BurstTime) / SpreadTime);
        float waveRadius = _radius * progress * (1.275f - 0.275f * progress);
        Looty looty = _boss.Looty;
        bool isHit = GroundArea.Contains(transform.position, waveRadius, looty.GroundPosition);
        _hasPassed = isHit || progress >= 1f;
        if (isHit) looty.TakeDamage(_damage, transform.position);
    }

    private void Fade()
    {
        _fadeElapsed += Time.deltaTime;
        if (_fadeElapsed >= FadeDuration)
        {
            Destroy(gameObject);
            return;
        }

        _spriteRenderer.color = new Color(1f, 1f, 1f, 1f - _fadeElapsed / FadeDuration);
    }
}
