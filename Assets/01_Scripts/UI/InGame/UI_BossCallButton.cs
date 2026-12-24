using UnityEngine;
using UnityEngine.UI;

// 남은 파밍을 건너뛰고 바로 마왕전으로 넘어가는 마왕 호출 버튼. 확인 팝업에서 확인해야 부른다
[RequireComponent(typeof(Button))]
public class UI_BossCallButton : MonoBehaviour
{
    [SerializeField] private UI_BossCallConfirm _confirm;

    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(_confirm.Open);
        _confirm.Confirmed += Call;
    }

    private void Call()
    {
        _button.interactable = false;
        GameFlowManager.Instance.CallBoss();
    }
}
