using System;
using TMPro;
using UnityEngine;

// 튀어나오듯 커졌다가 떠오르며 흐려지는 피해량. 복잡한 배경에서도 읽히도록 그림자를 함께 그린다.
// 역경직이나 게임 오버로 시간이 멈춰도 끝까지 나온다
public class DamageText : MonoBehaviour, IPoolable<DamageText>
{
    [SerializeField] private TextMeshPro _text;
    [SerializeField] private TextMeshPro _shadow;
    [SerializeField] private float _duration = 0.7f;
    [SerializeField] private float _riseSpeed = 1.6f;

    // 나타나는 순간의 크기와, 원래 크기로 돌아오는 시간
    [SerializeField] private float _popScale = 1.7f;
    [SerializeField] private float _popDuration = 0.12f;

    // 이만큼 지난 뒤부터 흐려진다
    [SerializeField, Range(0f, 1f)] private float _fadeStart = 0.5f;

    private float _scale = 1f;
    private float _elapsed;

    public event Action<DamageText> Finished;

    private void Update()
    {
        _elapsed += Time.unscaledDeltaTime;
        float progress = _elapsed / _duration;
        if (progress >= 1f)
        {
            Finished?.Invoke(this);
            return;
        }

        // 처음에 빠르게 솟고 점점 느려진다
        transform.position += Vector3.up * (_riseSpeed * (1f - progress) * Time.unscaledDeltaTime);
        transform.localScale = Vector3.one * (_scale * Mathf.Lerp(_popScale, 1f, _elapsed / _popDuration));

        float alpha = 1f - Mathf.InverseLerp(_fadeStart, 1f, progress);
        _text.alpha = alpha;
        _shadow.alpha = alpha;
    }

    public void Show(string message, Color color, float scale)
    {
        _elapsed = 0f;
        _text.text = message;
        _text.color = color;
        _shadow.text = message;
        _shadow.alpha = 1f;
        _scale = scale;
        transform.localScale = Vector3.one * (_scale * _popScale);
    }
}
