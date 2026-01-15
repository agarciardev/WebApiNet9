using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Scholaria.Persistence;
using Scholaria.Persistence.Configuration;
using Scholaria.Persistence.Models;

var services = new ServiceCollection();

services.AddLogging(configure =>
{
    configure.ClearProviders();
});

services.AddDbContext<ApplicationDbContext>();

// Configurar Identity
services.AddIdentityCore<AppUser>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
    options.User.RequireUniqueEmail = true;

})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

var serviceProvider = services.BuildServiceProvider();


try
{
    using var scope = serviceProvider.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await dbContext.Database.MigrateAsync();
    Console.WriteLine("Database CREADA EXITOSAMENTE.");

    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
        .CreateLogger("SeedDatabase");

    await SeedDatabase.SeedRolesUsersAsync(
        userManager,
        roleManager,
        logger,
        CancellationToken.None
    );
}
catch (Exception ex)
{
    Console.WriteLine($"Error creating database: {ex.Message}");
}