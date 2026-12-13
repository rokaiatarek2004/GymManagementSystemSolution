using GymManagementSystem.Contexts;
using GymManagementSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.ExtensionMethod
{
    public   static class programExtension
    {

        public async static Task MigrateAndSeedAsync( this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dbcontext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var pending = (await dbcontext.Database.GetPendingMigrationsAsync());
            if (pending.Count() > 0)
            {
                logger.LogInformation($"Apply pending migrations with count:{pending.Count()}");
                await dbcontext.Database.MigrateAsync();
            }

            var folderSeedPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");

            await GymDataSeeding.SeedAsync(dbcontext, folderSeedPath, logger);
        }
    }
}
