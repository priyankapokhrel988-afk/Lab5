using System;
using System.Security.Cryptography;

/// <summary>
/// Turns a password into a salted hash with PBKDF2, so the real password is never stored.
/// Complete: never write your own cryptography. Use tested library code like this.
/// </summary>
public static class PasswordHasher
{
    private const int SaltSize = 16;        // bytes
    private const int HashSize = 32;        // bytes
    private const int Iterations = 10000;   // makes guessing slow for an attacker

    /// <summary>A new random salt, different for every user and every password change.</summary>
    public static string CreateSalt()
    {
        byte[] salt = new byte[SaltSize];
        using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
        {
            rng.GetBytes(salt);
        }
        return Convert.ToBase64String(salt);
    }

    public static string Hash(string password, string salt)
    {
        byte[] saltBytes = Convert.FromBase64String(salt);
        using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, Iterations))
        {
            return Convert.ToBase64String(pbkdf2.GetBytes(HashSize));
        }
    }

    /// <summary>True if the password produces the stored hash.</summary>
    public static bool Verify(string password, string salt, string expectedHash)
    {
        string actualHash = Hash(password, salt);
        // Compare every character, so the time taken does not show how much matched
        int difference = actualHash.Length ^ expectedHash.Length;
        for (int i = 0; i < actualHash.Length && i < expectedHash.Length; i++)
            difference |= actualHash[i] ^ expectedHash[i];
        return difference == 0;
    }
}
