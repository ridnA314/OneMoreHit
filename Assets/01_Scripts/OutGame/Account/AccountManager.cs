using System.Threading.Tasks;
using UnityEngine;

// 가입과 로그인의 입구. 입력을 검사해 인증 서비스에 넘기고, 로그인하면 플레이어 데이터까지 불러온다. 로그인한 계정을 씬이 바뀌어도 들고 있는다
[DefaultExecutionOrder(-100)]
public class AccountManager : SingletonBehaviour<AccountManager>
{
    private IAuthService _authService = new ServerAuthService();

    // 로그인 전에는 null
    public Account Current { get; private set; }
    public bool IsLoggedIn => Current != null;

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this) return;

        // DontDestroyOnLoad는 루트 오브젝트에만 먹는다
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
    }

    // 다른 인증으로 바꿀 때 쓴다
    public void SetAuthService(IAuthService authService)
    {
        if (authService == null) return;

        _authService = authService;
        Current = null;
    }

    public async Task<AuthResult> LogIn(string email, string password)
    {
        email = Normalize(email);
        if (!EmailSpecification.IsSatisfiedBy(email)) return AuthResult.Fail(AuthFailReason.InvalidEmail);

        AuthResult result = await _authService.LogIn(email, password);
        if (!result.IsSuccess) return result;

        // 데이터를 받지 못하면 로그인도 하지 않은 것으로 되돌린다
        if (!await PlayerDataManager.Instance.Load(result.Account.Id))
        {
            await _authService.LogOut();
            return AuthResult.Fail(AuthFailReason.ServiceUnavailable);
        }

        await PlayLogManager.Instance.Load(result.Account.Id);
        Current = result.Account;
        return result;
    }

    public async Task<AuthResult> Register(string email, string password)
    {
        email = Normalize(email);
        if (!EmailSpecification.IsSatisfiedBy(email)) return AuthResult.Fail(AuthFailReason.InvalidEmail);
        if (!PasswordSpecification.IsSatisfiedBy(password)) return AuthResult.Fail(AuthFailReason.InvalidPassword);

        return await _authService.Register(email, password);
    }

    public async Task LogOut()
    {
        await PlayerDataManager.Instance.Save();
        PlayerDataManager.Instance.Clear();
        PlayLogManager.Instance.Clear();
        Current = null;
        await _authService.LogOut();
    }

    private static string Normalize(string email)
    {
        return email.Trim().ToLowerInvariant();
    }
}
