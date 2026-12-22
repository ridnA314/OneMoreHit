using UnityEngine;

// 필드에 놓인 보따리 하나. 등급에 맞는 스프라이트를 보여 준다
public class Bundle : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;

    public BundleGrade Grade { get; private set; }

    public void Initialize(BundleGrade grade, Sprite sprite)
    {
        Grade = grade;

        // 스프라이트가 없으면 프리팹의 기본 스프라이트를 그대로 쓴다
        if (sprite != null) _spriteRenderer.sprite = sprite;
    }
}
