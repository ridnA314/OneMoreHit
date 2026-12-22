// 가입이나 로그인의 결과. 성공이면 Account를, 실패면 FailReason을 가진다
public sealed class AuthResult
{
    public Account Account { get; }
    public AuthFailReason? FailReason { get; }

    public bool IsSuccess => FailReason == null;

    private AuthResult(Account account, AuthFailReason? failReason)
    {
        Account = account;
        FailReason = failReason;
    }

    public static AuthResult Success(Account account)
    {
        return new AuthResult(account, null);
    }

    public static AuthResult Fail(AuthFailReason reason)
    {
        return new AuthResult(null, reason);
    }
}
