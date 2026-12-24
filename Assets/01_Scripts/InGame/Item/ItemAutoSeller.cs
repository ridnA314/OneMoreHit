using System.Collections;
using UnityEngine;

// 자동 판매 스킬을 배우면 필드에 놓인 아이템을 잠시 뒤 저절로 판다
public class ItemAutoSeller : MonoBehaviour
{
    [SerializeField] private ItemSpawner _itemSpawner;

    // 무엇이 나왔는지 볼 수 있을 만큼 기다린다
    [SerializeField] private float _delay = 1f;

    private void OnEnable()
    {
        _itemSpawner.Spawned += Register;
    }

    private void OnDisable()
    {
        _itemSpawner.Spawned -= Register;
    }

    private void Register(Item item)
    {
        if (SkillManager.IsLearned(SkillType.AutoSell)) StartCoroutine(SellAfterDelay(item));
    }

    private IEnumerator SellAfterDelay(Item item)
    {
        int useCount = item.UseCount;
        yield return new WaitForSeconds(_delay);

        // 강화나 도감 화면을 연 동안에는 기다린다
        yield return new WaitUntil(() => GameFlowManager.Instance.IsPlaying);

        // 그사이 직접 팔았으면 이미 사라졌거나 다른 아이템으로 다시 나왔을 수 있다
        if (item != null && item.UseCount == useCount) item.Sell();
    }
}
