using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Bai7.Server.Models;

namespace Bai7.Server.Services;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string SecretKey { get; set; } = string.Empty;
    public string Issuer { get; set; } = "Bai7.Server";
    public string Audience { get; set; } = "NetLabUI.Bai7";
    public int ExpiresMinutes { get; set; } = 720;
}

public sealed class JwtTokenService
{
    private static readonly string EncodedHeader = Base64UrlEncode(
        Encoding.UTF8.GetBytes("""{"alg":"HS256","typ":"JWT"}"""));

    private readonly byte[] _keyBytes;
    private readonly JwtOptions _options;

    public JwtTokenService(JwtOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.SecretKey) || options.SecretKey.Length < 32)
        {
            throw new InvalidOperationException("Jwt:SecretKey must be at least 32 characters long.");
        }

        _options = options;
        _keyBytes = Encoding.UTF8.GetBytes(options.SecretKey);
    }

    public string GenerateToken(UserEntity user)
    {
        DateTimeOffset now = DateTimeOffset.UtcNow;
        long iat = now.ToUnixTimeSeconds();
        long exp = now.AddMinutes(_options.ExpiresMinutes > 0 ? _options.ExpiresMinutes : 720).ToUnixTimeSeconds();

        var payload = new Dictionary<string, object?>
        {
            ["sub"] = user.Id.ToString(),
            ["username"] = user.Username,
            ["email"] = user.Email,
            ["iat"] = iat,
            ["exp"] = exp,
            ["iss"] = _options.Issuer,
            ["aud"] = _options.Audience
        };

        string encodedPayload = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(payload));
        string signingInput = $"{EncodedHeader}.{encodedPayload}";
        string signature = ComputeSignature(signingInput);
        return $"{signingInput}.{signature}";
    }

    public ClaimsPrincipal? ValidateToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return null;
        }

        string[] parts = token.Split('.');
        if (parts.Length != 3)
        {
            return null;
        }

        // Verify algorithm header is HS256
        byte[]? headerBytes = Base64UrlDecode(parts[0]);
        byte[]? payloadBytes = Base64UrlDecode(parts[1]);
        byte[]? providedSigBytes = Base64UrlDecode(parts[2]);
        if (headerBytes is null || payloadBytes is null || providedSigBytes is null)
        {
            return null;
        }

        try
        {
            using JsonDocument headerDoc = JsonDocument.Parse(headerBytes);
            if (!headerDoc.RootElement.TryGetProperty("alg", out JsonElement algEl) ||
                !string.Equals(algEl.GetString(), "HS256", StringComparison.Ordinal))
            {
                return null;
            }
        }
        catch (JsonException)
        {
            return null;
        }

        string signingInput = $"{parts[0]}.{parts[1]}";
        byte[] expectedSigBytes = HMACSHA256.HashData(_keyBytes, Encoding.ASCII.GetBytes(signingInput));
        if (!CryptographicOperations.FixedTimeEquals(expectedSigBytes, providedSigBytes))
        {
            return null;
        }

        try
        {
            using JsonDocument payloadDoc = JsonDocument.Parse(payloadBytes);
            JsonElement root = payloadDoc.RootElement;

            if (!root.TryGetProperty("exp", out JsonElement expEl) || !expEl.TryGetInt64(out long exp))
            {
                return null;
            }

            if (DateTimeOffset.UtcNow.ToUnixTimeSeconds() >= exp)
            {
                return null;
            }

            if (!root.TryGetProperty("iss", out JsonElement issEl) ||
                !string.Equals(issEl.GetString(), _options.Issuer, StringComparison.Ordinal))
            {
                return null;
            }

            if (!root.TryGetProperty("aud", out JsonElement audEl) ||
                !string.Equals(audEl.GetString(), _options.Audience, StringComparison.Ordinal))
            {
                return null;
            }

            string? sub = root.TryGetProperty("sub", out JsonElement subEl) ? subEl.GetString() : null;
            string? username = root.TryGetProperty("username", out JsonElement userEl) ? userEl.GetString() : null;
            string? email = root.TryGetProperty("email", out JsonElement emailEl) ? emailEl.GetString() : null;

            if (string.IsNullOrWhiteSpace(sub) || string.IsNullOrWhiteSpace(username))
            {
                return null;
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, sub),
                new("sub", sub),
                new(ClaimTypes.Name, username),
                new("username", username)
            };

            if (!string.IsNullOrWhiteSpace(email))
            {
                claims.Add(new Claim(ClaimTypes.Email, email));
                claims.Add(new Claim("email", email));
            }

            var identity = new ClaimsIdentity(claims, "Bearer");
            return new ClaimsPrincipal(identity);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private string ComputeSignature(string signingInput)
    {
        byte[] sig = HMACSHA256.HashData(_keyBytes, Encoding.ASCII.GetBytes(signingInput));
        return Base64UrlEncode(sig);
    }

    private static string Base64UrlEncode(byte[] data)
        => Convert.ToBase64String(data)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

    private static byte[]? Base64UrlDecode(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return null;
        }

        string padded = input.Replace('-', '+').Replace('_', '/');
        switch (padded.Length % 4)
        {
            case 2:
                padded += "==";
                break;
            case 3:
                padded += "=";
                break;
            case 1:
                return null;
        }

        try
        {
            return Convert.FromBase64String(padded);
        }
        catch (FormatException)
        {
            return null;
        }
    }
}
