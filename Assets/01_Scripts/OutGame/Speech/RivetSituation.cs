// 대장장이 리벳이 말하는 상황. 이름과 순서가 서버의 enum, DB의 rivet_situation과 같아야 한다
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
