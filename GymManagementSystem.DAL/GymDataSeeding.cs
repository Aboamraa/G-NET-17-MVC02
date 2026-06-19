using GymManagementSystem.DAL.Models.Abstracts;
using GymManagementSystem.Date;
using GymManagementSystem.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL
{
    public class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext context, string FolderName, string fileName, ILogger logger)
        {
            try
            {
                if (!context.Plans.Any())
                {
                    var allPlans = await LoadDate<Plan>(FolderName, fileName);
                    if (allPlans.Count > 0)
                        await context.Plans.AddRangeAsync(allPlans);

                }
                //Seed Plans Data


                await context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                logger.LogError(e.Message);
            }
        }
        public static async Task<List<T>> LoadDate<T>(string FolderName, string fileName) where T : BaseEntity, new()
        {
            string filePath = Path.Combine(FolderName, fileName);
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Cant find the file to seed the data");
            string allPlans = await File.ReadAllTextAsync(filePath);

            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true,
            };
            return JsonSerializer.Deserialize<List<T>>(allPlans, options) ?? [];
        }
    }
}
