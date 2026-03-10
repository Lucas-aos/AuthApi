using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using AuthApi.Models;

namespace AuthApi.Services;

public class JwtService
{
    private readonly string _key ="THIS_IS_A_SUPER_SECRET_KEY_FOR_JWT_TOKEN_123456789";
    public string GenerateToken(User user)
    {
        var claims = new[]
        {
          new Claim(ClaimTypes.Name, user.Email),
          new Claim(ClaimTypes.Role, user.Role)  
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            claims:claims,
            expires: DateTime.Now.AddHours(2),
            signingCredentials: creds
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}