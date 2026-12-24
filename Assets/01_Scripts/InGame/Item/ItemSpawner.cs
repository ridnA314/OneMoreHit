using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 보따리가 열리면 그 등급의 아이템을 보따리 자리에 생성한다. 여러 개가 나오면 둘레에 흩어 놓는다
public class ItemSpawner : MonoBehaviour
{
    [SerializeField] private BundleSpawner _bundleSpawner;
    [SerializeField] private Item _itemPrefab;
    [SerializeField] private ItemTableSO _localItemTable;
    [SerializeField] private ItemSpriteTableSO _spriteTable;

    // 보따리가 부풀어 터지는 시점과 맞춘다
    [SerializeField] private float _spawnDelay = 0.26f;

    // 여러 개가 나올 때 보따리에서 떨어지는 거리. 서로 겹쳐 눌리지 않을 만큼 띄운다
    [SerializeField] private Vector2 _scatterRadius = new Vector2(1.4f, 1.05f);

    // 아이템 이름이 같은 높이에 나란히 놓여 겹치지 않도록 둘레를 살짝 돌려 놓는다(도)
    private const float ScatterTilt = 15f;

    // 신성 보따리에서 나온 아이템의 판매가 배수
    private const float HolyPriceMultiplier = 2f;

    private IItemTable _itemTable;
    private PrefabPool<Item> _items;

    public event Action<Item> Spawned;

    private void Awake()
    {
        _itemTable ??= PlayerDataManager.GameData ?? (IItemTable)_localItemTable;
        _items = new PrefabPool<Item>(_itemPrefab);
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
        bundle.Opened += SpawnItems;
    }

    private void SpawnItems(Bundle bundle)
    {
        // 보상은 여는 순간 한 번만 정한다. 여러 개면 하나씩 따로 뽑는다
        int count = 1 + Mathf.RoundToInt(UpgradeManager.GetBonus(UpgradeEffect.ItemCount));
        List<ItemData> rewards = new List<ItemData>(count);
        for (int i = 0; i < count; i++)
        {
            if (!ItemPicker.TryPick(_itemTable.Items, bundle.Grade, out ItemData data))
            {
                Debug.LogWarning($"ItemSpawner: {bundle.Grade} 등급의 아이템이 없습니다.");
                return;
            }

            // 판매가 강화는 아이템이 나오는 순간의 레벨로 정해진다
            float bonus = UpgradeManager.GetBonus(UpgradeEffect.ItemValue, data.Grade)
                + SkillManager.GetValue(SkillType.ItemValue);
            float multiplier = (1f + bonus) * (bundle.IsHoly ? HolyPriceMultiplier : 1f);
            data.Price = Mathf.RoundToInt(data.Price * multiplier);
            rewards.Add(data);
        }

        StartCoroutine(SpawnRoutine(rewards, bundle.transform.position, bundle.IsHoly));
    }

    private IEnumerator SpawnRoutine(List<ItemData> rewards, Vector2 origin, bool isHoly)
    {
        yield return new WaitForSeconds(_spawnDelay);

        for (int i = 0; i < rewards.Count; i++)
        {
            Spawn(rewards[i], origin, GetRestPosition(origin, i, rewards.Count), isHoly);
        }
    }

    private void Spawn(ItemData data, Vector2 origin, Vector2 position, bool isHoly)
    {
        if (!_spriteTable.TryGetSprite(data.Id, out Sprite sprite))
        {
            Debug.LogWarning($"ItemSpawner: {data.Id}의 스프라이트가 없습니다.");
        }

        Item item = _items.Get(position);
        item.Initialize(data, sprite, isHoly);
        item.GetComponent<ItemAppearEffect>().LaunchFrom(origin);
        Spawned?.Invoke(item);
    }

    private Vector2 GetRestPosition(Vector2 origin, int index, int count)
    {
        if (count == 1) return origin;

        // 가장자리의 보따리에서 나와도 HUD에 가리지 않게 필드 안쪽으로 당긴다
        Rect area = _bundleSpawner.SpawnArea;
        Vector2 center = new Vector2(
            Mathf.Clamp(origin.x, area.xMin + _scatterRadius.x, area.xMax - _scatterRadius.x),
            Mathf.Clamp(origin.y, area.yMin + _scatterRadius.y, area.yMax - _scatterRadius.y));

        float angle = (ScatterTilt + 360f * index / count) * Mathf.Deg2Rad;
        return center + Vector2.Scale(new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)), _scatterRadius);
    }
}
