using System;
using UnityEngine;

// 표적 위로 떨어지는 운석. 표적 표시부터 폭발, 잔불까지 한 번에 재생하고 스스로 사라진다
[RequireComponent(typeof(Animator))]
public class Meteor : MonoBehaviour
{
    // Maou_MeteorFX: 32fps, 48장 중 18번에서 땅에 닿는다
    private const float FrameRate = 32f;
    private const float HitTime = 18f / FrameRate;
    private const float Duration = 48f / FrameRate;

    // 배율이 1일 때 바닥 표적의 반지름
    private const float ArtRadius = 1.05f;

    private Looty _looty;
    private float _damage;
    private float _radius;
    private Action _landed;

    private float _elapsed;
    private bool _hasLanded;

    private void Update()
    {
        _elapsed += Time.deltaTime;
        if (!_hasLanded && _elapsed >= HitTime) Land();
        if (_elapsed >= Duration) Destroy(gameObject);
    }

    public void Fall(Looty looty, float damage, float radius, Action landed)
    {
        _looty = looty;
        _damage = damage;
        _radius = radius;
        _landed = landed;
        transform.localScale = Vector3.one * (radius / ArtRadius);
    }

    private void Land()
    {
        _hasLanded = true;
        _landed?.Invoke();
        if (GroundArea.Contains(transform.position, _radius, _looty.GroundPosition))
        {
            _looty.TakeDamage(_damage, transform.position);
        }
    }
}
