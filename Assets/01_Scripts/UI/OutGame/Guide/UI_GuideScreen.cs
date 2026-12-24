using UnityEngine;
using UnityEngine.UI;

// 게임에 처음 들어온 계정에 기본 조작과 플레이 방법을 알리는 화면. 확인을 누르면 게임이 시작된다
public class UI_GuideScreen : MonoBehaviour
{
    [SerializeField] private GameObject _content;
    [SerializeField] private Button _confirmButton;

    private void Awake()
    {
        _confirmButton.onClick.AddListener(Confirm);
        _content.SetActive(PlayerDataManager.NeedsGuide);
    }

    private void Confirm()
    {
        _content.SetActive(false);
        PlayerDataManager.Instance.ConfirmGuide();
        GameFlowManager.Instance.StartGame();
    }
}
