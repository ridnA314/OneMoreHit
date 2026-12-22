using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeSpecTable", menuName = "OneMoreHit/Upgrade Spec Table")]
public class UpgradeSpecTableSO : ScriptableObject, IUpgradeSpecTable
{
    [SerializeField] private List<UpgradeSpec> _specs = new List<UpgradeSpec>();

    public IReadOnlyList<UpgradeSpec> Specs => _specs;
}
