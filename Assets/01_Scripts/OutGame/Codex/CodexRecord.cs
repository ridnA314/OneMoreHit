using System;

// 계정에 저장하는 아이템 한 종류의 도감 기록. 어느 회차에서든 한 번이라도 얻은 아이템만 기록이 있다.
// 필드 이름은 서버의 JSON과 같다
[Serializable]
public struct CodexRecord
{
    public string ItemId;

    // 최초 획득 보상을 받았는지. 환생해도 남는다
    public bool IsFirstClaimed;

    // 이번 회차에 얻은 횟수
    public int Count;

    // 이번 회차에 보상을 받은 가장 높은 횟수
    public int ClaimedCount;
}
