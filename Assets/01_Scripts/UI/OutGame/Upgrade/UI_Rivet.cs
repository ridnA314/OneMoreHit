using UnityEngine;
using UnityEngine.EventSystems;

// 대장장이 리벳. 상황에 맞는 대사를 말풍선으로 띄우고, 누르면 맞는 소리를 내며 반응한다
public class UI_Rivet : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Animator _animator;
    [SerializeField] private UI_SpeechBubble _speechBubble;
    [SerializeField] private RivetSpeechTableSO _speechTable;

    private static readonly int TapState = Animator.StringToHash("RivetTap");

    public void OnPointerClick(PointerEventData eventData)
    {
        _animator.speed = 1.5f;
        _animator.Play(TapState, 0, 0f);
        SfxManager.Play(SfxType.RivetHit);
        SfxManager.Play(SfxType.RivetHitVoice);
        Say(RivetSituation.Tapped);
    }

    public void Say(RivetSituation situation)
    {
        if (!_speechTable.TryPickLine(situation, out string line)) return;

        _speechBubble.Show(line);
    }
}
