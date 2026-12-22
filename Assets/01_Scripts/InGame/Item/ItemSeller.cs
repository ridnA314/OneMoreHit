using UnityEngine;

// 아이템이 팔리면 판매가만큼 골드를 지급한다
public class ItemSeller : MonoBehaviour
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
        item.Sold += PayGold;
    }

    private void PayGold(Item item)
    {
        CurrencyManager.Instance?.Add(item.Data.Price);
    }
}
