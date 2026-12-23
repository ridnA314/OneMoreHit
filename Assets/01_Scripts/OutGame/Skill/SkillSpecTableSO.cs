using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SkillSpecTable", menuName = "OneMoreHit/Skill Spec Table")]
public class SkillSpecTableSO : ScriptableObject, ISkillSpecTable
{
    [SerializeField] private List<SkillSpec> _specs = new List<SkillSpec>();

    public IReadOnlyList<SkillSpec> Specs => _specs;
}
