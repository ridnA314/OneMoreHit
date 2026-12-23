using System;

// 로그인하거나 토큰을 새로 받을 때의 서버 응답. 필드 이름은 서버의 JSON과 같다
[Serializable]
public class ServerSession
{
    public string Id;
    public string Email;
    public string AccessToken;
    public string RefreshToken;
}
