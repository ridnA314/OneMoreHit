using System;
using System.Threading.Tasks;

// OneMoreHit-Server로 가입하고 로그인한다. 계정은 Supabase Auth에 저장된다
public class ServerAuthService : IAuthService
{
    [Serializable]
    private class Credentials
    {
        public string Email;
        public string Password;
    }

    public async Task<AuthResult> LogIn(string email, string password)
    {
        ServerClient.Instance.ClearTokens();
        ServerResponse<ServerSession> response = await Send("/auth/login", email, password);
        if (!response.IsSuccess) return Fail(response.ErrorCode);

        ServerSession session = response.Body;
        ServerClient.Instance.SetTokens(session.AccessToken, session.RefreshToken);
        return AuthResult.Success(new Account(session.Id, session.Email));
    }

    public async Task<AuthResult> Register(string email, string password)
    {
        ServerResponse<ServerSession> response = await Send("/auth/register", email, password);
        if (!response.IsSuccess) return Fail(response.ErrorCode);

        return AuthResult.Success(new Account(response.Body.Id, response.Body.Email));
    }

    public async Task LogOut()
    {
        await ServerClient.Instance.Send<object>("POST", "/auth/logout");
        ServerClient.Instance.ClearTokens();
    }

    private static Task<ServerResponse<ServerSession>> Send(string path, string email, string password)
    {
        Credentials credentials = new Credentials { Email = email, Password = password };
        return ServerClient.Instance.Send<ServerSession>("POST", path, credentials);
    }

    // 서버의 실패 코드는 AuthFailReason의 이름과 같다. 모르는 코드는 서버 문제로 본다
    private static AuthResult Fail(string errorCode)
    {
        return AuthResult.Fail(Enum.TryParse(errorCode, out AuthFailReason reason)
            ? reason
            : AuthFailReason.ServiceUnavailable);
    }
}
