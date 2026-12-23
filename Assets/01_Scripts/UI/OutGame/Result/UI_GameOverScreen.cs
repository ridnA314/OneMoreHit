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
        // 다음 씬의 배경음악과 겹치지 않게 한다
        SfxManager.Stop(SfxType.GameOver);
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

        int earnedPoint = RebirthManager.Instance == null ? 0 : RebirthManager.Instance.EarnedPoint;
        _rebirthPointText.text = "+" + ResultText.GetCount(earnedPoint);
        _content.SetActive(true);
        SfxManager.Play(SfxType.GameOver);
    }

    private void Rebirth()
    {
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
