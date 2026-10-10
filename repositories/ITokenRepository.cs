using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace NZWalksS.API.repositories
{
    public interface ITokenRepository
    {
        string CreateJWTToken(IdentityUser user, List<string> roles);
    }
}
