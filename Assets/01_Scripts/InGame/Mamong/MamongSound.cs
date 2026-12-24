using UnityEngine;

// 마몽이 내는 소리. 맞으면 타격음과 "우엥" 소리를 내고, 눈물 게이지가 가득 차거나 마왕을 부르면 크게 운다. 연달아 맞을 때의 간격은 SoundTable에서 정한다
[RequireComponent(typeof(Mamong))]
[RequireComponent(typeof(MamongCryAnimation))]
public class MamongSound : MonoBehaviour, IHitReaction
{
    private Mamong _mamong;
    private MamongCryAnimation _cryAnimation;

    private void Awake()
    {
        _mamong = GetComponent<Mamong>();
        _cryAnimation = GetComponent<MamongCryAnimation>();
    }

    private void OnEnable()
    {
        _mamong.OnMaxTear += Cry;
        _mamong.OnBawl += Cry;
    }

    private void OnDisable()
    {
        _mamong.OnMaxTear -= Cry;
        _mamong.OnBawl -= Cry;
    }

    public void React(ClickInfo clickInfo)
    {
        SfxManager.Play(SfxType.MamongHit);

        // 크게 우는 소리와 목소리가 겹치지 않게 한다
        if (!_cryAnimation.IsCrying) SfxManager.Play(SfxType.MamongWhimper);
    }

    private void Cry()
    {
        SfxManager.Stop(SfxType.MamongWhimper);
        SfxManager.Play(SfxType.MamongCry);
    }
}
