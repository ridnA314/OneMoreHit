using UnityEngine;

// 곧 맞을 범위를 바닥에 보여 준다. 안쪽이 바깥 테두리까지 차오르면 그 자리에 피해가 들어온다
public class AreaWarning : MonoBehaviour
{
    [SerializeField] private Transform _ring;
    [SerializeField] private Transform _fill;

    private float _duration;
    private float _elapsed;

    private void Update()
    {
        _elapsed += Time.deltaTime;
        if (_elapsed >= _duration)
        {
            Destroy(gameObject);
            return;
        }

        _fill.localScale = Vector3.one * (_elapsed / _duration);
    }

    // 두 스프라이트는 지름이 1이다
    public void Show(float radius, float duration)
    {
        _duration = duration;
        transform.localScale = new Vector3(radius * 2f, radius * 2f * GroundArea.HeightRatio, 1f);
        _ring.localScale = Vector3.one;
        _fill.localScale = Vector3.zero;
    }
}
