using UnityEngine;

// 아이템이 팔리면 도감에 획득으로 기록한다
public class ItemCodexRecorder : MonoBehaviour
{
    [SerializeField] private ItemSpawner _itemSpawner;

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
        item.Sold += Record;
    }

    private void Record(Item item)
    {
        CodexManager.Instance?.AddCount(item.Data.Id);
    }
}
