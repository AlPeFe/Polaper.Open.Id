using System.Security.Cryptography;

namespace Polaper.OpenId.Shared.Security;

public sealed class Pbkdf2PasswordHasher : IPasswordHasher
{
    private const int SaltSize = 16;
    private const int KeySize = 32;
    private const string Algorithm = "PBKDF2-SHA256";

    private readonly int _iterations;

    public Pbkdf2PasswordHasher(int iterations = 310_000)
    {
        _iterations = iterations;
    }

    public string HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, _iterations, HashAlgorithmName.SHA256, KeySize);
        return string.Join('$', Algorithm, _iterations, Convert.ToBase64String(salt), Convert.ToBase64String(hash));
    }

    public bool VerifyPassword(string password, string hashedPassword, out bool needsRehash)
    {
        needsRehash = false;
        var parts = hashedPassword.Split('$');
        if (parts.Length != 4 || !string.Equals(parts[0], Algorithm, StringComparison.Ordinal))
        {
            return false;
        }

        if (!int.TryParse(parts[1], out var iterations))
        {
            return false;
        }

        var salt = Convert.FromBase64String(parts[2]);
        var expectedHash = Convert.FromBase64String(parts[3]);
        var actualHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expectedHash.Length);
        var valid = CryptographicOperations.FixedTimeEquals(expectedHash, actualHash);

        if (valid && iterations < _iterations)
        {
            needsRehash = true;
        }

        return valid;
    }
}
