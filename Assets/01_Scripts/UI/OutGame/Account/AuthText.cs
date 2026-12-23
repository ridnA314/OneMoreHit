// 인증 결과를 화면에 보일 글로 바꾼다
public static class AuthText
{
    public const string EmptyEmail = "이메일을 입력해 주세요.";
    public const string EmptyPassword = "비밀번호를 입력해 주세요.";
    public const string PasswordMismatch = "비밀번호가 일치하지 않습니다.";
    public const string SignedUp = "가입이 완료되었습니다. 로그인해 주세요.";

    public static string GetFailMessage(AuthFailReason reason)
    {
        switch (reason)
        {
            case AuthFailReason.InvalidEmail:
                return "이메일 주소를 확인해 주세요.";
            case AuthFailReason.InvalidPassword:
                return $"비밀번호는 {PasswordSpecification.MinLength}~{PasswordSpecification.MaxLength}자, 영문과 숫자를 모두 넣어 주세요.";
            case AuthFailReason.EmailAlreadyExists:
                return "이미 가입된 이메일입니다.";
            case AuthFailReason.InvalidCredentials:
                return "이메일 또는 비밀번호가 맞지 않습니다.";
            case AuthFailReason.EmailNotConfirmed:
                return "메일함에서 인증 링크를 누른 뒤 로그인해 주세요.";
            default:
                return "서버에 연결하지 못했습니다. 잠시 후 다시 시도해 주세요.";
        }
    }
}
