using TMPro;
using UnityEngine;

// 위로 떠오르며 흐려지다가 스스로 사라지는 문자
[RequireComponent(typeof(TextMeshPro))]
public class HitText : MonoBehaviour
{
    [SerializeField] private float _duration = 0.6f;
    [SerializeField] private float _riseSpeed = 1f;

    private TextMeshPro _text;
    private float _elapsed;

    private void Awake()
    {
        _text = GetComponent<TextMeshPro>();
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;
        if (_elapsed >= _duration)
        {
            Destroy(gameObject);
            return;
        }

        transform.position += Vector3.up * (_riseSpeed * Time.deltaTime);
        _text.alpha = 1f - _elapsed / _duration;
    }

    public void Show(string message)
    {
        _text.text = message;
    }
}
