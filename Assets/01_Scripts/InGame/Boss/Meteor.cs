using System;
using UnityEngine;

// 표적 위로 떨어지는 운석. 표적 표시부터 폭발, 잔불까지 한 번에 재생하고 스스로 사라진다
[RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
public class Meteor : MonoBehaviour
{
    // Maou_MeteorFX: 32fps, 48장 중 18번에서 땅에 닿는다
    private const float FrameRate = 32f;
    private const float HitTime = 18f / FrameRate;
    private const float Duration = 48f / FrameRate;

    // 배율이 1일 때 바닥 표적의 반지름
    private const float ArtRadius = 1.05f;

    private MawangController _boss;
    private float _damage;
    private float _radius;
    private Action _landed;

    private float _elapsed;
    private bool _hasLanded;

    private SpriteRenderer _spriteRenderer;
    private int _frontLayer;
    private int _frontOrder;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _frontLayer = _spriteRenderer.sortingLayerID;
        _frontOrder = _spriteRenderer.sortingOrder;
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;
        if (!_hasLanded && _elapsed >= HitTime) Land();
        if (_elapsed >= Duration) Destroy(gameObject);
    }

    // 마왕이 이번 프레임에 움직이고 순서를 정한 뒤에 맞춘다
    private void LateUpdate()
    {
        SortWithBoss();
    }

    public void Fall(MawangController boss, float damage, float radius, Action landed)
    {
        _boss = boss;
        _damage = damage;
        _radius = radius;
        _landed = landed;
        transform.localScale = Vector3.one * (radius / ArtRadius);
    }

    private void Land()
    {
        _hasLanded = true;
        _landed?.Invoke();

        Looty looty = _boss.Looty;
        if (GroundArea.Contains(transform.position, _radius, looty.GroundPosition))
        {
            looty.TakeDamage(_damage, transform.position);
        }
    }

    // 평소에는 프리팹에 적힌 순서대로 모두의 앞에 그리고, 마왕의 발 뒤에 떨어지면 마왕 바로 뒤에 그린다
    private void SortWithBoss()
    {
        bool isBehind = _boss.IsBehind(transform.position);
        _spriteRenderer.sortingLayerID = isBehind ? _boss.SpriteRenderer.sortingLayerID : _frontLayer;
        _spriteRenderer.sortingOrder = isBehind ? _boss.SpriteRenderer.sortingOrder - 1 : _frontOrder;
    }
}
