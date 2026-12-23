using System;
using System.Collections.Generic;
using UnityEngine;

// 스킬 트리의 모양. 노드의 위치와 아이콘, 앞 스킬을 정한다. 비용과 수치는 SkillSpec에 있다
[CreateAssetMenu(fileName = "SkillTreeLayout", menuName = "OneMoreHit/Skill Tree Layout")]
public class SkillTreeLayoutSO : ScriptableObject
{
    [Serializable]
    public struct Node
    {
        public SkillType Type;

        // 꺼져 있으면 환생의 별에서 바로 이어진다
        public bool HasParent;
        public SkillType Parent;

        // 환생의 별을 원점으로 하는 노드 중심의 위치
        public Vector2 Position;
        public bool IsKeystone;

        // 비워 두면 자물쇠를 보여 준다
        public Sprite Icon;
    }

    [SerializeField] private Sprite _starIcon;
    [SerializeField] private Sprite _missingIcon;
    [SerializeField] private List<Node> _nodes = new List<Node>();

    public Sprite StarIcon => _starIcon;
    public IReadOnlyList<Node> Nodes => _nodes;

    public Sprite GetIcon(Node node)
    {
        return node.Icon != null ? node.Icon : _missingIcon;
    }

    public bool TryGetNode(SkillType type, out Node node)
    {
        foreach (Node candidate in _nodes)
        {
            if (candidate.Type != type) continue;

            node = candidate;
            return true;
        }

        node = default;
        return false;
    }
}
