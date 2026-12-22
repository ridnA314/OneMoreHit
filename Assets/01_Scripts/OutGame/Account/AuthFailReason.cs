// 가입이나 로그인이 실패한 이유
public enum AuthFailReason
{
    InvalidEmail,
    InvalidPassword,
    EmailAlreadyExists,

    // 가입 여부가 드러나지 않도록 없는 계정과 틀린 비밀번호를 구분하지 않는다
    InvalidCredentials,

    // 서버에 닿지 못했거나 서버가 처리하지 못했다
    ServiceUnavailable,
}
