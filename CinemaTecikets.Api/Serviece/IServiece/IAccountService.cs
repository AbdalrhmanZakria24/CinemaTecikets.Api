using CinemaTecikets.Api.ViewModel;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace CinemaTecikets.Api.Serviece.IServiece
{
    public interface IAccountService
    {
        Task<IdentityResult> RegisterAsync(RegisterRequest model, string scheme);
        Task<Microsoft.AspNetCore.Identity.SignInResult> LoginAsync(LoginRequests model);
        Task<bool> SendConfirmationEmailAsync(string usernameOrEmail, string scheme);
        Task<bool> ForgetPasswordAsync(string usernameOrEmail, CancellationToken cancellationToken);
        Task<bool> ValidateOtpAsync(string userId, string otp);
        Task<bool> ResetPasswordAsync(NewPasswordRequest model);
        Task<IdentityResult> ConfirmEmailAsync(string userId);

        Task<Microsoft.AspNetCore.Identity.SignInResult> ExternalLoginCallbackAsync();
    }
}
