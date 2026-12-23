using System.Collections.Generic;
using UnityEngine;

// 효과음을 낸다. 로그인이나 환생처럼 소리가 끝나기 전에 씬이 바뀌어도 끊기지 않게 씬이 바뀌어도 남는다
[DefaultExecutionOrder(-100)]
public class SfxManager : SingletonBehaviour<SfxManager>
{
    // 한꺼번에 낼 수 있는 소리의 수
    private const int MaxSourceCount = 24;

    [SerializeField] private SoundTableSO _table;

    private readonly List<AudioSource> _sources = new List<AudioSource>();
    private readonly Dictionary<SfxType, float> _readyTimes = new Dictionary<SfxType, float>();

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this) return;

        // DontDestroyOnLoad는 루트 오브젝트에만 먹는다
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
    }

    // volume과 pitch는 표에 적힌 값에 곱한다
    public static void Play(SfxType type, float volume = 1f, float pitch = 1f)
    {
        if (Instance != null) Instance.PlayFromTable(type, volume, pitch);
    }

    public static void Stop(SfxType type)
    {
        if (Instance != null) Instance.StopFromTable(type);
    }

    private void PlayFromTable(SfxType type, float volume, float pitch)
    {
        if (!_table.TryGetSfx(type, out Sfx sfx)) return;
        if (_readyTimes.TryGetValue(type, out float readyTime) && Time.unscaledTime < readyTime) return;
        if (!TryGetFreeSource(out AudioSource source)) return;

        _readyTimes[type] = Time.unscaledTime + sfx.MinInterval;
        source.clip = sfx.Clip;
        source.volume = sfx.Volume * volume;
        source.pitch = pitch * Random.Range(1f - sfx.PitchVariation, 1f + sfx.PitchVariation);
        source.time = sfx.StartTime;
        source.Play();
    }

    private void StopFromTable(SfxType type)
    {
        if (!_table.TryGetSfx(type, out Sfx sfx)) return;

        foreach (AudioSource source in _sources)
        {
            if (source.clip == sfx.Clip) source.Stop();
        }
    }

    // 높낮이가 서로 섞이지 않게 소리마다 AudioSource를 하나씩 쓴다
    private bool TryGetFreeSource(out AudioSource free)
    {
        foreach (AudioSource source in _sources)
        {
            if (source.isPlaying) continue;

            free = source;
            return true;
        }

        free = null;
        if (_sources.Count >= MaxSourceCount) return false;

        free = gameObject.AddComponent<AudioSource>();
        free.playOnAwake = false;
        _sources.Add(free);
        return true;
    }
}
