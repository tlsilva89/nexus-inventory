using System.Security.Cryptography;
using System.Text;
using Isopoh.Cryptography.Argon2;
using Isopoh.Cryptography.SecureArray;
using NexusInventory.Application.Common.Interfaces;

namespace NexusInventory.Infrastructure.Security;

public class Argon2PasswordHasher : IPasswordHasher
{
    // OWASP-recommended Argon2id params
    private const int MemoryCost = 65536;
    private const int TimeCost = 3;
    private const int Parallelism = 2;
    private const int HashLength = 32;
    private const int SaltLength = 16;

    public string Hash(string plainText)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltLength);
        var config = new Argon2Config
        {
            Type = Argon2Type.DataIndependentAddressing,
            Version = Argon2Version.Nineteen,
            MemoryCost = MemoryCost,
            TimeCost = TimeCost,
            Lanes = Parallelism,
            Threads = Parallelism,
            Password = Encoding.UTF8.GetBytes(plainText),
            Salt = salt,
            HashLength = HashLength
        };

        using var argon2 = new Argon2(config);
        using SecureArray<byte> hashBytes = argon2.Hash();
        return config.EncodeString(hashBytes.Buffer);
    }

    public bool Verify(string plainText, string encodedHash)
    {
        return Argon2.Verify(encodedHash, Encoding.UTF8.GetBytes(plainText));
    }
}
