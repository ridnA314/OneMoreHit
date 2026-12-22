using UnityEngine;

public class Mamong : MonoBehaviour
{
    private IHitReaction[] _hitReactions;

    private void Awake()
    {
        _hitReactions = GetComponents<IHitReaction>();
    }

    public void Hit(ClickInfo clickInfo)
    {
        foreach (IHitReaction hitReaction in _hitReactions)
        {
            hitReaction.React(clickInfo);
        }
    }
}
