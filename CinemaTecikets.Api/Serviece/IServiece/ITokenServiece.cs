using System.Security.Claims;

namespace CinemaTecikets.Api.Serviece.IServiece
{
    public interface ITokenServiece
    {
        string GenerateAccessToken(IEnumerable<Claim> claims);
        string GenerateRefreshToken();
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    }
}
