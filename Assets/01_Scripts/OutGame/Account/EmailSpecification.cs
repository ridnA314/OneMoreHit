using System.Text.RegularExpressions;

// 이메일이 「이름@도메인.끝」 꼴인지 본다
public static class EmailSpecification
{
    private static readonly Regex Pattern = new Regex(@"^[^@\s]+@[^@\s.]+(\.[^@\s.]+)+$");

    public static bool IsSatisfiedBy(string email)
    {
        return Pattern.IsMatch(email);
    }
}
