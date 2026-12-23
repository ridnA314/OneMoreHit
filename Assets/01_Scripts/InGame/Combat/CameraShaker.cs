using UnityEngine;

// 카메라를 잠깐 흔든다. 겹쳐서 부르면 더 센 흔들림을 따른다. 역경직으로 시간이 느려져도 그대로 흔들린다
public class CameraShaker : MonoBehaviour
{
    [SerializeField] private float _frequency = 22f;

    private Vector3 _restPosition;
    private float _strength;
    private float _duration;
    private float _remaining;

    private float CurrentStrength => _remaining > 0f ? _strength * (_remaining / _duration) : 0f;

    private void Awake()
    {
        _restPosition = transform.localPosition;
    }

    private void LateUpdate()
    {
        _remaining = Mathf.Max(0f, _remaining - Time.unscaledDeltaTime);

        float time = Time.unscaledTime * _frequency;
        Vector2 direction = new Vector2(Mathf.PerlinNoise(time, 0f) - 0.5f, Mathf.PerlinNoise(0f, time) - 0.5f) * 2f;
        transform.localPosition = _restPosition + (Vector3)(direction * CurrentStrength);
    }

    // strength는 가장 크게 흔들릴 때의 거리(월드 좌표)
    public void Shake(float strength, float duration)
    {
        if (duration <= 0f || strength < CurrentStrength) return;

        _strength = strength;
        _duration = duration;
        _remaining = duration;
    }
}
