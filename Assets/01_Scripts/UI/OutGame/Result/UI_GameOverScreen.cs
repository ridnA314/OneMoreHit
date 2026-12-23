using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 마왕에게 지면 뜨는 결과 화면. 환생하거나 게임을 끝낸다
public class UI_GameOverScreen : MonoBehaviour
{
    [SerializeField] private GameObject _content;
    [SerializeField] private Mawang _mawang;
    [SerializeField] private TextMeshProUGUI _runText;
    [SerializeField] private TextMeshProUGUI _bossHealthText;
    [SerializeField] private TextMeshProUGUI _rebirthPointText;
    [SerializeField] private Button _rebirthButton;
    [SerializeField] private Button _quitButton;
    [SerializeField] private string _rebirthSceneName = "RebirthScene";

    // 웹 빌드는 스스로 끌 수 없어 타이틀로 돌아간다
    [SerializeField] private string _titleSceneName = "TitleScene";

    // 환생 포인트 지급 기준이 정해지면 이번에 받은 포인트를 보여 준다
    private const string UndecidedText = "-";

    private void Awake()
    {
        _rebirthButton.onClick.AddListener(Rebirth);
        _quitButton.onClick.AddListener(Quit);
        _content.SetActive(false);
    }

    private void Start()
    {
        GameFlowManager.Instance.StateChanged += OnStateChanged;
    }

    private void OnDestroy()
    {
        if (GameFlowManager.Instance != null) GameFlowManager.Instance.StateChanged -= OnStateChanged;
    }

    private void OnStateChanged(GameState previous, GameState next)
    {
        if (next == GameState.GameOver) Open();
    }

    private void Open()
    {
        _runText.text = ResultText.GetRun(PlayRecordManager.Instance.RunCount);
        _bossHealthText.text = ResultText.GetCount(Mathf.CeilToInt(_mawang.CurrentHealth)) + " / "
            + ResultText.GetCount(Mathf.CeilToInt(_mawang.MaxHealth));
        _rebirthPointText.text = UndecidedText;
        _content.SetActive(true);
    }

    private void Rebirth()
    {
        // 환생 씬은 아직 없다. 같은 이름으로 만들어 Build Settings에 넣으면 이어진다
        if (!Application.CanStreamedLevelBeLoaded(_rebirthSceneName))
        {
            Debug.LogWarning($"UI_GameOverScreen: Build Settings에 {_rebirthSceneName}이 없습니다.");
            return;
        }

        SceneManager.LoadScene(_rebirthSceneName);
    }

    private void Quit()
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            SceneManager.LoadScene(_titleSceneName);
            return;
        }

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
