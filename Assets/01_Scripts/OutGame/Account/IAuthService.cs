using System.Threading.Tasks;

// 가입과 로그인을 처리하는 곳의 약속. 로컬 저장, API 서버, Supabase가 각각 구현한다.
// 이메일은 AccountManager가 다듬고 검사해서 넘긴다.
// 통신 실패도 예외로 던지지 않고 ServiceUnavailable로 돌려준다. 토큰은 구현 안에서 관리한다
public interface IAuthService
{
    Task<AuthResult> LogIn(string email, string password);

    // 가입만 하고 로그인은 하지 않는다
    Task<AuthResult> Register(string email, string password);

    Task LogOut();
}
