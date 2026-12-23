using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// 훑기 스킬을 배우면 누르지 않고 포인터가 지나가기만 해도 보따리를 열고 아이템을 판다.
// 빠르게 움직여도 놓치지 않게 지난 위치에서 지금 위치까지 선을 그어 판정한다
public class SweepInteractor : MonoBehaviour
{
    private Camera _camera;
    private Vector2 _previousPosition;
    private bool _hasPrevious;
    private bool _canOpen;
    private bool _canSell;

    private void Start()
    {
        _camera = Camera.main;
        _canOpen = SkillManager.IsLearned(SkillType.SweepOpen);
        _canSell = SkillManager.IsLearned(SkillType.SweepSell);
        enabled = _canOpen || _canSell;
    }

    private void Update()
    {
        if (!CanSweep())
        {
            // 메뉴를 닫은 뒤 그사이 움직인 거리를 한꺼번에 훑지 않게 한다
            _hasPrevious = false;
            return;
        }

        Vector2 position = _camera.ScreenToWorldPoint(Pointer.current.position.ReadValue());
        if (_hasPrevious && position != _previousPosition) Sweep(_previousPosition, position);

        _previousPosition = position;
        _hasPrevious = true;
    }

    private bool CanSweep()
    {
        return _camera != null && Pointer.current != null
            && GameFlowManager.Instance != null && GameFlowManager.Instance.IsPlaying
            && (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject());
    }

    // 지나간 순서대로 처리한다
    private void Sweep(Vector2 from, Vector2 to)
    {
        foreach (RaycastHit2D hit in Physics2D.LinecastAll(from, to))
        {
            if (_canOpen && hit.collider.TryGetComponent(out Bundle bundle)) bundle.Open();
            else if (_canSell && hit.collider.TryGetComponent(out Item item)) item.Sell();
        }
    }
}
