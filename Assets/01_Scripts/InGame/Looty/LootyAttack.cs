using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class LootyAttack : MonoBehaviour
{
    [SerializeField] private LayerMask _targetLayer;
    [SerializeField] private float _radius;

    private Looty _looty;

    private Camera _camera;

    public event Action OnAttack;

    private void Start()
    {
        _camera = Camera.main;
    }

    private void Update()
    {
        HandleClick();
    }

    public void Initialize(Looty looty)
    {
        _looty = looty;
    }

    private void HandleClick()
    {
        if (_camera == null) return;

        Pointer pointer = Pointer.current;
        Keyboard keyboard = Keyboard.current;
        if ((pointer == null || !pointer.press.wasReleasedThisFrame)
            && (keyboard == null || !keyboard.spaceKey.wasReleasedThisFrame))
        {
            return;
        }

        // Detect target Collider in nearby
        Collider2D hitCollider = Physics2D.OverlapCircle(transform.position, _radius, _targetLayer);
        if (hitCollider == null)
        {
            return;
        }

        // Check Capybara and attack it
        if (hitCollider.TryGetComponent(out Mamong mamong))
        {
            Vector2 screenPosition = pointer.position.ReadValue();
            Vector2 worldPosition = _camera.ScreenToWorldPoint(screenPosition);

            // 누른 위치와 클릭 파워로 클릭 정보를 만들어 넘긴다
            ClickInfo clickInfo = new ClickInfo(_looty.AttackPower, worldPosition, ClickType.Manul);
            mamong.Hit(clickInfo);

            OnAttack?.Invoke();
        }
    }
}