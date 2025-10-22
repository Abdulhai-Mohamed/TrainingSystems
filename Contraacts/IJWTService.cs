using Entities.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Contraacts
{
    public interface IJWTService
    {
        Task<object> CreateJWTToken(string userId);

        SigningCredentials GetSigningCredentials();

        Task<List<Claim>> GetClaimsAsync();

        JwtSecurityToken GetJwtSecurityToken(SigningCredentials SigningCredentials, List<Claim> claims);

        RefreshToken CreateRefreshToken();

        Task<string> Generate2FAUniqueCode(string userId);

        Task<ApplicationUser> GetCurrentUser(string userId);
    }
}