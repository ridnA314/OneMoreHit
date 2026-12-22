using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemTable", menuName = "OneMoreHit/Item Table")]
public class ItemTableSO : ScriptableObject, IItemTable
{
    [SerializeField] private List<ItemData> _items = new List<ItemData>();

    public IReadOnlyList<ItemData> Items => _items;
}
