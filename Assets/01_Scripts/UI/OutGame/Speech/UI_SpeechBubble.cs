using TMPro;
using UnityEngine;

// 글을 띄우면 톡 튀어나오고, 잠시 뒤 사라지는 말풍선
public class UI_SpeechBubble : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private float _popDuration = 0.18f;
    [SerializeField] private float _showDuration = 3f;

    // 튀어나올 때 원래 크기를 넘는 정도
    private const float Overshoot = 0.25f;

    // 씬을 막 불러온 프레임은 길어서, 그대로 더하면 튀어나오기도 전에 사라질 수 있다
    private const float MaxStep = 0.05f;

    private float _elapsed;

    private void Update()
    {
        _elapsed += Mathf.Min(Time.unscaledDeltaTime, MaxStep);
        if (_elapsed >= _showDuration)
        {
            Hide();
            return;
        }

        ApplyScale();
    }

    public void Show(string text)
    {
        _text.text = text;
        _elapsed = 0f;
        ApplyScale();
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void ApplyScale()
    {
        float progress = Mathf.Clamp01(_elapsed / _popDuration);
        float scale = progress + Overshoot * Mathf.Sin(progress * Mathf.PI);
        transform.localScale = new Vector3(scale, scale, 1f);
    }
}
