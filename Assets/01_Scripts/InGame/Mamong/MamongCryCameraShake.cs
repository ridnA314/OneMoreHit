using UnityEngine;

// 마몽이 크게 울 때 카메라를 흔들고 서서히 멈춘다
public class MamongCryCameraShake : MonoBehaviour
{
    [SerializeField] private Mamong _mamong;
    [SerializeField] private float _duration = 1.4f;
    [SerializeField] private float _strength = 0.1f;

    private Vector3 _restPosition;
    private float _remaining;

    private void Awake()
    {
        _restPosition = transform.localPosition;
    }

    private void OnEnable()
    {
        _mamong.OnMaxTear += Shake;
    }

    private void OnDisable()
    {
        _mamong.OnMaxTear -= Shake;
        transform.localPosition = _restPosition;
    }

    private void LateUpdate()
    {
        if (_remaining <= 0f) return;

        _remaining = Mathf.Max(0f, _remaining - Time.deltaTime);
        Vector2 offset = Random.insideUnitCircle * (_strength * _remaining / _duration);
        transform.localPosition = _restPosition + (Vector3)offset;
    }

    private void Shake()
    {
        _remaining = _duration;
    }
}
