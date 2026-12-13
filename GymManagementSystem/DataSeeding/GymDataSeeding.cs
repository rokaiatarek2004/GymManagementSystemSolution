using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.SignalR.Protocol;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GymManagementSystem.DataSeeding
{
    public static class GymDataSeeding
    {


        public static async Task SeedAsync(GymDbContext dbContext, string seedfolder, ILogger logger, CancellationToken ct = default)
        {
            try
            {
                if (!await dbContext.plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJasonFile<Plan>("plans.jsaon", seedfolder);

                    if (plans.Count > 0)
                    {
                        dbContext.plans.AddRange(plans);
                        logger.LogInformation($"seeded {plans.Count}plans in ram");
                    }
                }

                if (dbContext.ChangeTracker.HasChanges())
                    await dbContext.SaveChangesAsync();
            }

            catch (Exception ex)
            {
                logger.LogError(ex, "Gym seeding has failed");
                throw;
            }
        }





        private static List<t>LoadDataFromJasonFile<t>(string filename, string folderpath)
        {
            var filepath=Path.Combine(folderpath, filename);

            if (!File.Exists(filepath))
                throw new FileNotFoundException("seeded file not found");
            var data = File.ReadAllText(filepath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };

            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<t>>(data) ?? [];
        }
    }
}
