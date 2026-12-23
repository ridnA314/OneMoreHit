using UnityEngine;

// 맞으면 그림만 밀려나며 찌그러졌다가 돌아온다. 판정과 이동에는 영향을 주지 않는다
public class HitRecoil : MonoBehaviour
{
    [SerializeField] private float _duration = 0.14f;

    // 밀려난 거리 1에 대한 찌그러짐
    [SerializeField] private float _squashPerDistance = 0.5f;

    private Vector2 _offset;
    private float _elapsed;

    private void Awake()
    {
        _elapsed = _duration;
    }

    private void Update()
    {
        if (_elapsed >= _duration) return;

        _elapsed += Time.deltaTime;
        float remaining = 1f - Mathf.Clamp01(_elapsed / _duration);
        float squash = _offset.magnitude * _squashPerDistance * remaining;
        transform.localPosition = _offset * remaining;
        transform.localScale = new Vector3(1f + squash, 1f - squash, 1f);
    }

    public void Kick(Vector2 offset)
    {
        _offset = offset;
        _elapsed = 0f;
    }
}
