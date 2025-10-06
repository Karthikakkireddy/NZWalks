using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace NZWalksAPI.Repositories
{
    public interface ITokenRepository
    {
        
        string CreateJWTToken(IdentityUser user, List<string> roles);

    }
}
