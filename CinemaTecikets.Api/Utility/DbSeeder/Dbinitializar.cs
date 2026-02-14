using Microsoft.IdentityModel.Tokens;

namespace CinemaTecikets.Api.Utility.DbSeeder
{
    public class Dbinitializar: IDbinitializar
    {
        private readonly ApplicationDbContext _Context;
        private readonly ILogger<Dbinitializar> _Logger;
        private readonly RoleManager<IdentityRole> _RoleManager;
        private readonly UserManager<ApplicationUser> _UserManager;

        public Dbinitializar(ApplicationDbContext context,
                             ILogger<Dbinitializar> logger,
                             RoleManager<IdentityRole> roleManager,
                             UserManager<ApplicationUser> userManager)
        {
            _Context = context;
            _Logger = logger;
            _RoleManager = roleManager;
            _UserManager = userManager;
        }
        public void initializar()
        {
            try
            {
                if (_Context.Database.GetPendingMigrations().Any())
                {
                    _Context.Database.Migrate();
                }

                
                if (!_RoleManager.RoleExistsAsync(Sd.SuperAdminRoll).GetAwaiter().GetResult())
                {
                    _RoleManager.CreateAsync(new IdentityRole(Sd.SuperAdminRoll)).GetAwaiter().GetResult();
                }
                if (!_RoleManager.RoleExistsAsync(Sd.AdminRoll).GetAwaiter().GetResult())
                {
                    _RoleManager.CreateAsync(new IdentityRole(Sd.AdminRoll)).GetAwaiter().GetResult();
                }
                if (!_RoleManager.RoleExistsAsync(Sd.CustomerRoll).GetAwaiter().GetResult())
                {
                    _RoleManager.CreateAsync(new IdentityRole(Sd.CustomerRoll)).GetAwaiter().GetResult();
                }
                if (!_RoleManager.RoleExistsAsync(Sd.EmployeeRoll).GetAwaiter().GetResult())
                {
                    _RoleManager.CreateAsync(new IdentityRole(Sd.EmployeeRoll)).GetAwaiter().GetResult();
                }

                // Create SuperAdmin User if not exists
                var user = _UserManager.FindByEmailAsync("SuperAdmin@eraasoft.com").GetAwaiter().GetResult();
                if (user == null)
                {
                    user = new ApplicationUser
                    {
                        Email = "SuperAdmin@eraasoft.com",
                        Name = "SuperAdmin",
                        EmailConfirmed = true,
                        UserName = "SuperAdmin"
                    };

                    _UserManager.CreateAsync(user, "Admin@123").GetAwaiter().GetResult();
                    _UserManager.AddToRoleAsync(user, Sd.SuperAdminRoll).GetAwaiter().GetResult();
                }
            }
            catch (Exception ex)
            {
                _Logger.LogError($"Error {ex.Message}");
            }

        }
    }
}
