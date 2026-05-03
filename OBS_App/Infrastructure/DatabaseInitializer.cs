using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OBS_App.Models;

namespace OBS_App.Infrastructure;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var sp = scope.ServiceProvider;
        var context = sp.GetRequiredService<IdentityDataContext>();

        await context.Database.MigrateAsync();

        var roleManager = sp.GetRequiredService<RoleManager<AppRole>>();
        await IdentityRoleSeed.SeedRolesAsync(roleManager);

        var userManager = sp.GetRequiredService<UserManager<AppUser>>();
        await IdentityUserSeed.SeedAdminUserAsync(userManager);

        await ObsDemoDataSeed.SeedAsync(context);

        await IdentityUserSeed.SeedDemoOgretmenUserAsync(userManager);
        await IdentityUserSeed.SeedDemoOgrenciUserAsync(userManager);
    }
}
