// 가입하거나 로그인한 계정. 이메일이 바뀌어도 저장 데이터가 이어지도록 Id를 따로 둔다
public sealed class Account
{
    public string Id { get; }
    public string Email { get; }

    public Account(string id, string email)
    {
        Id = id;
        Email = email;
    }
}
