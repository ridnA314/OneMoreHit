using System;
using UnityEngine;
using UnityEngine.EventSystems;

// 스킬 트리를 마우스 휠로 확대·축소하고 끌어서 옮긴다. 노드 위에서 끌거나 굴려도 이벤트가 여기까지 올라온다
public class UI_SkillTreeViewport : MonoBehaviour, IScrollHandler, IBeginDragHandler, IDragHandler
{
    // 앵커와 피벗이 모두 가운데여야 한다
    [SerializeField] private RectTransform _content;
    [SerializeField] private float _minZoom = 0.45f;
    [SerializeField] private float _maxZoom = 1.5f;

    // 휠 한 칸에 바뀌는 배율
    [SerializeField] private float _zoomStep = 1.15f;

    // 트리가 영역보다 작아도 이만큼은 옮길 수 있다
    [SerializeField] private float _panMargin = 200f;

    private Vector2 _lastPointer;

    private RectTransform Viewport => (RectTransform)transform;

    public event Action Moved;

    // 트리 전체가 보이는 배율로 가운데에 놓는다
    public void Fit()
    {
        Vector2 view = Viewport.rect.size;
        Vector2 size = _content.rect.size;
        float zoom = Mathf.Min(view.x / size.x, view.y / size.y, 1f);
        _content.localScale = Vector3.one * Mathf.Max(zoom, _minZoom);
        MoveTo(Vector2.zero);
    }

    public void OnScroll(PointerEventData eventData)
    {
        if (!TryGetPointer(eventData, eventData.position, out Vector2 pointer)) return;

        // 휠 한 칸의 크기는 기기마다 달라 방향과 최대 한 칸만 쓴다
        float notch = Mathf.Clamp(eventData.scrollDelta.y, -1f, 1f);
        float zoom = _content.localScale.x;
        float nextZoom = Mathf.Clamp(zoom * Mathf.Pow(_zoomStep, notch), _minZoom, _maxZoom);
        _content.localScale = Vector3.one * nextZoom;

        // 포인터 아래에 있던 곳이 그대로 포인터 아래에 남게 한다
        MoveTo(pointer - (pointer - _content.anchoredPosition) * (nextZoom / zoom));
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // 끌기로 인정되기 전에 움직인 거리도 옮긴다
        TryGetPointer(eventData, eventData.pressPosition, out _lastPointer);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!TryGetPointer(eventData, eventData.position, out Vector2 pointer)) return;

        MoveTo(_content.anchoredPosition + pointer - _lastPointer);
        _lastPointer = pointer;
    }

    private void MoveTo(Vector2 position)
    {
        Vector2 overflow = (_content.rect.size * _content.localScale.x - Viewport.rect.size) / 2f;
        Vector2 limit = Vector2.Max(overflow, Vector2.zero) + Vector2.one * _panMargin;
        _content.anchoredPosition = new Vector2(
            Mathf.Clamp(position.x, -limit.x, limit.x),
            Mathf.Clamp(position.y, -limit.y, limit.y));
        Moved?.Invoke();
    }

    // 화면 위치를 영역 가운데가 원점인 위치로 바꾼다
    private bool TryGetPointer(PointerEventData eventData, Vector2 screenPosition, out Vector2 pointer)
    {
        bool isInside = RectTransformUtility.ScreenPointToLocalPointInRectangle(
            Viewport, screenPosition, eventData.enterEventCamera, out pointer);
        pointer -= Viewport.rect.center;
        return isInside;
    }
}
