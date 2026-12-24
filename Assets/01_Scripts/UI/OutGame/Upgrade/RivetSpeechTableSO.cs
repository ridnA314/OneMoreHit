using UnityEngine;

public enum RivetSituation
{
    // 강화 화면을 열었을 때. 살 수 있는 강화가 있는지에 따라 나뉜다
    GreetAffordable,
    GreetPoor,

    Purchased,
    Completed,
    AllCompleted,
    NotEnoughGold,

    // 리벳을 눌렀을 때
    Tapped,

    // 잠긴 강화를 눌렀을 때
    Locked,
}

// 상황별 리벳의 대사
[CreateAssetMenu(fileName = "RivetSpeechTable", menuName = "OneMoreHit/Rivet Speech Table")]
public class RivetSpeechTableSO : SpeechTableSO<RivetSituation>
{
}
