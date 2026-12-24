using TMPro;
using UnityEngine;

// 팔린 아이템이 작아지며 사라지고, 이름 대신 판매가가 떠오르는 연출. 끝나면 아이템을 풀로 돌려보낸다
[RequireComponent(typeof(Item))]
[RequireComponent(typeof(ItemAppearEffect))]
public class ItemSellEffect : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private TextMeshPro _text;
    [SerializeField] private float _duration = 0.7f;
    [SerializeField] private float _riseHeight = 0.7f;

    // 전체 길이 중 아이템이 사라지는 구간의 비율
    private const float ShrinkRatio = 0.35f;

    private Item _item;
    private bool _isPlaying;
    private float _elapsed;
    private Vector3 _spriteScale;
    private Vector3 _textPosition;

    // 팔리기 전에 글자가 있던 자리
    private Transform _textParent;
    private Vector3 _textRestPosition;

    private void Awake()
    {
        _item = GetComponent<Item>();
        _textParent = _text.transform.parent;
        _textRestPosition = _text.transform.localPosition;
        _item.Initialized += ResetState;
    }

    private void OnEnable()
    {
        _item.Sold += Play;
    }

    private void OnDisable()
    {
        _item.Sold -= Play;
    }

    private void Update()
    {
        if (!_isPlaying) return;

        _elapsed += Time.deltaTime;
        float progress = _elapsed / _duration;
        if (progress >= 1f)
        {
            _item.Finish();
            return;
        }

        _spriteRenderer.transform.localScale = _spriteScale * (1f - Mathf.Clamp01(progress / ShrinkRatio));
        _text.transform.position = _textPosition + Vector3.up * (_riseHeight * progress);
        _text.alpha = 1f - progress * progress;
    }

    private void ResetState()
    {
        _isPlaying = false;
        _elapsed = 0f;
        _text.transform.SetParent(_textParent, false);
        _text.transform.localPosition = _textRestPosition;
    }

    private void Play(Item item)
    {
        // 솟아오르는 중에 팔려도 두 연출이 겹치지 않게 한다
        GetComponent<ItemAppearEffect>().Finish();
        SfxManager.Play(SfxType.ItemSell);

        // 아이템이 작아져도 글자 크기는 유지한다
        _text.transform.SetParent(_spriteRenderer.transform.parent, true);
        _text.text = $"+{item.Data.Price:N0}G";

        _spriteScale = _spriteRenderer.transform.localScale;
        _textPosition = _text.transform.position;
        _isPlaying = true;
    }
}
