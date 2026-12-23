using UnityEngine;

// 배운 스킬만큼 요정을 불러낸다. 요정을 자식으로 두어 마왕전에서 함께 사라진다
public class FairySpawner : MonoBehaviour
{
    [SerializeField] private Mamong _mamong;
    [SerializeField] private Fairy _fairyPrefab;

    // 요정의 날갯짓을 배우기 전에 때리는 간격(초)
    public const float DefaultInterval = 3f;

    private void Start()
    {
        int count = Mathf.RoundToInt(SkillManager.GetValue(SkillType.FairyCount));
        float interval = SkillManager.IsLearned(SkillType.FairySpeed)
            ? SkillManager.GetValue(SkillType.FairySpeed)
            : DefaultInterval;

        for (int i = 0; i < count; i++)
        {
            Instantiate(_fairyPrefab, transform).Initialize(_mamong, i, count, interval);
        }
    }
}
