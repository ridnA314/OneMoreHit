using System;
using UnityEngine;

// 배경음악 하나
[Serializable]
public struct Bgm
{
    public BgmType Type;
    public AudioClip Clip;
    [Range(0f, 1f)] public float Volume;
}
