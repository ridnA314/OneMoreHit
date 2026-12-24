using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class LootyAttack : MonoBehaviour
{
    [SerializeField] private LayerMask _targetLayer;
    [SerializeField] private float _radius;

    // 공격 클립에서 망치가 닿는 시점과 맞춘다
    [SerializeField] private float _impactDelay = 0.1f;

    // 보따리처럼 클릭할 대상을 누른 클릭은 공격으로 치지 않는다
    [SerializeField] private ClickInteractor _clickInteractor;

    private Looty _looty;

    private Camera _camera;

    private IHittable _target;
    private ClickInfo _clickInfo;
    private int _pendingHitCount;
    private float _impactTime;

    public float ImpactDelay => _impactDelay;

    // 휘두르기 시작할 때 대상의 위치를 알린다
    public event Action<Vector2> OnAttack;

    private void Start()
    {
        _camera = Camera.main;
    }

    private void Update()
    {
        HandleImpact();
        HandleClick();
    }

    public void Initialize(Looty looty)
    {
        _looty = looty;
    }

    private void HandleImpact()
    {
        if (_pendingHitCount == 0 || Time.time < _impactTime) return;

        int hitCount = _pendingHitCount;
        _pendingHitCount = 0;
        for (int i = 0; i < hitCount && _target != null; i++)
        {
            _target.Hit(_clickInfo);
        }
    }

    private void HandleClick()
    {
        if (_camera == null) return;
        if (GameFlowManager.Instance != null && !GameFlowManager.Instance.IsPlaying) return;

        Pointer pointer = Pointer.current;
        Keyboard keyboard = Keyboard.current;
        if ((pointer == null || !pointer.press.wasReleasedThisFrame)
            && (keyboard == null || !keyboard.spaceKey.wasReleasedThisFrame))
        {
            return;
        }

        // 버튼 같은 UI를 누른 클릭은 공격으로 치지 않는다
        if (pointer != null && pointer.press.wasReleasedThisFrame
            && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (_clickInteractor != null && _clickInteractor.IsClickConsumed) return;

        Vector2? hitPosition = null;
        if (pointer != null) hitPosition = _camera.ScreenToWorldPoint(pointer.position.ReadValue());

        if (TryAttack(hitPosition)) PlayRecordManager.Instance?.AddClick();
    }

    // 가까이 있는 대상을 때린다. 닿는 대상이 없으면 false. 위치를 주지 않으면 대상의 가운데를 때린다
    public bool TryAttack(Vector2? hitPosition)
    {
        Collider2D hitCollider = Physics2D.OverlapCircle(transform.position, _radius, _targetLayer);
        if (hitCollider == null || !hitCollider.TryGetComponent(out IHittable target)) return false;

        // 때린 위치와 클릭 파워로 클릭 정보를 만들어 둔다
        Vector2 center = hitCollider.bounds.center;
        float damage = _looty.RollDamage(out bool isCritical, out bool isHoly);
        Swing(target, center, new ClickInfo(damage, hitPosition ?? center, ClickType.Manul, isCritical, isHoly));
        return true;
    }

    // 대상을 향해 망치를 휘두른다. 닿는 거리인지는 부르는 쪽이 확인한다
    public void Swing(IHittable target, Vector2 targetPosition, ClickInfo clickInfo)
    {
        _target = target;
        _clickInfo = clickInfo;
        _pendingHitCount++;

        // 이미 내려치는 중이면 모션을 다시 시작하지 않고 같은 타격에 합친다
        if (_pendingHitCount > 1) return;

        _impactTime = Time.time + _impactDelay;
        OnAttack?.Invoke(targetPosition);
    }
}
