using APIKaninii.Models;
using System.Security.Claims;

namespace APIKaninii.Services.Auth
{
    public interface IJwtTokenService
    {
        string CreateToken(IEnumerable<Claim> claims, DateTime expiresUtc);
    }
}
