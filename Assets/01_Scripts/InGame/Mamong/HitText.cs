using System;
using TMPro;
using UnityEngine;

// 위로 떠오르며 흐려지다가 사라지는 문자. HitTextSpawner가 돌려쓴다
[RequireComponent(typeof(TextMeshPro))]
public class HitText : MonoBehaviour, IPoolable<HitText>
{
    [SerializeField] private float _duration = 0.6f;
    [SerializeField] private float _riseSpeed = 1f;

    private TextMeshPro _text;
    private float _elapsed;

    public event Action<HitText> Finished;

    private void Awake()
    {
        _text = GetComponent<TextMeshPro>();
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;
        if (_elapsed >= _duration)
        {
            Finished?.Invoke(this);
            return;
        }

        transform.position += Vector3.up * (_riseSpeed * Time.deltaTime);
        _text.alpha = 1f - _elapsed / _duration;
    }

    public void Show(string message)
    {
        _elapsed = 0f;
        _text.text = message;
        _text.alpha = 1f;
    }
}
