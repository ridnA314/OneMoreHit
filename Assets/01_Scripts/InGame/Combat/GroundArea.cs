using UnityEngine;

// 비스듬히 내려다보는 바닥의 거리. 바닥의 원은 화면에서 납작한 타원으로 보이므로 세로 거리를 그만큼 멀게 친다.
// 범위 표시(AreaWarning)도 같은 비율로 그려서 보이는 범위와 맞는 범위가 같다
public static class GroundArea
{
    // 화면에서 원의 세로 길이 / 가로 길이
    public const float HeightRatio = 0.4f;

    public static float GetDistance(Vector2 from, Vector2 to)
    {
        Vector2 offset = to - from;
        offset.y /= HeightRatio;
        return offset.magnitude;
    }

    public static bool Contains(Vector2 center, float radius, Vector2 point)
    {
        return GetDistance(center, point) <= radius;
    }
}
