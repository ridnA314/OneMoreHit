using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BundleDropTable", menuName = "OneMoreHit/Bundle Drop Table")]
public class BundleDropTableSO : ScriptableObject, IBundleDropTable
{
    [SerializeField] private List<BundleDropRate> _dropRates = new List<BundleDropRate>();

    public IReadOnlyList<BundleDropRate> DropRates => _dropRates;
}
