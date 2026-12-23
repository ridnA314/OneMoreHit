using System;
using UnityEngine;

// 효과음 하나. 클립이 비어 있으면 소리를 내지 않는다
[Serializable]
public struct Sfx
{
    public SfxType Type;
    public AudioClip Clip;
    [Range(0f, 1f)] public float Volume;

    // 클립 앞의 무음만큼 건너뛰고 재생한다(초). MP3는 앞의 0.048초가 늘 비어 있다
    public float StartTime;

    // 같은 소리를 다시 낼 때까지의 시간(초). 한꺼번에 여러 번 일어나도 겹쳐서 커지지 않게 한다
    public float MinInterval;

    // 같은 소리가 기계처럼 반복되지 않게 높낮이를 바꾸는 폭. 0.1이면 0.9~1.1배 사이에서 고른다
    [Range(0f, 0.5f)] public float PitchVariation;
}
