using System.Collections.Generic;
using UnityEngine;

// 배경음악을 반복 재생하고, 곡이 바뀌면 서로 겹쳐 가며 서서히 바꾼다. 게임이 멈춘 결과 화면에서도 바뀌도록 실제로 흐르는 시간을 쓴다.
// 씬이 바뀌어도 오브젝트를 남기는 일은 SfxManager가 한다
[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(SfxManager))]
public class BgmManager : SingletonBehaviour<BgmManager>
{
    private class Track
    {
        public AudioSource Source;

        // 표에 적힌 크기에 곱하는 비율(0~1)과 그 목표
        public float Volume;
        public float Weight;
        public float TargetWeight;
    }

    [SerializeField] private SoundTableSO _table;
    [SerializeField] private float _fadeDuration = 0.7f;

    private readonly Dictionary<BgmType, Track> _tracks = new Dictionary<BgmType, Track>();

    private void Update()
    {
        foreach (Track track in _tracks.Values)
        {
            track.Weight = Mathf.MoveTowards(track.Weight, track.TargetWeight, Time.unscaledDeltaTime / _fadeDuration);
            track.Source.volume = track.Volume * track.Weight;

            bool isAudible = track.Weight > 0f;
            if (isAudible && !track.Source.isPlaying) track.Source.Play();
            if (!isAudible && track.Source.isPlaying) track.Source.Stop();
        }
    }

    // 이미 나오는 곡이면 그대로 이어 간다
    public static void Play(BgmType type)
    {
        Blend(type, type, 0f);
    }

    // 두 곡을 섞는다. ratio가 0이면 from만, 1이면 to만 들린다
    public static void Blend(BgmType from, BgmType to, float ratio)
    {
        if (Instance == null) return;

        // 가운데에서 소리가 작아지지 않게 두 곡의 세기의 합을 유지한다
        float angle = ratio * Mathf.PI * 0.5f;
        Instance.ClearTargets();
        Instance.AddTarget(from, Mathf.Cos(angle));
        Instance.AddTarget(to, Mathf.Sin(angle));
    }

    public static void Stop()
    {
        if (Instance != null) Instance.ClearTargets();
    }

    private void ClearTargets()
    {
        foreach (Track track in _tracks.Values)
        {
            track.TargetWeight = 0f;
        }
    }

    private void AddTarget(BgmType type, float weight)
    {
        if (weight <= 0f || !TryGetTrack(type, out Track track)) return;

        track.TargetWeight = Mathf.Min(1f, track.TargetWeight + weight);
    }

    private bool TryGetTrack(BgmType type, out Track track)
    {
        if (_tracks.TryGetValue(type, out track)) return true;
        if (!_table.TryGetBgm(type, out Bgm bgm)) return false;

        track = new Track { Source = gameObject.AddComponent<AudioSource>(), Volume = bgm.Volume };
        track.Source.playOnAwake = false;
        track.Source.loop = true;
        track.Source.clip = bgm.Clip;
        track.Source.volume = 0f;
        _tracks.Add(type, track);
        return true;
    }
}
