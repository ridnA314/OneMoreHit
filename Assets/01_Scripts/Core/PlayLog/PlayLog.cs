using System;

// 로그인할 때 받는 동의 여부와 이번 회차의 기록. 필드 이름은 서버의 JSON과 같다
[Serializable]
public class PlayLog
{
    public bool IsAgreed;

    // 답한 동의서의 버전. 0이면 아직 답하지 않았다
    public int ConsentVersion;

    // 기록이 없으면 RunCount가 0이다. JsonUtility는 null을 빈 객체로 바꾼다
    public PlayRun Run;
}
