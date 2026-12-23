using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BossTable", menuName = "OneMoreHit/Boss Table")]
public class BossTableSO : ScriptableObject, IBossTable
{
    [SerializeField] private BossStatus _status;
    [SerializeField] private List<BossPattern> _patterns = new List<BossPattern>();

    public BossStatus Status => _status;
    public IReadOnlyList<BossPattern> Patterns => _patterns;
}
