
using CinemaTecikets.Api.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace CinemaTecikets.Api.Areas.Identity.Contorollar
{
    [Area("Identity")]
    [Route("[area]/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        public AccountController(IUnitOfWork unitOfWork,
           IAccountService accountService,
           UserManager<ApplicationUser> userManager,
          SignInManager<ApplicationUser> signInManager,
          IEmailSender emailSender,
          ITokenServiece tokenServiece)
        {
            _UnitOfWork = unitOfWork;
            _AccountService = accountService;
            _UserManager = userManager;
            _SignInManager = signInManager;
            _EmailSender = emailSender;
            _TokenServiece = tokenServiece;
        }
        public IUnitOfWork _UnitOfWork { get; }
        public IAccountService _AccountService { get; }
        public UserManager<ApplicationUser> _UserManager { get; }
        public SignInManager<ApplicationUser> _SignInManager { get; }
        public IEmailSender _EmailSender { get; }
        public ITokenServiece _TokenServiece { get; }

        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register(DTOS.Request.RegisterRequest registerRequest)
        {

            var result = await _AccountService.RegisterAsync(registerRequest, Request.Scheme);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return CreatedAtAction("Login", new
            {
                msg = "Please check your email to confirm your account."
            });

        }
        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login(LoginRequests loginRequest)
        {

            var user = await _UserManager.FindByEmailAsync(loginRequest.UsernameOrEmail)
                       ?? await _UserManager.FindByNameAsync(loginRequest.UsernameOrEmail);

            if (user is null)
                return NotFound();


            var result = await _AccountService.LoginAsync(loginRequest);


            if (result.IsLockedOut)
            {
                return BadRequest(new ErrorModel
                {
                    Code = "You tried too many attempts. Try again after 5 minutes.",
                    Description = "You tried too many attempts. Try again after 5 minutes."
                });
            }

            if (result.IsNotAllowed)
            {
                return BadRequest(new ErrorModel
                {
                    Code = "Please confirm your email first!",
                    Description = "Please confirm your email first!"
                });
            }

            if (!result.Succeeded)
            {
                return BadRequest(new ErrorModel
                {
                    Code = "Invalid Username or Password!",
                    Description = "Invalid Username or Password!"
                });
            }


            var userRoles = await _UserManager.GetRolesAsync(user);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.UserName!),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Role, string.Join(",", userRoles)),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };


            var accessToken = _TokenServiece.GenerateAccessToken(claims);
            var refreshToken = _TokenServiece.GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

            await _UserManager.UpdateAsync(user);

            return Ok(new
            {
                Success = "Login Success!",
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ValidTo = "30 min",
                RefreshTokenExpitation = "7 Day"
            });
        }


        [HttpGet]
        [Route("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail(string id)
        {
            var result = await _AccountService.ConfirmEmailAsync(id);

            if (!result.Succeeded)
                return BadRequest(new ErrorModel
                {
                    Code = "Invalid or Expired Token!",
                    Description = "Invalid or Expired Token!"
                });


            return CreatedAtAction("Login", new
            {
                Success = "Email Confirmed Successfully!",

            });
            //return RedirectToAction("Login", "Account", new { area = "Identity" });
        }

        [HttpPost]
        [Route("ResendConfirmationEmail")]
        public async Task<IActionResult> ResendConfirmationEmail(string usernameOrEmail)
        {
            if (string.IsNullOrWhiteSpace(usernameOrEmail))
            {
                return BadRequest(new ErrorModel
                {
                    Code = "Please enter email or username",
                    Description = "Please enter email or username"
                });

            }

            var result = await _AccountService.SendConfirmationEmailAsync(usernameOrEmail, Request.Scheme);

            if (!result)
            {
                return BadRequest(new ErrorModel
                {
                    Code = "Failed to send confirmation email. Please check your input!",
                    Description = "Failed to send confirmation email. Please check your input!"
                });
            }

            return CreatedAtAction("Login", new
            {
                Success = "Confirmation email has been sent, please check your inbox!"
            });
        }

        [HttpPost]
        [Route("ForgetPassword")]
        public async Task<IActionResult> ForgetPassword(FrogetPasswordRequest frogetPasswordRequest, CancellationToken cancellationToken)
        {
            var result = await _AccountService.ForgetPasswordAsync(frogetPasswordRequest.UserNameOrEmail, cancellationToken);

            if (!result)
            {
                return BadRequest(new ErrorModel
                {
                    Code = "Please enter email or username",
                    Description = "Please enter email or username"
                });
            }


            var user = await _UserManager.FindByNameAsync(frogetPasswordRequest.UserNameOrEmail)
                       ?? await _UserManager.FindByEmailAsync(frogetPasswordRequest.UserNameOrEmail);

            return CreatedAtAction("ValidateOtp", new { userId = user!.Id }, new
            {
                Success = "OTP has been sent to your email!"
            });


        }
        [HttpPost]
        [Route("ValidateOtp")]
        public async Task<IActionResult> ValidateOtp(ValidateOTPRequest validateOTPRequest)
        {
            var isValidOtp = await _AccountService.ValidateOtpAsync(validateOTPRequest.UserId, validateOTPRequest.OTP);

            if (!isValidOtp)
            {
                return BadRequest(new ErrorModel
                {
                    Code = "Invalid or Expired OTP",
                    Description = "Invalid or Expired OTP"
                });
            }

            var otpToken = Guid.NewGuid().ToString();

            return CreatedAtAction("NewPassword", new { UserId = validateOTPRequest.UserId }, new
            {
                Success = "OTP validated successfully!"
            });
        }
        [HttpPost]
        [Route("NewPassword")]
        public async Task<IActionResult> NewPassword(NewPasswordRequest newPasswordRequest)
        {



            var result = await _AccountService.ResetPasswordAsync(newPasswordRequest);

            if (!result)
            {
                return BadRequest(new ErrorModel
                {
                    Code = "Failed to reset password!",
                    Description = "Failed to reset password!"
                });
            }

            return CreatedAtAction("Login", new
            {
                Success = "Password reset successful!"
            });


        }

        [HttpPost]
        [Route("Logout")]
        public async Task<IActionResult> Logout()
        {
            await _SignInManager.SignOutAsync();
            return CreatedAtAction("Login", new
            {
                Success = "Logout successful!"
            });
        }
        [HttpPost("Refresh")]
        public async Task<IActionResult> Refresh(TokenApiRequest tokenApiRequest)
        {
            if (tokenApiRequest is null || tokenApiRequest.RefreshToken is null || tokenApiRequest.AccessToken is null)
                return BadRequest("Invalid client request");

            string accessToken = tokenApiRequest.AccessToken;
            string refreshToken = tokenApiRequest.RefreshToken;

            var principal = _TokenServiece.GetPrincipalFromExpiredToken(accessToken);
            var username = principal.Identity!.Name;

            var user =  _UserManager.Users.FirstOrDefault(e => e.UserName == username);


            if (user is null || user.RefreshToken != refreshToken || user.RefreshTokenExpiryTime <= DateTime.Now)
                return BadRequest("Invalid client request");

            var newAccessToken = _TokenServiece.GenerateAccessToken(principal.Claims);
            var newRefreshToken = _TokenServiece.GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            await _UserManager.UpdateAsync(user);
            return Ok(new
            {
                
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                ValidTo = "30 min"
                
            });
        }
        [HttpPost, Authorize]
        [Route("revoke")]
        public async Task<IActionResult> Revoke()
        {
            var username = User.Identity!.Name;
            var user = _UserManager.Users.SingleOrDefault(u => u.UserName == username);
            if (user == null) return BadRequest();
            user.RefreshToken = null;
            await _UserManager.UpdateAsync(user);
            return NoContent();
        } 
    }
}
