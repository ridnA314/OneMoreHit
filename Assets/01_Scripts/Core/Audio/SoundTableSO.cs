using System.Collections.Generic;
using UnityEngine;

// 게임에서 쓰는 소리와 그 크기를 모아 둔 표
[CreateAssetMenu(fileName = "SoundTable", menuName = "OneMoreHit/Sound Table")]
public class SoundTableSO : ScriptableObject
{
    [SerializeField] private List<Bgm> _bgms = new List<Bgm>();
    [SerializeField] private List<Sfx> _sfxs = new List<Sfx>();

    public bool TryGetBgm(BgmType type, out Bgm bgm)
    {
        foreach (Bgm candidate in _bgms)
        {
            if (candidate.Type != type || candidate.Clip == null) continue;

            bgm = candidate;
            return true;
        }

        bgm = default;
        return false;
    }

    public bool TryGetSfx(SfxType type, out Sfx sfx)
    {
        foreach (Sfx candidate in _sfxs)
        {
            if (candidate.Type != type || candidate.Clip == null) continue;

            sfx = candidate;
            return true;
        }

        sfx = default;
        return false;
    }
}
