using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 마왕을 쓰러뜨리면 뜨는 결과 화면. 클리어 시간과 모든 회차를 더한 기록을 보여 준다
public class UI_GameClearScreen : MonoBehaviour
{
    [SerializeField] private GameObject _content;
    [SerializeField] private TextMeshProUGUI _clearTimeText;
    [SerializeField] private TextMeshProUGUI _runText;
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _upgradeText;
    [SerializeField] private TextMeshProUGUI _clickText;
    [SerializeField] private Button _titleButton;
    [SerializeField] private string _titleSceneName = "TitleScene";

    // 마왕이 쓰러지는 연출이 끝나는 시점과 맞춘다
    [SerializeField] private float _openDelay = 1.4f;

    private void Awake()
    {
        _titleButton.onClick.AddListener(GoToTitle);
        _content.SetActive(false);
    }

    private void Start()
    {
        GameFlowManager.Instance.StateChanged += OnStateChanged;
    }

    private void OnDestroy()
    {
        // 다음 씬의 배경음악과 겹치지 않게 한다
        SfxManager.Stop(SfxType.GameClear);
        if (GameFlowManager.Instance != null) GameFlowManager.Instance.StateChanged -= OnStateChanged;
    }

    private void OnStateChanged(GameState previous, GameState next)
    {
        if (next == GameState.GameClear) StartCoroutine(OpenRoutine());
    }

    private IEnumerator OpenRoutine()
    {
        yield return new WaitForSeconds(_openDelay);

        _clearTimeText.text = ResultText.GetTime(GameFlowManager.Instance.ClearTime);
        _runText.text = ResultText.GetRun(PlayRecordManager.Instance.RunCount);
        _goldText.text = ResultText.GetCount(CurrencyManager.Instance.AccumulatedGold) + " G";
        _upgradeText.text = ResultText.GetCount(UpgradeManager.Instance.TotalPurchaseCount) + "회";
        _clickText.text = ResultText.GetCount(PlayRecordManager.Instance.TotalClicks) + "회";
        _content.SetActive(true);
        SfxManager.Play(SfxType.GameClear);
    }

    private void GoToTitle()
    {
        SceneManager.LoadScene(_titleSceneName);
    }
}
