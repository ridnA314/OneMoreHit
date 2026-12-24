using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// 포인터 아래의 IClickable을 클릭한다. 공격보다 먼저 실행되어, 같은 클릭이 공격으로도 처리되지 않게 한다
[DefaultExecutionOrder(-10)]
public class ClickInteractor : MonoBehaviour
{
    private Camera _camera;
    private int _consumedFrame = -1;

    public bool IsClickConsumed => _consumedFrame == Time.frameCount;

    private void Start()
    {
        _camera = Camera.main;
    }

    private void Update()
    {
        // 마왕을 부르는 연출 중에는 필드를 건드리지 못한다
        if (GameFlowManager.Instance != null && GameFlowManager.Instance.CurrentState == GameState.BossCall) return;

        Pointer pointer = Pointer.current;
        if (_camera == null || pointer == null || !pointer.press.wasReleasedThisFrame) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        Vector2 worldPosition = _camera.ScreenToWorldPoint(pointer.position.ReadValue());
        if (!TryFindFrontmost(worldPosition, out IClickable clickable)) return;

        _consumedFrame = Time.frameCount;
        clickable.Click();
        PlayRecordManager.Instance?.AddClick();
    }

    // 겹쳐 있으면 화면에서 가장 앞(아래쪽)에 있는 대상을 고른다
    private static bool TryFindFrontmost(Vector2 worldPosition, out IClickable frontmost)
    {
        frontmost = null;
        float lowestY = float.PositiveInfinity;
        foreach (Collider2D hitCollider in Physics2D.OverlapPointAll(worldPosition))
        {
            float y = hitCollider.transform.position.y;
            if (y >= lowestY || !hitCollider.TryGetComponent(out IClickable clickable)) continue;

            frontmost = clickable;
            lowestY = y;
        }

        return frontmost != null;
    }
}
