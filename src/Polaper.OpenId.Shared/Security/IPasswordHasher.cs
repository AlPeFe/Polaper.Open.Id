namespace Polaper.OpenId.Shared.Security;

public interface IPasswordHasher
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string hashedPassword, out bool needsRehash);
}
