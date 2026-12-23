using System;
using System.Globalization;

// 결과 화면의 숫자를 글로 바꾼다
public static class ResultText
{
    public static string GetRun(int runCount)
    {
        return GetCount(runCount) + "회차";
    }

    public static string GetCount(long count)
    {
        return count.ToString("N0", CultureInfo.InvariantCulture);
    }

    // 시:분:초
    public static string GetTime(double seconds)
    {
        TimeSpan timeSpan = TimeSpan.FromSeconds(seconds);
        return $"{(int)timeSpan.TotalHours:00}:{timeSpan:mm\\:ss}";
    }
}
