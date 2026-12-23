using System;
using UnityEngine;

// 마왕이 멀리서 다가오는 발소리. 주기적으로 쿵쿵 울릴 때마다 화면이 흔들린다
[RequireComponent(typeof(AudioSource))]
public class DangerRumble : MonoBehaviour
{
    [Serializable]
    private struct Rumble
    {
        // 쿵쿵 소리를 한 번 낸 뒤 다음까지의 시간(초)
        public float Interval;
        public float ShakeStrength;
        [Range(0f, 1f)] public float Volume;
    }

    [SerializeField] private DangerMeter _dangerMeter;
    [SerializeField] private CameraShaker _cameraShaker;
    [SerializeField] private AudioClip _stepClip;
    [SerializeField] private Rumble _omen = new Rumble { Interval = 4f, ShakeStrength = 0.1f, Volume = 0.45f };
    [SerializeField] private Rumble _imminent = new Rumble { Interval = 2.4f, ShakeStrength = 0.18f, Volume = 0.8f };
    [SerializeField] private float _shakeDuration = 0.35f;

    // 한 번에 울리는 발소리 수와 그 간격
    [SerializeField] private int _stepCount = 2;
    [SerializeField] private float _stepGap = 0.5f;

    private AudioSource _audioSource;
    private float _nextStepTime;
    private int _step;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        GameFlowManager gameFlow = GameFlowManager.Instance;
        if (gameFlow == null || !gameFlow.IsPlaying || gameFlow.IsBossBattle) return;

        DangerPhase phase = _dangerMeter.Phase;
        if (phase == DangerPhase.Peaceful || Time.time < _nextStepTime) return;

        Rumble rumble = phase == DangerPhase.Imminent ? _imminent : _omen;
        _audioSource.PlayOneShot(_stepClip, rumble.Volume);
        _cameraShaker.Shake(rumble.ShakeStrength, _shakeDuration);

        _step = (_step + 1) % _stepCount;
        _nextStepTime = Time.time + (_step == 0 ? rumble.Interval : _stepGap);
    }
}
