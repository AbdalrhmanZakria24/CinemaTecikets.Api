using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CinemaTecikets.Api.Areas.Identity.Contorollar
{
    [Area("Identity")]
    [Route("[area]/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        public UserManager<ApplicationUser> _UserManager { get; }
        public ProfileController(UserManager<ApplicationUser> userManager)
        {
            _UserManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> GetInfo()
        {
            var users = await _UserManager.GetUserAsync(User);
            if (users is null)
                return NotFound();

            var UserResponse = users.Adapt<ApllicationUserResponse>();

            return Ok(UserResponse);
        }
        [HttpPost("UpdateProfile")]
        public async Task<IActionResult> UpdateProfile(ApllicationUserRequest apllicationUserRequest)
        {
            var user = await _UserManager.GetUserAsync(User);
            if (user is null)
                return NotFound();
            user.Email = apllicationUserRequest.Email;
            user.Name = apllicationUserRequest.Name;
            user.Address = apllicationUserRequest.Address;
            user.PhoneNumber = apllicationUserRequest.PhoneNumber;

            await _UserManager.UpdateAsync(user);
           return Ok(new
           {
               Success = "Update Profile Success"
           });
        }
        [HttpPost("UpdatePassword")]
        public async Task<IActionResult> UpdatePassword(ApllicationUserRequest apllicationUserRequest)
        {
            var user = await _UserManager.GetUserAsync(User);
            if (user is null)
                return NotFound();
            if (apllicationUserRequest.CurrentPassword is null || apllicationUserRequest.NewPassword is null)
                return NotFound();

            var result = await _UserManager.ChangePasswordAsync(user, apllicationUserRequest.CurrentPassword,
                apllicationUserRequest.NewPassword);
            if (!result.Succeeded)
                return BadRequest(result.Errors);
            else
                return Ok(new
                {
                    Success = "Update Password Success"
                });
          
        }
    }
}
