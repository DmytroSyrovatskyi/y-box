using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using y_box.Application.Interfaces;

public class JwtValidator : IJwtValidator
{
    private const string SecretKey = "N7m!v@S#kL9*pZ5&rX2^qM1$wT8(yU3)hJ6-fG0_eB4+sV2=kR9{mQ1}aP7[dI]j!";
    private const string Issuer = "ybox";

    // 1. Security Configuration: Defines standard rules for verifying token integrity and expiration
    private static TokenValidationParameters GetValidationParameters()
    {
        var key = Encoding.UTF8.GetBytes(SecretKey);

        return new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),

            ValidateIssuer = true,
            ValidIssuer = Issuer,

            ValidateAudience = true,
            ValidAudience = Issuer,

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero // Strict timing: rejects tokens immediately upon expiration
        };
    }

    public Task<bool> IsValidAsync(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return Task.FromResult(false);

        var tokenHandler = new JwtSecurityTokenHandler();

        try
        {
            // Cryptographic Check: Ensures the token hasn't been modified and uses the correct algorithm
            tokenHandler.ValidateToken(token, GetValidationParameters(), out var validatedToken);

            return Task.FromResult(
                validatedToken is JwtSecurityToken jwt &&
                jwt.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase)
            );
        }
        catch
        {
            // Silent failure: Rejects any malformed or expired tokens
            return Task.FromResult(false);
        }
    }

    public int? GetUserIdFromToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return null;
        var tokenHandler = new JwtSecurityTokenHandler();
        try
        {
            var principal = tokenHandler.ValidateToken(token, GetValidationParameters(), out _);
            // Payload Extraction: Searches for the user ID across multiple standard claim types
            var userIdClaim = principal.FindFirst(JwtRegisteredClaimNames.Sub) 
                              ?? principal.FindFirst(ClaimTypes.NameIdentifier) 
                              ?? principal.FindFirst("userId"); 
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out var userId))
            {
                return userId;
            }
            return null;
        }
        catch
        {
            return null;
        }
    }

    public string GetRoleFromToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token)) return string.Empty;

        var tokenHandler = new JwtSecurityTokenHandler();
        try
        {
            var principal = tokenHandler.ValidateToken(token, GetValidationParameters(), out _);

            return principal.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }
}