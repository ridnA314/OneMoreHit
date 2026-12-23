using UnityEngine;

// 역경직. 강한 타격이 닿는 순간 게임을 아주 잠깐 늦춰 무게를 준다
public class HitStop : MonoBehaviour
{
    [SerializeField, Range(0.01f, 1f)] private float _timeScale = 0.05f;

    private bool _isStopping;
    private float _endTime;

    private void Update()
    {
        if (!_isStopping || Time.unscaledTime < _endTime) return;

        _isStopping = false;

        // 게임 오버나 일시 정지로 멈춘 시간은 풀지 않는다
        if (GameFlowManager.Instance.CurrentState is GameState.GameOver or GameState.Paused) return;

        Time.timeScale = 1f;
    }

    // duration은 실제로 흐르는 시간(초)이다
    public void Play(float duration)
    {
        _endTime = Mathf.Max(_endTime, Time.unscaledTime + duration);
        _isStopping = true;
        Time.timeScale = _timeScale;
    }
}
