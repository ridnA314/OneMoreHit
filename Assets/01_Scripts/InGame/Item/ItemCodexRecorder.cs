using UnityEngine;

// 보따리에서 아이템이 나오면 도감에 획득으로 기록한다
public class ItemCodexRecorder : MonoBehaviour
{
    [SerializeField] private ItemSpawner _itemSpawner;

    private void OnEnable()
    {
        _itemSpawner.Spawned += Record;
    }

    private void OnDisable()
    {
        _itemSpawner.Spawned -= Record;
    }

    private void Record(Item item)
    {
        CodexManager.Instance?.AddCount(item.Data.Id);
    }
}
