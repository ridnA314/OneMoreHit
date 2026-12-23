using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// 훑기 스킬을 배우면 누르지 않고 포인터가 지나가기만 해도 마몽을 때리고, 보따리를 열고, 아이템을 판다.
// 빠르게 움직여도 놓치지 않게 지난 위치에서 지금 위치까지 선을 그어 판정한다. 마왕전에서는 쓰지 않는다
public class SweepInteractor : MonoBehaviour
{
    [SerializeField] private LootyAttack _lootyAttack;

    private Camera _camera;
    private Vector2 _previousPosition;
    private bool _hasPrevious;
    private bool _canAttack;
    private bool _canOpen;
    private bool _canSell;

    private void Start()
    {
        _camera = Camera.main;
        _canAttack = SkillManager.IsLearned(SkillType.SweepAttack);
        _canOpen = SkillManager.IsLearned(SkillType.SweepOpen);
        _canSell = SkillManager.IsLearned(SkillType.SweepSell);
        enabled = _canAttack || _canOpen || _canSell;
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
            && GameFlowManager.Instance != null && GameFlowManager.Instance.IsPlaying && !GameFlowManager.Instance.IsBossBattle
            && (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject());
    }

    // 지나간 순서대로 처리한다
    private void Sweep(Vector2 from, Vector2 to)
    {
        foreach (RaycastHit2D hit in Physics2D.LinecastAll(from, to))
        {
            if (_canOpen && hit.collider.TryGetComponent(out Bundle bundle)) bundle.Open();
            else if (_canSell && hit.collider.TryGetComponent(out Item item)) item.Sell();
            else if (_canAttack && IsEntering(hit.collider, from)) _lootyAttack.TryAttack(hit.point);
        }
    }

    // 마몽 위에서 움직이는 동안 매 프레임 때리지 않도록 밖에서 들어올 때만 한 번 센다
    private static bool IsEntering(Collider2D target, Vector2 from)
    {
        return target.TryGetComponent(out Mamong _) && !target.OverlapPoint(from);
    }
}
