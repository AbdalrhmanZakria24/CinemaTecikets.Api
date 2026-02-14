using Microsoft.AspNetCore.Identity;

namespace CinemaTecikets.Api.Models
{
    public class ApplicationUser:IdentityUser
    {
        public string Name { get; set; }=string.Empty;
        public string? Address { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime RefreshTokenExpiryTime { get; set; }
    }
}
