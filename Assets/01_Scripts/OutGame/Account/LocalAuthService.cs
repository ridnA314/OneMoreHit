using System;
using System.Security.Cryptography;
using System.Threading.Tasks;
using UnityEngine;

// 서버를 붙이기 전까지 쓰는 인증. 계정을 이 기기의 PlayerPrefs에 저장한다.
// 비밀번호는 원문을 남기지 않고 계정마다 다른 솔트를 섞은 해시로만 저장한다
public class LocalAuthService : IAuthService
{
    [Serializable]
    private class AccountRecord
    {
        public string Id;
        public string Salt;
        public string Hash;
        public int Iterations;
    }

    private const string AccountKeyPrefix = "Account_";
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int HashIterations = 10000;

    public Task<AuthResult> LogIn(string email, string password)
    {
        if (!TryLoad(email, out AccountRecord record) || !IsPasswordMatched(record, password))
        {
            return Task.FromResult(AuthResult.Fail(AuthFailReason.InvalidCredentials));
        }

        return Task.FromResult(AuthResult.Success(new Account(record.Id, email)));
    }

    public Task<AuthResult> Register(string email, string password)
    {
        if (TryLoad(email, out _))
        {
            return Task.FromResult(AuthResult.Fail(AuthFailReason.EmailAlreadyExists));
        }

        AccountRecord record = CreateRecord(password);
        PlayerPrefs.SetString(GetKey(email), JsonUtility.ToJson(record));
        PlayerPrefs.Save();
        return Task.FromResult(AuthResult.Success(new Account(record.Id, email)));
    }

    public Task LogOut()
    {
        return Task.CompletedTask;
    }

    private static AccountRecord CreateRecord(string password)
    {
        byte[] salt = new byte[SaltSize];
        using (RandomNumberGenerator random = RandomNumberGenerator.Create())
        {
            random.GetBytes(salt);
        }

        return new AccountRecord
        {
            Id = Guid.NewGuid().ToString(),
            Salt = Convert.ToBase64String(salt),
            Hash = Convert.ToBase64String(HashPassword(password, salt, HashIterations)),
            Iterations = HashIterations,
        };
    }

    private static bool IsPasswordMatched(AccountRecord record, string password)
    {
        byte[] hash = HashPassword(password, Convert.FromBase64String(record.Salt), record.Iterations);
        return CryptographicOperations.FixedTimeEquals(hash, Convert.FromBase64String(record.Hash));
    }

    private static byte[] HashPassword(string password, byte[] salt, int iterations)
    {
        using Rfc2898DeriveBytes derive = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
        return derive.GetBytes(HashSize);
    }

    private static bool TryLoad(string email, out AccountRecord record)
    {
        string key = GetKey(email);
        record = PlayerPrefs.HasKey(key) ? JsonUtility.FromJson<AccountRecord>(PlayerPrefs.GetString(key)) : null;
        return record != null;
    }

    private static string GetKey(string email)
    {
        return AccountKeyPrefix + email;
    }
}
