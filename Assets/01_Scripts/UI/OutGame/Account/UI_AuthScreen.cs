using UnityEngine;
using UnityEngine.SceneManagement;

// 타이틀의 계정 화면. 로그인 창과 회원가입 창 중 하나만 보이고, 로그인하면 게임 씬으로, 환생하다가 껐으면 환생 씬으로 넘어간다.
// 플레이 기록을 제공할지 아직 답하지 않은 계정에는 넘어가기 전에 묻는다
public class UI_AuthScreen : MonoBehaviour
{
    [SerializeField] private UI_AuthForm _logInForm;
    [SerializeField] private UI_AuthForm _signUpForm;
    [SerializeField] private UI_PlayLogConsentScreen _consentScreen;
    [SerializeField] private string _nextSceneName = "GameScene";
    [SerializeField] private string _rebirthSceneName = "RebirthScene";

    private void Start()
    {
        _logInForm.SwitchClicked += ShowSignUp;
        _logInForm.Submitted += LogIn;
        _signUpForm.SwitchClicked += ShowLogIn;
        _signUpForm.Submitted += SignUp;
        _consentScreen.Answered += EnterGame;

        ShowLogIn();
    }

    private void ShowLogIn()
    {
        ShowLogIn(string.Empty, string.Empty);
    }

    private void ShowLogIn(string email, string notice)
    {
        _signUpForm.Close();
        _logInForm.Open(email, notice);
    }

    private void ShowSignUp()
    {
        _logInForm.Close();
        _signUpForm.Open(string.Empty, string.Empty);
    }

    private async void LogIn()
    {
        // 응답을 기다리는 동안 두 번 제출하지 못하게 막는다
        _logInForm.SetInteractable(false);
        AuthResult result = await AccountManager.Instance.LogIn(_logInForm.Email, _logInForm.Password);

        // 기다리는 사이 씬이 바뀌었으면 그만둔다
        if (this == null) return;

        if (result.IsSuccess)
        {
            SfxManager.Play(SfxType.LogInSuccess);
            if (PlayLogManager.Instance.NeedsAnswer) _consentScreen.Open();
            else EnterGame();
            return;
        }

        _logInForm.SetInteractable(true);
        _logInForm.ShowFail(result.FailReason.Value);
    }

    private void EnterGame()
    {
        SceneManager.LoadScene(PlayerDataManager.Progress.IsRebirthing ? _rebirthSceneName : _nextSceneName);
    }

    private async void SignUp()
    {
        _signUpForm.SetInteractable(false);
        AuthResult result = await AccountManager.Instance.Register(_signUpForm.Email, _signUpForm.Password);
        if (this == null) return;

        if (result.IsSuccess)
        {
            SfxManager.Play(SfxType.SignUpSuccess);
            ShowLogIn(result.Account.Email, AuthText.SignedUp);
            return;
        }

        _signUpForm.SetInteractable(true);
        _signUpForm.ShowFail(result.FailReason.Value);
    }
}
