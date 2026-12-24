using UnityEngine;

// 타격이 닿은 자리에 한 번 터지고 사라지는 불꽃. 역경직이나 게임 오버로 시간이 멈춰도 끝까지 나온다
[RequireComponent(typeof(SpriteRenderer))]
public class HitSpark : MonoBehaviour
{
    [SerializeField] private Sprite[] _frames;
    [SerializeField] private float _frameRate = 30f;

    // 연달아 때려도 같은 모양이 반복되지 않게 매번 돌린다. 바닥의 먼지처럼 위아래가 있는 그림은 끈다
    [SerializeField] private bool _isRandomlyRotated = true;

    private SpriteRenderer _spriteRenderer;
    private float _elapsed;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _spriteRenderer.sprite = _frames[0];
    }

    private void Update()
    {
        _elapsed += Time.unscaledDeltaTime;
        int frame = (int)(_elapsed * _frameRate);
        if (frame >= _frames.Length)
        {
            Destroy(gameObject);
            return;
        }

        _spriteRenderer.sprite = _frames[frame];
    }

    public void Show(Vector2 position, Color color, float scale)
    {
        float angle = _isRandomlyRotated ? Random.Range(0f, 90f) : 0f;
        HitSpark spark = Instantiate(this, position, Quaternion.Euler(0f, 0f, angle));
        spark.transform.localScale = Vector3.one * scale;
        spark._spriteRenderer.color = color;
    }
}
