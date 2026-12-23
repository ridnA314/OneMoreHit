using System;

// 플레이 기록을 제공할지에 대한 답. 필드 이름은 서버의 JSON과 같다
[Serializable]
public class PlayLogConsent
{
    // 모으는 항목이나 UI_PlayLogConsentScreen의 문구를 바꾸면 1 올린다. 그러면 이미 답한 계정에도 다시 묻는다
    public const int CurrentVersion = 1;

    public bool IsAgreed;
    public int Version;
}
