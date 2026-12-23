using System;
using System.Collections;
using UnityEngine;

// 보따리가 열리면 그 등급의 아이템 하나를 보따리 자리에 생성한다
public class ItemSpawner : MonoBehaviour
{
    [SerializeField] private BundleSpawner _bundleSpawner;
    [SerializeField] private Item _itemPrefab;
    [SerializeField] private ItemTableSO _localItemTable;
    [SerializeField] private ItemSpriteTableSO _spriteTable;

    // 보따리가 부풀어 터지는 시점과 맞춘다
    [SerializeField] private float _spawnDelay = 0.26f;

    private IItemTable _itemTable;

    public event Action<Item> Spawned;

    private void Awake()
    {
        _itemTable ??= PlayerDataManager.GameData ?? (IItemTable)_localItemTable;
    }

    private void OnEnable()
    {
        _bundleSpawner.Spawned += Register;
    }

    private void OnDisable()
    {
        _bundleSpawner.Spawned -= Register;
    }

    // 플레이 중에 테이블을 교체할 때 쓴다
    public void SetItemTable(IItemTable itemTable)
    {
        if (itemTable == null) return;

        _itemTable = itemTable;
    }

    private void Register(Bundle bundle)
    {
        bundle.Opened += SpawnItem;
    }

    private void SpawnItem(Bundle bundle)
    {
        // 보상은 여는 순간 한 번만 정한다
        if (!ItemPicker.TryPick(_itemTable.Items, bundle.Grade, out ItemData data))
        {
            Debug.LogWarning($"ItemSpawner: {bundle.Grade} 등급의 아이템이 없습니다.");
            return;
        }

        // 판매가 강화는 아이템이 나오는 순간의 레벨로 정해진다
        data.Price = Mathf.RoundToInt(data.Price * (1f + UpgradeManager.GetBonus(UpgradeEffect.ItemValue, data.Grade)));

        StartCoroutine(SpawnRoutine(data, bundle.transform.position));
    }

    private IEnumerator SpawnRoutine(ItemData data, Vector3 position)
    {
        yield return new WaitForSeconds(_spawnDelay);

        if (!_spriteTable.TryGetSprite(data.Id, out Sprite sprite))
        {
            Debug.LogWarning($"ItemSpawner: {data.Id}의 스프라이트가 없습니다.");
        }

        Item item = Instantiate(_itemPrefab, position, Quaternion.identity);
        item.Initialize(data, sprite);
        Spawned?.Invoke(item);
    }
}
