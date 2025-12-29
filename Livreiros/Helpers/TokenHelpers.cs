using System.Security.Cryptography;
using System.Text;

namespace Livreiros.Helpers;

public static class TokenHelpers
{
    /// <summary>
    /// Gera a parte secreta do token (aleatória e segura).
    /// </summary>
    /// <param name="bytes">Quantidade de bytes aleatórios (16 a 32 recomendado).</param>
    public static string GenerateSecretPart(int bytes = 24)
    {
        var buffer = new byte[bytes];
        RandomNumberGenerator.Fill(buffer); // bytes aleatórios
        return Base64UrlEncode(buffer);      // string URL-safe
    }

    /// <summary>
    /// Encode em Base64 URL-Safe (sem +, /, =).
    /// </summary>
    public static string Base64UrlEncode(byte[] input)
    {
        var s = Convert.ToBase64String(input);
        s = s.TrimEnd('=').Replace('+', '-').Replace('/', '_');
        return s;
    }

    /// <summary>
    /// Decode de Base64 URL-Safe para bytes.
    /// </summary>
    public static byte[] Base64UrlDecode(string input)
    {
        string s = input.Replace('-', '+').Replace('_', '/');
        switch (s.Length % 4)
        {
            case 2: s += "=="; break;
            case 3: s += "="; break;
        }
        return Convert.FromBase64String(s);
    }

    /// <summary>
    /// Gera um HMAC SHA-256 em formato HEX.
    /// Usado para salvar no banco no lugar do segredo em claro.
    /// </summary>
    public static string ComputeHmacSha256Hex(string key, byte[] data)
    {
        var keyBytes = Encoding.UTF8.GetBytes(key);
        using var hmac = new HMACSHA256(keyBytes);
        var hash = hmac.ComputeHash(data);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    /// <summary>
    /// Compara duas strings HEX em tempo constante (evita ataques de timing).
    /// </summary>
    public static bool FixedTimeEquals(string aHex, string bHex)
    {
        if (aHex.Length != bHex.Length) return false;
        var a = Convert.FromHexString(aHex);
        var b = Convert.FromHexString(bHex);
        return CryptographicOperations.FixedTimeEquals(a, b);
    }
}