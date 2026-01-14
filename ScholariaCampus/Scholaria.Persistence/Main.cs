using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Scholaria.Persistence.Configuration;

var services = new ServiceCollection();

services.AddLogging(configure =>
{
    configure.ClearProviders();
});

services.AddDbContext<ApplicationDbContext>();

var serviceProvider = services.BuildServiceProvider();


try
{
    using var scope = serviceProvider.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await dbContext.Database.MigrateAsync();
    Console.WriteLine("Database CREADA EXITOSAMENTE.");
}
catch (Exception ex)
{
    Console.WriteLine($"Error creating database: {ex.Message}");
}