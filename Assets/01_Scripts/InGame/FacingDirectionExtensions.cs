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
}
