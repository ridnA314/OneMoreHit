using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 새로 시작하기 전에 확인하는 팝업. 확인하면 게임 데이터를 지우고 게임 씬을 처음부터 다시 연다
public class UI_RestartConfirm : MonoBehaviour
{
    [SerializeField] private GameObject _content;
    [SerializeField] private Button _cancelButton;
    [SerializeField] private Button _confirmButton;

    // 지우지 못했을 때 알린다
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private SfxType _failSound;
    [SerializeField] private string _gameSceneName = "GameScene";

    private bool _isWaiting;

    public bool IsOpen => _content.activeSelf;

    private void Awake()
    {
        _cancelButton.onClick.AddListener(Cancel);
        _confirmButton.onClick.AddListener(Restart);
        _content.SetActive(false);
    }

    public void Open()
    {
        SetWaiting(false);
        _messageText.text = string.Empty;
        _content.SetActive(true);
    }

    // 서버의 응답을 기다리는 동안에는 닫지 않는다
    public void Cancel()
    {
        if (!_isWaiting) _content.SetActive(false);
    }

    private async void Restart()
    {
        SetWaiting(true);
        _messageText.text = string.Empty;

        // 로그인하지 않았으면 저장된 데이터가 없으므로 씬만 다시 연다
        bool isRestarted = PlayerDataManager.Progress == null || await PlayerDataManager.Instance.Restart();

        // 기다리는 사이 씬이 바뀌었으면 그만둔다
        if (this == null) return;

        if (isRestarted)
        {
            SceneManager.LoadScene(_gameSceneName);
            return;
        }

        SetWaiting(false);
        SfxManager.Play(_failSound);
        _messageText.text = AuthText.GetFailMessage(AuthFailReason.ServiceUnavailable);
    }

    private void SetWaiting(bool isWaiting)
    {
        _isWaiting = isWaiting;
        _cancelButton.interactable = !isWaiting;
        _confirmButton.interactable = !isWaiting;
    }
}
