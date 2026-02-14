using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CinemaTecikets.Api.Areas.Admin.Contoroller
{
    [Area("Admin")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize(Roles = $"{Sd.SuperAdminRoll},{Sd.AdminRoll}")]
    public class UsersController : ControllerBase
    {
        public UserManager<ApplicationUser> _UserManager { get; }

        public UsersController(UserManager<ApplicationUser> userManager)
        {
            _UserManager = userManager;
        }
        [HttpGet]
        public IActionResult Get()
        {
            var users = _UserManager.Users.AsNoTracking().AsQueryable();
            return Ok(users.AsEnumerable());
        }
        [HttpPost]
        public async Task<IActionResult> Create(ApllicationUserRequest apllicationUserRequest)
        {

            var user = new ApplicationUser
            {
                UserName = apllicationUserRequest.Email,
                Email = apllicationUserRequest.Email,
                Name = apllicationUserRequest.Name,
                PhoneNumber = apllicationUserRequest.PhoneNumber,
                Address = apllicationUserRequest.Address
            };
            var result = await _UserManager.CreateAsync(user, apllicationUserRequest.NewPassword!);
            if (!result.Succeeded)
            {


                return BadRequest(new List<SelectListItem>()
               {
                 new SelectListItem{ Value = Sd.SuperAdminRoll, Text = "Super Admin"},
                 new SelectListItem{ Value = Sd.AdminRoll, Text = "Admin"},
                 new SelectListItem{ Value = Sd.EmployeeRoll, Text = "Employee"}
               });
            }
            if (!string.IsNullOrEmpty(apllicationUserRequest.Role))
                await _UserManager.AddToRoleAsync(user, apllicationUserRequest.Role);
            return RedirectToAction("Index");
        }
        [HttpPut("Edit/{id}")]

        public async Task<IActionResult> Edit(string id, ApllicationUserRequest apllicationUserRequest)
        {
          

            var user = await _UserManager.FindByIdAsync(id);
            if (user is null) return NotFound();


            if (await _UserManager.IsInRoleAsync(user, Sd.SuperAdminRoll) &&
                !User.IsInRole(Sd.SuperAdminRoll))
            {
               
                return BadRequest(new
                {
                    Success = "You cannot edit a Super Admin!",
                });
            }

            user.Name = apllicationUserRequest.Name;
            user.PhoneNumber = apllicationUserRequest.PhoneNumber;
            user.Address = apllicationUserRequest.Address;

            await _UserManager.UpdateAsync(user);


            var oldRoles = await _UserManager.GetRolesAsync(user);
            await _UserManager.RemoveFromRolesAsync(user, oldRoles);

            if (!string.IsNullOrEmpty(apllicationUserRequest.Role))
                await _UserManager.AddToRoleAsync(user, apllicationUserRequest.Role);

            
            return Ok(new
            {
                Success = "User updated successfully "
            });
        }
        [HttpPut("LockUnLock/{id}")]

        public async Task<IActionResult> LockUnLock(string id)
        {
            var user = await _UserManager.FindByIdAsync(id);
            if (user is null) return NotFound();
            user.LockoutEnabled = !user.LockoutEnabled;
            if (await _UserManager.IsInRoleAsync(user, Sd.SuperAdminRoll))
            {
                return BadRequest(new ErrorModel
                {
                    Code = "Can not Lock Super Admin",
                    Description = "Can not Lock Super Admin"
                });
            }
            else
            {
                if (user.LockoutEnd is not null && user.LockoutEnd > DateTime.UtcNow)
                {

                    user.LockoutEnd = DateTime.UtcNow;
                }
                else
                {

                    user.LockoutEnd = DateTime.UtcNow.AddMonths(1);
                }
                await _UserManager.UpdateAsync(user);
               
            }
            return Ok(new
            {
                Success = "Done",
            });
        }
    }
}
