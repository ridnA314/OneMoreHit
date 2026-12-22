using UnityEngine;
using UnityEngine.InputSystem;

public class Clicker : MonoBehaviour
{
    private Camera _camera;

    private void Start()
    {
        _camera = Camera.main;
    }

    private void Update()
    {
        HandleClick();
    }

    private void HandleClick()
    {
        if (_camera == null) return;

        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasReleasedThisFrame)
        {
            return;
        }

        Vector2 screenPosition = pointer.position.ReadValue();
        Vector2 worldPosition = _camera.ScreenToWorldPoint(screenPosition);

        // Detect Collider
        Collider2D hitCollider = Physics2D.OverlapPoint(worldPosition);
        if (hitCollider == null)
        {
            return;
        }

        // Check Capybara and attack it
        if (hitCollider.TryGetComponent(out Mamong mamong))
        {
            // 누른 위치와 클릭 파워로 클릭 정보를 만들어 넘긴다
            //ClickInfo clickInfo = new ClickInfo(UpgradeManager.Instance.ClickPower, worldPosition, ClickType.Manul);
            //mamong.Hit(clickInfo);
        }
    }
}