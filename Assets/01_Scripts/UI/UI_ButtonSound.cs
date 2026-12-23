using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 버튼에 포인터를 올리거나 버튼을 누르면 소리를 낸다. 새 버튼을 만들면 함께 붙인다
[RequireComponent(typeof(Button))]
public class UI_ButtonSound : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] private SfxType _hoverSound = SfxType.MainHover;
    [SerializeField] private SfxType _clickSound = SfxType.MainClick;

    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(() => SfxManager.Play(_clickSound));
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_button.IsInteractable()) SfxManager.Play(_hoverSound);
    }
}
