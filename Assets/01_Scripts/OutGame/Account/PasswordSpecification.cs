// 비밀번호의 길이가 맞고 영문과 숫자를 하나 이상씩 가졌는지 본다
public static class PasswordSpecification
{
    public const int MinLength = 8;
    public const int MaxLength = 30;

    public static bool IsSatisfiedBy(string password)
    {
        if (password.Length < MinLength || password.Length > MaxLength) return false;

        bool hasLetter = false;
        bool hasDigit = false;
        foreach (char c in password)
        {
            hasLetter |= (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');
            hasDigit |= c >= '0' && c <= '9';
        }

        return hasLetter && hasDigit;
    }
}
