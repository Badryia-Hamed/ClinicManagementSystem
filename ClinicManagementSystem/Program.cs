
using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.Profiles;
using ClinicManagementSystem.Repositories.Classes;
using ClinicManagementSystem.Repositories.Interfaces;
using ClinicManagementSystem.Services.Classes;
using ClinicManagementSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddSwaggerGen();
            builder.Services.AddScoped(typeof(IGenaricRepository<,>), typeof(GenaricRepository<,>));
            builder.Services.AddScoped<IClinicService, ClinicService>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
            
            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new MappingProfile());
            });

            builder.Services.AddControllers();
           
            builder.Services.AddDbContext<ClinicDbContext>(config =>

                config.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))

            );


            var app = builder.Build();

            await app.MigrateAndSeedAsync();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
