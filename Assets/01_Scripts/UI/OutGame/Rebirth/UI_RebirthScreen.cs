using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 환생 화면의 아래쪽. 남은 환생 포인트를 보여 주고, 버튼을 누르면 새 회차를 시작한다
public class UI_RebirthScreen : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _pointText;
    [SerializeField] private Button _rebirthButton;
    [SerializeField] private string _gameSceneName = "GameScene";

    private void Awake()
    {
        _rebirthButton.onClick.AddListener(Rebirth);
    }

    private void OnEnable()
    {
        CurrencyManager.Instance.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        if (CurrencyManager.Instance != null) CurrencyManager.Instance.Changed -= Refresh;
    }

    private void Refresh()
    {
        _pointText.text = ResultText.GetCount(CurrencyManager.Instance.SkillPoint);
    }

    private void Rebirth()
    {
        // 두 번 눌러 회차가 두 번 넘어가지 않게 한다
        _rebirthButton.interactable = false;
        SfxManager.Play(SfxType.Rebirth);
        RebirthManager.Instance.StartNextRun();
        SceneManager.LoadScene(_gameSceneName);
    }
}
