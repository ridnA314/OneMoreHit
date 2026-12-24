using UnityEngine;

public static class FacingDirectionExtensions
{
    public static Vector2 ToVector(this FacingDirection facing)
    {
        switch (facing)
        {
            case FacingDirection.North:
                return Vector2.up;
            case FacingDirection.East:
                return Vector2.right;
            case FacingDirection.South:
                return Vector2.down;
            default:
                return Vector2.left;
        }
    }

    // 이 방향에 가장 가까운 네 방향 중 하나
    public static FacingDirection ToFacing(this Vector2 direction)
    {
        if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y))
        {
            return direction.x < 0f ? FacingDirection.West : FacingDirection.East;
        }

        return direction.y < 0f ? FacingDirection.South : FacingDirection.North;
    }
}
