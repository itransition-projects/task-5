using System.Security.Cryptography;
using System.Text;
using Backend.Application.Common.Interfaces;
using Konscious.Security.Cryptography;

namespace Backend.Infrastructure.Security;

public class Argon2PasswordHasher : IPasswordHasher
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int MemorySizeKb = 19456;
    private const int Iterations = 2;
    private const int DegreeOfParallelism = 1;
    
    public string Hash(string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);
        
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] hash = ComputeHash(password, salt, MemorySizeKb, Iterations, DegreeOfParallelism);

        return string.Join(
            '$',
            MemorySizeKb,
            Iterations,
            DegreeOfParallelism,
            Convert.ToBase64String(salt),
            Convert.ToBase64String(hash)
        );
    }

    public bool Verify(string password, string storedHash)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrWhiteSpace(storedHash)) return false;

        string[] parts = storedHash.Split('$');
        
        if (parts.Length != 5) return false;
        
        if (
            !int.TryParse(parts[0], out int memorySizeKb) ||
            !int.TryParse(parts[1], out int iterations) ||
            !int.TryParse(parts[2], out int parallelism)
        ) return false;

        byte[] salt;
        byte[] expectedHash;

        try
        {
            salt = Convert.FromBase64String(parts[3]);
            expectedHash = Convert.FromBase64String(parts[4]);
        }
        catch (FormatException)
        {
            return false;
        }
        
        byte[] actualHash = ComputeHash(password, salt, memorySizeKb, iterations, parallelism, expectedHash.Length);
        
        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }

    private static byte[] ComputeHash(
        string password,
        byte[] salt,
        int memorySizeKb,
        int iterations,
        int parallelism,
        int hashSize = HashSize
        
    )
    {
        using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
        {
            Salt = salt,
            MemorySize = memorySizeKb,
            Iterations = iterations,
            DegreeOfParallelism = parallelism,
        };
        
        return argon2.GetBytes(hashSize);
    }
}