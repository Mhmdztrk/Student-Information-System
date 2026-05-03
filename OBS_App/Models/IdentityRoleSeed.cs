using Microsoft.AspNetCore.Identity;

namespace OBS_App.Models
{
    public static class IdentityRoleSeed
    {
        private static readonly string[] Roles = { "Admin", "Ogretmen", "Ogrenci" };

        public static async Task SeedRolesAsync(RoleManager<AppRole> roleManager)
        {
            foreach (var rolName in Roles)
            {
                if (!await roleManager.RoleExistsAsync(rolName))
                {
                    await roleManager.CreateAsync(new AppRole { Name = rolName });
                }
            }
        }
    }
}
