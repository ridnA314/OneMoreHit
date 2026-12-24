using UnityEngine;
using UnityEngine.UI;

// 남은 파밍을 건너뛰고 바로 마왕전으로 넘어가는 마왕 호출 버튼
[RequireComponent(typeof(Button))]
public class UI_BossCallButton : MonoBehaviour
{
    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(Call);
    }

    private void Call()
    {
        if (!GameFlowManager.Instance.IsPlaying) return;

        _button.interactable = false;
        GameFlowManager.Instance.CallBoss();
    }
}
