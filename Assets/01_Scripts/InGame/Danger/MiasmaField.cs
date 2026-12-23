using UnityEngine;

// 위험해질수록 평화로운 배경 위에 겹친 마기 배경을 점점 드러낸다
[RequireComponent(typeof(SpriteRenderer))]
public class MiasmaField : MonoBehaviour
{
    [SerializeField] private DangerMeter _dangerMeter;

    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        float progress = _dangerMeter.ImminentProgress;
        _spriteRenderer.enabled = progress > 0f;
        _spriteRenderer.color = new Color(1f, 1f, 1f, progress);
    }
}
