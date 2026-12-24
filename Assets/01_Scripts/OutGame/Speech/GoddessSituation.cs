// 환생 화면의 여신이 말하는 상황. 이름과 순서가 서버의 enum, DB의 goddess_situation과 같아야 한다
public enum GoddessSituation
{
    // 환생 화면에 들어왔을 때. 배울 수 있는 스킬이 있는지에 따라 나뉜다
    GreetAffordable,
    GreetPoor,

    // 스킬을 처음 배웠을 때, 레벨을 올렸을 때, 최대 레벨이 되었을 때
    Learned,
    Upgraded,
    Completed,

    // 모든 스킬이 최대 레벨일 때. 들어왔을 때와 마지막 스킬을 올렸을 때 함께 쓴다
    AllCompleted,

    NotEnoughPoint,

    // 앞 스킬을 배우지 않은 스킬을 눌렀을 때
    Locked,

    // 스킬을 초기화했을 때
    Reset,

    // 여신을 눌렀을 때
    Tapped,
}
