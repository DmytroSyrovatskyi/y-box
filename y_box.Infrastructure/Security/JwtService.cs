using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using y_box.Application.Interfaces;

namespace y_box.Infrastructure.Security;

public class JwtService : IJwtService
{
    private readonly string _secret = "N7m!v@S#kL9*pZ5&rX2^qM1$wT8(yU3)hJ6-fG0_eB4+sV2=kR9{mQ1}aP7[dI]j!";
    private readonly string _issuer = "ybox";

    public string GenerateToken(int userId, string email, string role)
    {
        Console.WriteLine(">>HERE>>> {0}", userId);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Role, role)
        };


        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _issuer,
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

}