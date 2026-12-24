using System.Globalization;
using UnityEngine;

// 정해 둔 영역의 랜덤한 위치에 피해량을 띄운다. 치명타는 크게, 신성 공격은 다른 색으로 띄운다
public class DamageTextSpawner : MonoBehaviour
{
    [SerializeField] private DamageText _textPrefab;

    // 피해량이 나타나는 영역(이 오브젝트 기준)
    [SerializeField] private Rect _area = new Rect(-0.5f, 0f, 1f, 1f);
    [SerializeField] private Color _color = Color.white;
    [SerializeField] private Color _criticalColor = new Color(1f, 0.55f, 0.15f);
    [SerializeField] private Color _holyColor = new Color(0.55f, 0.95f, 1f);
    [SerializeField] private float _criticalScale = 1.6f;

    private PrefabPool<DamageText> _texts;

    private void Awake()
    {
        _texts = new PrefabPool<DamageText>(_textPrefab);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(_area.center, _area.size);
    }

    public void Show(double damage, bool isCritical = false, bool isHoly = false)
    {
        string message = damage.ToString("0.#", CultureInfo.InvariantCulture) + (isCritical ? "!" : "");
        Color color = isCritical ? _criticalColor : _color;
        Spawn(message, isHoly ? _holyColor : color, isCritical ? _criticalScale : 1f);
    }

    // 피해량 대신 짧은 글을 띄운다
    public void ShowMessage(string message, Color color)
    {
        Spawn(message, color, 1f);
    }

    private void Spawn(string message, Color color, float scale)
    {
        Vector2 position = new Vector2(Random.Range(_area.xMin, _area.xMax), Random.Range(_area.yMin, _area.yMax));
        _texts.Get(transform.TransformPoint(position)).Show(message, color, scale);
    }
}
