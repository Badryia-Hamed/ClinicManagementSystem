using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ClinicManagementSystem.DataSeeding
{
    public static class ClinicDataSeeder
    {
        public static async Task SeedAsync(ClinicDbContext dbContex, string folderPath, ILogger logger, CancellationToken ct = default)
        {
            try
            {
                if (!await dbContex.Clinics.AnyAsync())
                {
                    var clinc = LoadFromJSON<Clinic>(folderPath, "clinics.json");
                    dbContex.Clinics.AddRange(clinc);
                    await dbContex.SaveChangesAsync();
                    if (dbContex.ChangeTracker.HasChanges()) logger.LogInformation($"Seed {clinc.Count} clinics");

                }
            }
            catch (Exception ex)
            {

                logger.LogError(ex.Message);
            }

        }

        private static List<T> LoadFromJSON<T>(string folderPath, string fileName)
        {
            var fullPath = Path.Combine(folderPath, fileName);
            if (!File.Exists(fullPath)) throw new FileNotFoundException($"Seed file not found {fullPath}");

            var options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(fullPath), options) ?? [];
        }
    }
}
 