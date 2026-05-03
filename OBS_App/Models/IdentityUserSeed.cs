using Microsoft.AspNetCore.Identity;

namespace OBS_App.Models
{
    public static class IdentityUserSeed
    {
        public const string DemoAdminUserName = "Admin";
        public const string DemoAdminEmail = "admin@demo.local";

        /// <summary>Admin ve demo öğretmen/öğrenci için ortak şifre.</summary>
        public const string DemoSharedPassword = DemoSeedConstants.DemoSharedPassword;

        public static async Task SeedAdminUserAsync(UserManager<AppUser> userManager)
        {
            var admin = await userManager.FindByNameAsync(DemoAdminUserName);
            if (admin == null)
            {
                admin = new AppUser
                {
                    UserName = DemoAdminUserName,
                    Email = DemoAdminEmail
                };
                var createResult = await userManager.CreateAsync(admin, DemoSharedPassword);
                if (!createResult.Succeeded)
                {
                    var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Admin kullanıcısı oluşturulamadı: {errors}");
                }
            }

            admin = await userManager.FindByNameAsync(DemoAdminUserName)
                ?? throw new InvalidOperationException("Admin kullanıcısı bulunamadı.");

            if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                var addRoleResult = await userManager.AddToRoleAsync(admin, "Admin");
                if (!addRoleResult.Succeeded)
                {
                    var errors = string.Join("; ", addRoleResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Admin rolü atanamadı: {errors}");
                }
            }
        }

        public static async Task SeedDemoOgretmenUserAsync(UserManager<AppUser> userManager)
        {
            await EnsureUserWithRoleAsync(
                userManager,
                DemoSeedConstants.OgretmenEmail,
                "Ogretmen");
        }

        public static async Task SeedDemoOgrenciUserAsync(UserManager<AppUser> userManager)
        {
            await EnsureUserWithRoleAsync(
                userManager,
                DemoSeedConstants.OgrenciEmail,
                "Ogrenci");
        }

        private static async Task EnsureUserWithRoleAsync(
            UserManager<AppUser> userManager,
            string email,
            string roleName)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new AppUser
                {
                    UserName = email,
                    Email = email
                };
                var createResult = await userManager.CreateAsync(user, DemoSharedPassword);
                if (!createResult.Succeeded)
                {
                    var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"{roleName} demo kullanıcısı oluşturulamadı ({email}): {errors}");
                }
            }

            user = await userManager.FindByEmailAsync(email)
                ?? throw new InvalidOperationException($"Kullanıcı bulunamadı: {email}");

            if (!await userManager.IsInRoleAsync(user, roleName))
            {
                var addRoleResult = await userManager.AddToRoleAsync(user, roleName);
                if (!addRoleResult.Succeeded)
                {
                    var errors = string.Join("; ", addRoleResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"{roleName} rolü atanamadı ({email}): {errors}");
                }
            }
        }
    }
}
